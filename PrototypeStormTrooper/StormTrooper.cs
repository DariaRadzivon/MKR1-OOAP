using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeStormTrooper
{
    // Це базовий клас для всіх штурмовиків
    public class StormTrooper
    {
        // Тут я зберігаю силу атаки штурмовика
        public int FirePower { get; set; }

        // Тут зберігається рівень броні
        public int Armor { get; set; }

        // Цей метод створює копію поточного об'єкта
        public StormTrooper Clone()
        {
            // MemberwiseClone() робить поверхневу копію об'єкта
            return (StormTrooper)this.MemberwiseClone();
        }
    }
}