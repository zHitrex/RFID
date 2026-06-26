using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using System.Data.SQLite;
using System.Text.RegularExpressions;
using System.Diagnostics.Contracts;

//=====================================//
// Made by Hitrex (github.com/zHitrex) //
//=====================================//

namespace RFID
{
    public partial class Main : Form
    {
        private List<byte> serialBuffer = new List<byte>();
        private bool _isUid = false;
        private string _uid;
        private bool _isAdmin = false;
        private string _pin;
        private string _rfid;
        private bool _isInside;
        public Main()
        {
            InitializeComponent();
        }
        private void Main_Load(object sender, EventArgs e)
        {
            DatabaseProcessor.DBCreate();
            ConfigPort();
            main_txtbox.Text = "Čekám na čip...";
            admin_btn.Enabled = false;
            admin_btn.Visible = false;
        }
        private void ConfigPort()
        {
            RfidPort.PortName = "COM7";
            RfidPort.BaudRate = 19200;
            RfidPort.DataBits = 8;
            RfidPort.Parity   = Parity.None;
            RfidPort.StopBits = StopBits.One;
            OpenPort(RfidPort.PortName);
        }
        private void ProcessData(string data)
        {
            main_txtbox.Text = data;
            timer.Enabled = true;
            timer.Start();
        }
        private void RfidPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            int bytesToRead = RfidPort.BytesToRead;
            if (bytesToRead == 0) return;

            byte[] data = new byte[bytesToRead];

            try
            {
                RfidPort.Read(data, 0, bytesToRead);

                // lock - pouze 1 vlákno může zapisovat do serialBuffer (pokud by data přišla tak rychle, že by se DataRecieved volalo dvakrát)
                lock (serialBuffer) 
                {
                    // Přidání dat na konec listu
                    serialBuffer.AddRange(data);

                    // Pokud máme STX (0x02) v bufferu 
                    while (serialBuffer.Contains(0x02))
                    {
                        // Uložení indexu začátku packetu (STX)
                        int stxIndex = serialBuffer.IndexOf(0x02);

                        // Máme STX? Pokud ne, opustíme cyklus a čekáme na další data
                        if (stxIndex == -1) break;

                        // Pokud máme něco před STX, tak to smažeme
                        if (stxIndex > 0) 
                        {
                            serialBuffer.RemoveRange(0, stxIndex);
                            stxIndex = 0;
                        }

                        // Zjistíme index ETX (0x03)
                        int etxIndex = serialBuffer.IndexOf(0x03);

                        // Máme ETX? Pokud ne, opustíme cyklus a čekáme na další data
                        if (etxIndex == -1) break;

                        // Pokud máme pouze 1 byte -> opustíme cyklus, abychom nečetli mimo pole
                        if (serialBuffer.Count < 2) break;

                        // True, pokud je druhý byte adresa velké čtečky (0x04)
                        bool isER750 = serialBuffer[1] == 0x04;

                        int packetLength;

                        if (isER750)
                        {
                            // Packet u velké čtečky končí ETX (index + 1 = celková délka)
                            packetLength = etxIndex + 1;
                        }
                        else
                        {
                            // Packet u malé čtečky má jeden byte (adresu) za ETX
                            if (serialBuffer.Count <= etxIndex + 1) break; // Opustíme cyklus, abychom přečetli adresu, pokud je poslední byte ETX
                            packetLength = etxIndex + 2;
                        }

                        // Přesunutí celého packetu z listu a následné smazání
                        byte[] fullPacket = serialBuffer.GetRange(0, packetLength).ToArray();
                        serialBuffer.RemoveRange(0, packetLength);

                        ParsePacket(fullPacket, isER750);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
        private void ParsePacket(byte[] packet, bool isER750)
        {
            DatabaseProcessor processor = new DatabaseProcessor();
            Customer customer = new Customer();
            Log log = new Log();
            string type = "Neznámá čtečka";
            string data = "";

            if (isER750)
            {
                // Velká čtečka: STX + ADDR(0x04) + data + CR + LF + ETX = 5 bytů bez dat
                if (packet.Length < 6) return;

                // Získání délky dat v packetu (zda je to chip nebo pin)
                int dataLength = packet.Length - 5;

                // Od indexu 2, protože STX + ADDR a až potom jsou data
                string rawData = Encoding.ASCII.GetString(packet, 2, dataLength);

                // Rozlišení mezi chipem (8 znaků) a pinem (4 znaky)
                if (dataLength == 4)
                {
                    // Převod pinu z HEX na DEC
                    int pin = Convert.ToInt32(rawData, 16);
                    type = "Velká - Numpad";
                    data = pin.ToString("D4");

                    if (_isAdmin && _pin == data)
                    {
                        this.Invoke(new Action(EnableBtn));
                        return;
                    }

                    if (!DatabaseProcessor.Exists("Customers", "UID", data) && !_isUid)
                    {
                        _isUid = false;
                        this.Invoke(new Action<string>(ProcessData), "Špatné UID! Zkuste to znovu.");
                        return;
                    }

                    if (!DatabaseProcessor.Exists("Customers", "PIN", data) && _isUid)
                    {
                        _isUid = false;
                        this.Invoke(new Action<string>(ProcessData), "Špatný PIN! Zadejte UID.");
                        return;
                    }

                    if (!_isUid)
                    {
                        _isUid = true;
                        _uid = data;
                        this.Invoke(new Action<string>(ProcessData), "Zadejte PIN.");
                        return;
                    }
                    else
                    {
                        _isUid = false;

                        processor.SelectCustomer(customer, "UID",  _uid, data);
                        _isInside = Convert.ToBoolean(DatabaseProcessor.IsInside(customer.RFID));
                        string state = _isInside ? "Odchod" : "Vstup";
                        this.Invoke(new Action<string>(ProcessData), $"{customer.Name} | Kredit: {customer.Credit} | Stav: {state}");
                    }
                }
                else
                {
                    type = "Velká - RFID";
                    data = rawData;

                    processor.SelectCustomer(customer, "RFID", data);
                    _isInside = Convert.ToBoolean(DatabaseProcessor.IsInside(customer.RFID));
                    string state = _isInside ? "Odchod" : "Vstup";
                    this.Invoke(new Action<string>(ProcessData), $"{customer.Name} | Kredit: {customer.Credit} | Stav: {state}");
                }
            }
            else
            {
                // UR220: STX + data + CR + LF + ETX + ADDR(0x15 / 0x33 podle toho co tam  bude to smaž pak) = 5 bajtů
                if (packet.Length < 6) return;
                
                byte lastByte = packet[packet.Length - 1];
                type = lastByte == 0x15 ? "Malá, 0x15" : "Malá, 0x33";

                // Stejné oříznutí jako u velké, ale od indexu 1 (adresa je nakonci)
                int dataLength = packet.Length - 5;
                data = Encoding.ASCII.GetString(packet, 1, dataLength);

                processor.SelectCustomer(customer, "RFID", data);
                _isInside = Convert.ToBoolean(DatabaseProcessor.IsInside(customer.RFID));
                string state = _isInside ? "Odchod" : "Vstup";
                this.Invoke(new Action<string>(ProcessData), $"{customer.Name} | Kredit: {customer.Credit} | Stav: {state}");
            }

            if (customer.Type == 0 && !_isUid && !_isInside)
            {
                this.Invoke(new Action(VisibleBtn));
                _isAdmin = true;
                _pin = customer.PIN;
                _rfid = customer.RFID;
                if (_pin == data)
                {
                    this.Invoke(new Action(EnableBtn));
                }
            }

            log.IsInside = DatabaseProcessor.IsInside(customer.RFID);
            log.ChangeState(customer.RFID);
            
            processor.AddToLog(log);

            this.Invoke(new Action(ResetTimer));
            
            //string finalString = $"[{type}]: {data}";
            
            //this.Invoke(new Action<string>(ProcessData), finalString);
        }
        private void OpenPort(string port)
        {
            try
            {
                if (RfidPort.IsOpen) // Zavřít port pokud je již otevřený
                {
                    RfidPort.Close();
                }
                RfidPort.PortName = port; // Nastavíme nový port
                RfidPort.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            main_txtbox.Text = "Čekám na čip...";
            timer.Enabled = false;
            admin_txtbox.Visible = false;
            admin_txtbox.Enabled = false;
            admin_btn.Visible = false;
            admin_btn.Enabled = false;
            timer.Interval = 5000;
        }
        private void ResetTimer()
        {
            timer.Enabled = false;
            timer.Enabled = true;
        }
        private void VisibleBtn()
        {
            admin_btn.Visible = true;
            admin_txtbox.Enabled = true;
            admin_txtbox.Visible = true;
            admin_txtbox.Text = "Čekám na PIN...";
            timer.Interval = 10000;
            ResetTimer();
        }
        private void EnableBtn()
        {
            ResetTimer();
            admin_btn.Enabled = true;
            _isAdmin = false;
            _pin = "";
        }
        private void admin_btn_Click(object sender, EventArgs e)
        {
            Log log = new Log();
            log.OpenAdmin(_rfid);

            timer.Interval = 5000;
            
            AdminForm adminForm = new AdminForm();
            adminForm.ShowDialog();

            log.CloseAdmin(_rfid);
        }
    }
}
