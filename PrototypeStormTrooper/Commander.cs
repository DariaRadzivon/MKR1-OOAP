using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeStormTrooper
{
    // Це конкретний тип штурмовика — Командир
    // Я успадковую його від базового класу StormTrooper
    public class Commander : StormTrooper
    {
        // У конструкторі я задаю характеристики командира
        public Commander()
        {
            FirePower = 100; // Командир має високу силу атаки
            Armor = 80;      // І досить сильну броню
        }
    }
}