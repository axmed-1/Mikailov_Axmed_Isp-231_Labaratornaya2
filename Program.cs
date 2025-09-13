using System;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1 задание

            Console.Write("Введите число: ");
            int number = int.Parse(Console.ReadLine());
            if (number % 2 == 0)
            {
                Console.WriteLine("Ваше число четное");
            }
            else
            {
                Console.WriteLine("Ваше число не четное");
            }

            
            // 2 задание

            Console.WriteLine("=== Проверка пароля ===");
            Console.Write("Введите пароль: ");
            string password = Console.ReadLine();
            Console.Write("Подтвердите пароль: ");
            string confirmPassword = Console.ReadLine();
            if (password == confirmPassword)
            {
                Console.WriteLine("Пароль принят");
            }
            else
            {
                Console.WriteLine("Пароль не принят");
            }

            // Задание 3: Проверка цифр

            Console.WriteLine("Проверка цифр:");
            Console.WriteLine("Введите по братски четырехзнаное число:");
            string input = Console.ReadLine();

            int number1 = int.Parse(input);

            int first = number1 / 1000;
            int second = (number1 / 100) % 10;
            int third = (number1 / 10) % 10;
            int fourth = number1 % 10;

            bool isRatioValid = (first + fourth) == (second - third);

            if (isRatioValid)
            {
                Console.WriteLine("ДА");
            }
            else
            {
                Console.WriteLine("НЕТ");
            }

            // Задание 4: Проверка возраста

            Console.Write("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("Доступ разрешен");
            }
            else
            {
                Console.WriteLine("Доступ запрещен тебе нельзя)");
            }
            Console.ReadLine();

      


            // Задание 5: Наименьшее число

            Console.Write("Введите первое число: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Введите второе число: ");
            int num2 = int.Parse(Console.ReadLine());

            if (num1 < num2)
            {
                Console.WriteLine($"Наименьшее число: {num1}");
            }
            else if (num2 < num1)
            {
                Console.WriteLine($"Наименьшее число: {num2}");
            }
            else
            {
                Console.WriteLine("Числа равны!");
            }

            // Задание 6: Калькулятор (if-else)

            Console.Write("Введите первое число: ");
            double x1 = double.Parse(Console.ReadLine());

            Console.Write("Введите второе число: ");
            double x2 = double.Parse(Console.ReadLine());

            Console.WriteLine("\nВыберите операцию:");
            Console.WriteLine("+ - сложение");
            Console.WriteLine("- - вычитание");
            Console.WriteLine("* - умножение");
            Console.WriteLine("/ - деление");
            Console.Write("Ваш выбор: ");

            string operation = Console.ReadLine();
            double result = 0;

            if (operation == "+")
            {
                result = x1 + x2;
                Console.WriteLine($"{x1} + {x2} = {result}");
            }
            else if (operation == "-")
            {
                result = x1 - x2;
                Console.WriteLine($"{x1} - {x2} = {result}");
            }
            else if (operation == "*")
            {
                result = x1 * x2;
                Console.WriteLine($"{x1} * {x2} = {result}");
            }
            else if (operation == "/")
            {
                if (x2 != 0)
                {
                    result = x1 / x2;
                    Console.WriteLine($"{x1} / {x2} = {result}");
                }
                else
                {
                    Console.WriteLine(" Ошибка: деление на ноль!");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: неизвестная операция!");
            }

            // Задание 7: Дни недели

            Console.Write("Введите номер дня недели (1-7): ");
            string input1 = Console.ReadLine();

            if (int.TryParse(input1, out int dayNumber))
            {
                if (dayNumber >= 1 && dayNumber <= 7)
                {
                    string dayName;

                    switch (dayNumber)
                    {
                        case 1:
                            dayName = "Понедельник";
                            break;
                        case 2:
                            dayName = "Вторник";
                            break;
                        case 3:
                            dayName = "Среда";
                            break;
                        case 4:
                            dayName = "Четверг";
                            break;
                        case 5:
                            dayName = "Пятница";
                            break;
                        case 6:
                            dayName = "Суббота";
                            break;
                        case 7:
                            dayName = "Воскресенье";
                            break;
                        default:
                            dayName = "Неизвестно";
                            break;
                    }

                    Console.WriteLine($"День недели: {dayName}");
                }
                else
                {
                    Console.WriteLine("Ошибка: введите число от 1 до 7!");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: введите число!");
            }


            // Задание 8: Калькулятор (switch-case)

            Console.Write("Введите первое число: ");
            double y1 = double.Parse(Console.ReadLine());

            Console.Write("Введите второе число: ");
            double y2 = double.Parse(Console.ReadLine());

            Console.WriteLine("\nВыберите операцию:");
            Console.WriteLine("+ - сложение");
            Console.WriteLine("- - вычитание");
            Console.WriteLine("* - умножение");
            Console.WriteLine("/ - деление");
            Console.Write("Ваш выбор: ");

            string oper = Console.ReadLine();
            double res = 0;

            switch (oper)
            {
                case "+":
                    res = y1 + y2;
                    Console.WriteLine($"{y1} + {y2} = {res}");
                    break;

                case "-":
                    res = y1 - y2;
                    Console.WriteLine($"{y1} - {y2} = {res}");
                    break;

                case "*":
                    res = y1 * y2;
                    Console.WriteLine($"{y1} * {y2} = {res}");
                    break;

                case "/":
                    if (y2 != 0)
                    {
                        res = y1 / y2;
                        Console.WriteLine($"{y1} / {y2} = {res}");
                    }
                    else
                    {
                        Console.WriteLine(" Ошибка: деление на ноль!");
                    }
                    break;

                default:
                    Console.WriteLine("Ошибка: неизвестная операция!");
                    break;
            }

            // Задание 9: Выбор уровня сложности

            Console.WriteLine("ВЫБОР УРОВНЯ СЛОЖНОСТИ");
            Console.WriteLine("1 - Легкий уровень");
            Console.WriteLine("2 - Средний уровень");
            Console.WriteLine("3 - Сложный уровень");
            Console.Write("Выберите уровень (1-3): ");

            int level = int.Parse(Console.ReadLine());

            switch (level)
            {
                case 1:
                    Console.WriteLine("\n Выбран ЛЕГКИЙ уровень");
                    Console.WriteLine("• Медленные противники");
                    Console.WriteLine("• Много бонусов и здоровья");
                    Console.WriteLine("• Простые задания");
                    break;

                case 2:
                    Console.WriteLine("\n Выбран СРЕДНИЙ уровень");
                    Console.WriteLine("• Обычная скорость игры");
                    Console.WriteLine("• Среднее количество бонусов");
                    Console.WriteLine("• Задания средней сложности");
                    break;

                case 3:
                    Console.WriteLine("\n Выбран СЛОЖНЫЙ уровень");
                    Console.WriteLine("• Быстрые и умные противники");
                    Console.WriteLine("• Мало бонусов и здоровья");
                    Console.WriteLine("• Сложные задания");
                    break;

                default:
                    Console.WriteLine("\n Ошибка: введите число от 1 до 3!");
                    break;
            }



            // Задание 11: Классы персонажей

            Console.WriteLine("WORLD OF WARCRAFT - ТИП ПЕРСОНАЖА ");
            Console.WriteLine("Доступные классы: воин, маг, разбойник, паладин, варвар, охотник, друид, жрец");
            Console.Write("Выберите класс: ");

            string className = Console.ReadLine().ToLower();

            switch (className)
            {
                case "воин":
                case "паладин":
                case "варвар":
                case "разбойник":
                    Console.WriteLine("✅ Ближний боец");
                    break;

                case "маг":
                case "охотник":
                case "жрец":
                    Console.WriteLine("✅ Дальнобойщик");
                    break;

                case "друид":
                    Console.WriteLine("✅ Универсал (может быть и ближним и дальним)");
                    break;

                default:
                    Console.WriteLine("Ошибка: класс не найден!");
                    break;
            }

            // Задание 12: Сумма положительных чисел

            Console.WriteLine("Только положительные числа");

            Console.Write("Введите первое число: ");
            int z1 = int.Parse(Console.ReadLine());

            Console.Write("Введите второе число: ");
            int z2 = int.Parse(Console.ReadLine());

            Console.Write("Введите третье число: ");
            int z3 = int.Parse(Console.ReadLine());

            int sum = 0;

            if (z1 > 0) sum += z1;
            if (z2 > 0) sum += z2;
            if (z3 > 0) sum += z3;

            Console.WriteLine($"Сумма положительных чисел: {sum}");

            // Задание 12: Тёмный лабиринт

            Console.WriteLine("\n=== ТЕМНЫЙ КОРИДОР ===");
            Console.WriteLine("Вы в темной комнате с двумя дверями:");
            Console.WriteLine("Дверь 1: За ней скрыты сокровища");
            Console.WriteLine("Дверь 2: За ней ловушка с ядовитыми шипами");
            Console.Write("Ваш выбор (1 или 2): ");

            string doorChoice = Console.ReadLine();

            if (doorChoice == "1")
            {
                Console.WriteLine(" Удача! Вы нашли сокровища Dungeon Master'a!");
                Console.WriteLine(" ПОБЕДА! Вы завершили квест!");
            }
            else if (doorChoice == "2")
            {
                Console.WriteLine(" Ловушка! Ядовитые шипы...");
                Console.WriteLine(" ИГРА ОКОНЧЕНA");
            }
            else
            {
                Console.WriteLine(" Неверный выбор! Стены смыкаются...");
                Console.WriteLine(" ИГРА ОКОНЧЕНА");
            }

        }
    }
}

// Задание 10: Комментарии 


namespace Program // Пространство имен для организации кода и предотвращения конфликтов имен
{
    
    internal class Program1 // Внутренний класс Program - основной класс программы
    {
        
        static int health = 100; // Статическая переменная для хранения здоровья персонажа (начальное значение 100)

        
        static void Main(string[] args) // Главный метод программы - точка входа при запуске
        {
            
            Console.WriteLine($"Здоровье персонажа: {health}"); // Вывод текущего здоровья персонажа в консоль

            
            TakeDamage(30); // Вызов метода для нанесения урона персонажу (30 единиц)

            
            Console.ReadKey(); // Ожидание нажатия любой клавиши перед закрытием консоли
        }

        
        static void TakeDamage(int damage) // Метод для нанесения урона персонажу (принимает количество урона)
        {
            
            health -= damage; // Уменьшение здоровья на полученный урон

            
            Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}."); // Вывод информации о полученном уроне и текущем здоровье
        }
    }
}







