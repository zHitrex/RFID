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
    internal class Customer
    {
        public string Name { get; set; }
        public string RFID { get; set; }
        public string UID { get; set; }
        public string PIN { get; set; }
        public int Credit { get; set; }
        public int Type { get; set; }
    }
}
