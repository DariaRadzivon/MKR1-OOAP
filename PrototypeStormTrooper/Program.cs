using System;

namespace PrototypeStormTrooper
{
    class Program
    {
        static void Main(string[] args)
        {
            // Тут я створюю початкові об'єкти (прототипи)
            Commander commander = new Commander();
            Infantry infantry = new Infantry();

            // Тут я створюю копії цих об'єктів через метод Clone()
            // Саме так реалізується патерн Prototype
            StormTrooper commanderClone = commander.Clone();
            StormTrooper infantryClone = infantry.Clone();

            // Виводжу характеристики клона командира
            Console.WriteLine("Commander clone:");
            Console.WriteLine($"FirePower: {commanderClone.FirePower}, Armor: {commanderClone.Armor}");

            Console.WriteLine();

            // Виводжу характеристики клона піхоти
            Console.WriteLine("Infantry clone:");
            Console.WriteLine($"FirePower: {infantryClone.FirePower}, Armor: {infantryClone.Armor}");
        }
    }
}