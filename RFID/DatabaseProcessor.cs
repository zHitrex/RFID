using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//=====================================//
// Made by Hitrex (github.com/zHitrex) //
//=====================================//

namespace RFID
{
    internal class DatabaseProcessor
    {
        private readonly static string databaseFile = "Database/gym.sqlite";
        private readonly static string connectionString = "Data Source=Database/gym.sqlite;Version=3;";
        public DatabaseProcessor()
        {

        }
        public static void DBCreate() // JAK MŮŽE BÝT PIN STEJNEJ???
        {
            if (!Directory.Exists("Database"))
                Directory.CreateDirectory("Database");
            if (!File.Exists(databaseFile))
            {
                File.Create(databaseFile).Dispose();
            }
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string createTable = @"
                    CREATE TABLE IF NOT EXISTS Customers
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,             -- Jméno osoby
                        RFID TEXT NOT NULL UNIQUE,      -- RFID čipu
                        UID TEXT NOT NULL UNIQUE,       -- UID v případě zapomenutí čtečky
                        PIN TEXT NOT NULL,              -- PIN
                        Credit INTEGER NOT NULL,        -- Kredit
                        Type INTEGER NOT NULL           -- Předplatné
                    );

                    CREATE TABLE IF NOT EXISTS Subscription
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Type INTEGER NOT NULL UNIQUE,   -- Předplatné
                        EntryMin TEXT NOT NULL,         -- Kdy může nejdřív vstoupit 
                        EntryMax TEXT NOT NULL,         -- Kdy má nejpozději odejít
                        PricePerHour INTEGER NOT NULL   -- Cena kreditů na hodinu
                    );

                    CREATE TABLE IF NOT EXISTS Log
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RFID TEXT NOT NULL,             -- RFID načteného čipu
                        Action INTEGER NOT NULL,        -- právě vykonaná akce (0 - odchod, 1 - vstup, 2 - platba, 3 - otevření admin)
                        DateTime TEXT NOT NULL,         -- čas kdy se to stalo
                        IsInside INTEGER NOT NULL,      -- zda je uvnitř nebo venku (0 - je venku, 1 - je uvnitř)
                        CreditAtAction INTEGER NOT NULL -- počet kreditů v moment akce
                    );

                    INSERT OR IGNORE INTO Customers (Name, RFID, UID, PIN, Credit, Type) VALUES 
                        ('Jan Novák',         'A56B691A', '0000', '1234', 2000, 3), -- UID ted pro testovani
                        ('František Svoboda', 'B7924124', '0001', '5678', 100,  4),
                        ('Jana Zelená',       '57192BFA', '0002', '0000', 2000, 2),
                        ('Ludvík Šedý',       '2BFF628A', '0003', '9999', 0,    0),
                        ('Marie Bohatá',      '0585DF14', '0004', '0000', 200,  1);

                    INSERT OR IGNORE INTO Subscription (Type, EntryMin, EntryMax, PricePerHour) VALUES 
                        (0, '0:00:00', '23:59:59', 0),   -- Admin
                        (1, '5:00:00', '23:59:59', 20),  -- Zamestnanec
                        (2, '5:30:00', '23:00:00', 150), -- Premium
                        (3, '6:30:00', '22:00:00', 50),  -- Student
                        (4, '6:30:00', '22:00:00', 100); -- Standard";
                using (SQLiteCommand cmd = new SQLiteCommand(createTable, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void FillDGV(DataGridView dgv, string table)
        {
            string sql = $"SELECT * FROM {table}";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, connection);
                DataTable datatable = new DataTable();
                adapter.Fill(datatable);

                dgv.AutoGenerateColumns = false;
                dgv.DataSource = datatable;
                if (table == "Log")
                    datatable.DefaultView.Sort = "DateTime DESC";
                if (dgv.Columns["IdColLog"] != null)
                {
                    dgv.Columns["IdColLog"].Visible = false;
                }
            }
        }
        public static bool Exists(string table, string identifier, string data)
        {
            string sql = $"SELECT COUNT(*) FROM {table} WHERE {identifier} = @{identifier}";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue($"@{identifier}", data);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }
        public static int IsInside(string data)
        {
            string sql = $"SELECT IsInside FROM Log WHERE RFID = @RFID ORDER BY Id DESC LIMIT 1";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue($"@RFID", data);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
        }
        public void SelectCustomer(Customer customer, string identifier, params string[] data)
        {
            string sql;
            if (identifier == "UID" && data.Length > 1)
                sql = $"SELECT * FROM Customers WHERE UID = @UID AND PIN = @PIN";
            else
                sql = $"SELECT * FROM Customers WHERE RFID = @RFID";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
                {
                    if (identifier == "UID")
                    {
                        cmd.Parameters.AddWithValue($"@UID", data[0]);
                        cmd.Parameters.AddWithValue($"@PIN", data[1]);
                    }
                    else
                        cmd.Parameters.AddWithValue($"@RFID", data[0]);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string[] hodnoty = new string[reader.FieldCount];
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                if (reader.IsDBNull(i) == false)
                                    hodnoty[i] = reader.GetValue(i).ToString();
                                else
                                    hodnoty[i] = "";
                            }

                            customer.Name = hodnoty[1];
                            customer.RFID = hodnoty[2];
                            customer.UID  = hodnoty[3];
                            customer.PIN  = hodnoty[4];
                            int.TryParse(hodnoty[5], out int credit);
                            int.TryParse(hodnoty[6], out int type);
                            customer.Credit = credit;
                            customer.Type = type;
                        }
                    }
                }
            }
        }
        public void AddToCustomers(Customer customer)
        {
            string sql = $"INSERT INTO Customers (Name, RFID, UID, PIN, Credit, Type) VALUES (@Name, @RFID, @UID, @PIN, @Credit, @Type)";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Name", customer.Name);
                    cmd.Parameters.AddWithValue("@RFID", customer.RFID);
                    cmd.Parameters.AddWithValue("@UID", customer.UID);
                    cmd.Parameters.AddWithValue("@PIN", customer.PIN);
                    cmd.Parameters.AddWithValue("@Credit", customer.Credit);
                    cmd.Parameters.AddWithValue("@Type", customer.Type);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void AddToSubscriptions(Subscription subscription)
        {
            string sql = $"INSERT INTO Subscriptions (Type, EntryMin, EntryMax, PricePerHour) VALUES (@Type, @EntryMin, @EntryMax, @PricePerHour)";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Type", subscription.Type);
                    cmd.Parameters.AddWithValue("@EntryMin", subscription.EntryMin);
                    cmd.Parameters.AddWithValue("@EntryMax", subscription.EntryMax);
                    cmd.Parameters.AddWithValue("@PricePerHour", subscription.PricePerHour);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void AddToLog(Log log)
        {
            string sql = $"INSERT INTO Log (RFID, Action, DateTime, IsInside, CreditAtAction) VALUES (@RFID, @Action, @DateTime, @IsInside, @CreditAtAction)";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@RFID", log.RFID);
                    cmd.Parameters.AddWithValue("@Action", log.Action);
                    cmd.Parameters.AddWithValue("@DateTime", log.TimeDate);
                    cmd.Parameters.AddWithValue("@IsInside", log.IsInside);
                    cmd.Parameters.AddWithValue("@CreditAtAction", log.CreditAtAction);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void EditInDb(string table)
        {

        }
        public void DeleteInDb(string table)
        {

        }
    }
}
