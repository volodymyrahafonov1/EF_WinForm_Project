using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ_2_NET
{
    internal class Location
    {
        public int LocationID { get; set; }
        public string LocationName { get; set; } = String.Empty;
        public override string ToString()
        {
            return $"ID: {LocationID}, Локація: {LocationName}\n";
        }
    }
}
