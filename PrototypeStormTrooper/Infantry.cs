using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeStormTrooper
{
    // Це клас Піхоти, який теж успадковується від StormTrooper
    public class Infantry : StormTrooper
    {
        // У конструкторі я задаю характеристики піхотинця
        public Infantry()
        {
            FirePower = 60; // Менша сила атаки ніж у командира
            Armor = 50;     // І слабша броня
        }
    }
}