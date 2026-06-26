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
    internal class Subscription
    {
        public int Type { get; set; }
        public string EntryMin { get; set; }
        public string EntryMax { get; set; }
        public int PricePerHour { get; set; }
    }
}
