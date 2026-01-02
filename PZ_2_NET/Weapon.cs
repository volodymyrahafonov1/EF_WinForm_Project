using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ_2_NET
{
    internal class Weapon
    {
        public int WeaponID { get; set; }
        public string WeaponName { get; set; } = String.Empty;
        public string WeaponCaliber { get; set; } = String.Empty;
        public override string ToString()
        {
            return $"ID: {WeaponID}, Назва зброї: {WeaponName}, Калібр зброї: {WeaponCaliber}\n";
        }
    }
}
