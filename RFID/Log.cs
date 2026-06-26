using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//=====================================//
// Made by Hitrex (github.com/zHitrex) //
//=====================================//

namespace RFID
{
    internal class Log
    {
        public string RFID { get; set; }
        public int Action { get; set; }
        public string TimeDate { get; set; }
        public int IsInside { get; set; }
        public int CreditAtAction { get; set; }
        public void ChangeState(string rfid)
        {
            RFID = rfid;
            if (IsInside == 1) // Pokud je uvnitř
            {
                IsInside = 0;
                Action = 0;
            }
            else if (IsInside == 0)
            {
                IsInside = 1;
                Action = 1;
            }
            TimeDate = DateTime.Now.ToString("G");
            CreditAtAction = 0;
        }
        public void OpenAdmin(string rfid)
        {
            RFID = rfid;
            Action = 3;
            TimeDate = DateTime.Now.ToString("G");
            IsInside = 1;
            CreditAtAction = 0;
            DatabaseProcessor processor = new DatabaseProcessor();
            processor.AddToLog(this);
        }
        public void CloseAdmin(string rfid)
        {
            RFID = rfid;
            Action = 4;
            TimeDate = DateTime.Now.ToString("G");
            IsInside = 1;
            CreditAtAction = 0;
            DatabaseProcessor processor = new DatabaseProcessor();
            processor.AddToLog(this);
        }
    }
}
