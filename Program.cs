//******************************************
//* Домашнее задание                       *
//* Выполнила: Трухина Е.Д., группа 2ИСП   *
//******************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HM_class2
{
    internal class Program
    {
        abstract class CoffeeMenu
        {
            protected string title;
            protected double basePrice;
            protected double baseCalories;
            protected int espressoShots;
            protected int syrupPortions;

            protected const double PricePerEspresso = 40; // цена за порцию эспрессо
            protected const double PricePerSyrup = 30; // цена за порцию сиропа
            protected const double CalPerEspresso = 5; // ккал в порции эспрессо
            protected const double CalPerSyrup = 50; // ккал в порции сиропа

            protected CoffeeMenu(string title, double basePrice, double baseCalories)
            {
                this.title = title;
                this.basePrice = basePrice;
                this.baseCalories = baseCalories;
                this.espressoShots = 1;  // по умолчанию 1 порция
                this.syrupPortions = 0;
            }
            protected abstract double CalculateTotalCost(); //абстрактный метод расчета цены
            protected abstract double CalculateTotalCalories(); //абстрактный метод расчета калорий
            public void AddEspresso(int portions)
            {
                espressoShots += portions;
                Console.WriteLine($"  +{portions} порц. эспрессо в \"{title}\" (всего: {espressoShots})");
            }
            public void AddSyrup(int portions)
            {
                syrupPortions += portions;
                Console.WriteLine($"  +{portions} порц. сиропа в \"{title}\" (всего: {syrupPortions})");
            }
            public void PrintCheck()
            {
                Console.WriteLine($"\n========== ЧЕК ==========");
                Console.WriteLine($"Напиток:        {title}");
                Console.WriteLine($"Базовая цена:   {basePrice} руб.");
                Console.WriteLine($"Эспрессо:       {espressoShots} порц. x {PricePerEspresso} = {espressoShots * PricePerEspresso} руб.");
                Console.WriteLine($"Сироп:          {syrupPortions} порц. x {PricePerSyrup} = {syrupPortions * PricePerSyrup} руб.");
                Console.WriteLine($"----------------------------");
                Console.WriteLine($"Итого к оплате: {CalculateTotalCost():F0} руб.");
                Console.WriteLine($"Калорийность:   {CalculateTotalCalories():F0} ккал");
                Console.WriteLine($"===========================");
            }
        }
        class Latte : CoffeeMenu
        {
            public Latte() : base("Латте", 250, 150) { }

            protected override double CalculateTotalCost()
            {
                return basePrice + espressoShots * PricePerEspresso + syrupPortions * PricePerSyrup;
            }

            protected override double CalculateTotalCalories()
            {
                return baseCalories + espressoShots * CalPerEspresso + syrupPortions * CalPerSyrup;
            }
        }
        class Cappuccino : CoffeeMenu
        {
            public Cappuccino() : base("Капучино", 220, 120) { }

            protected override double CalculateTotalCost()
            {
                return basePrice + espressoShots * PricePerEspresso + syrupPortions * PricePerSyrup;
            }

            protected override double CalculateTotalCalories()
            {
                return baseCalories + espressoShots * CalPerEspresso + syrupPortions * CalPerSyrup;
            }
        }
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Title = "ДЗ_классы";
            Console.Clear();

            Latte latte = new Latte();
            Cappuccino cappuccino = new Cappuccino();

            Console.WriteLine("Добро пожаловать в кофейню!\n");
            Console.WriteLine("Доступные напитки:");
            Console.WriteLine("1. Латте (250 руб., 150 ккал)");
            Console.WriteLine("2. Капучино (220 руб., 120 ккал)");

            Console.Write("Выберите напиток (1, 2): ");
            string choice = Console.ReadLine();

            CoffeeMenu selectedDrink;

            if (choice == "1")
            {
                selectedDrink = latte;
                Console.WriteLine("\nВы выбрали Латте");
            }
            else if (choice == "2")
            {
                selectedDrink = cappuccino;
                Console.WriteLine("\nВы выбрали Капучино");
            }
            else
            {
                Console.WriteLine("Неверный выбор. По умолчанию выбран Латте.");
                selectedDrink = latte;
            }

            bool continueAdding = true;
            while (continueAdding)
            {
                Console.WriteLine("\n--- Меню добавок ---");
                Console.WriteLine("1. Добавить эспрессо (40 руб., 5 ккал за порцию)");
                Console.WriteLine("2. Добавить сироп (30 руб., 50 ккал за порцию)");
                Console.WriteLine("3. Показать чек и завершить");
                Console.Write("\nВаш выбор: ");

                string menuChoice = Console.ReadLine();

                if (menuChoice == "1")
                {
                    Console.Write("Сколько порций эспрессо добавить? ");
                    int portions = Convert.ToInt32(Console.ReadLine());
                    selectedDrink.AddEspresso(portions);
                }
                else if (menuChoice == "2")
                {
                    Console.Write("Сколько порций сиропа добавить? ");
                    int portions = Convert.ToInt32(Console.ReadLine());
                    selectedDrink.AddSyrup(portions);
                }
                else if (menuChoice == "3")
                {
                    continueAdding = false;
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                }
            }
            Console.WriteLine("\n--- Ваш заказ ---");
            selectedDrink.PrintCheck();

            Console.ReadKey();
        }
    }
}
