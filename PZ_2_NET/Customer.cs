using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ_2_NET
{
    internal class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = String.Empty;
        public int NumberOfSessions { get; set; } = 0;
        public int FavoriteWeaponID { get; set; } = 0;
        public int LocationID { get; set; } = 0;
    }
}
