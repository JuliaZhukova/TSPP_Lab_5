using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace RPG_Battle_Lab4
{
    public abstract class Character { public abstract string GetName(); }
    public class Knight : Character { public override string GetName() => "Лицар"; }
    public class Thief : Character { public override string GetName() => "Злодій"; }

    public abstract class CharacterFactory { public abstract Character Create(); }
    public class KnightFactory : CharacterFactory { public override Character Create() => new Knight(); }
    public class MageFactory : CharacterFactory { public override Character Create() => new Mage(); }
    public class ThiefFactory : CharacterFactory { public override Character Create() => new Thief(); }

    public interface IInventoryItem { void Show(); }
    public class Item : IInventoryItem
    {
        private string n; public Item(string name) => n = name;
        public void Show() => Console.WriteLine($" - {n}");
    }
    public class ArmorSet : IInventoryItem
    {
        private string n; private List<IInventoryItem> items = new List<IInventoryItem>();
        public ArmorSet(string name) => n = name;
        public void Add(IInventoryItem i) => items.Add(i);
        public void Show() { Console.WriteLine($" {n}:"); foreach (var i in items) i.Show(); }
    }
    public interface IAttack { int GetDamage(); string GetMessage(); }
    public class Physical : IAttack
    {
        public int GetDamage() => 15;
        public string GetMessage() => "Сильний удар мечем!";
    }
    public class Magic : IAttack
    {
        public int GetDamage() => 25;
        public string GetMessage() => "Вогняне закляття спопеляє ворога!";
    }
    public class Poison : IAttack
    {
        public int GetDamage() => 10;
        public string GetMessage() => "Отруйний кинджал наносить підступну шкоду!";
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("\nОберіть героя: 1-Лицар, 2-Маг, 3-Злодій");
            string choice = Console.ReadLine();
            CharacterFactory factory = choice switch
            {
                "1" => new KnightFactory(),
                "2" => new MageFactory(),
                "3" => new ThiefFactory(),
            };
            Character player = factory.Create();
            Console.WriteLine($"\nВаш вибір: {player.GetName()} готовий до бою!");

            int enemyHP = 100;
            Console.WriteLine($"З'явився Дикий Троль! (Здоров'я: {enemyHP})");

            while (enemyHP > 0)
            {
                Console.WriteLine($"\n----------------------------------");
                Console.WriteLine($"Троль HP: {enemyHP} | Ваші дії:");
                Console.WriteLine("1 - Атакувати | 2 - Інвентар | 0 - Втекти");

                string action = Console.ReadLine();
                if (action == "0") break;

                if (action == "2")
                {
                    Console.WriteLine("\nВаш інвентар:");
                    var inv = new ArmorSet("Рюкзак");
                    inv.Add(new Item("Зілля лікування"));
                    inv.Show();
                    continue;
                }

                if (action == "1")
                {
                    Console.WriteLine("\nОберіть тип атаки: 1-Фізична, 2-Магія, 3-Отрута");
                    string type = Console.ReadLine();
                    IAttack strategy = type switch
                    {
                        "1" => new Physical(),
                        "2" => new Magic(),
                        _ => new Poison()
                    };

                    int dmg = strategy.GetDamage();
                    enemyHP -= dmg;
                    if (enemyHP < 0) enemyHP = 0;

                    Console.WriteLine(strategy.GetMessage());
                    Console.WriteLine($"Ви нанесли {dmg} шкоди!");
                }
            }
            if (enemyHP <= 0)
            {
                Console.WriteLine("\n ПЕРЕМОГА! Троль повалений!");
                Console.WriteLine("Використані патерни: Factory Method, Composite, Strategy.");
            }
            else
            {
                Console.WriteLine("\nВи ганебно втекли з поля бою...");
            }
        }
    }
}