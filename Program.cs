namespace Antonova_ISP_231_Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#1
            int a = int.Parse(Console.ReadLine());
            if (a % 2 == 0)
            {
                Console.WriteLine($"Число {a} четное");
            }
            else
            {
                Console.WriteLine($"Число {a} нечетное");
            }
            //#2
            string password = Console.ReadLine();
            string confirmation = Console.ReadLine();
            if (password == confirmation)
            {
                Console.WriteLine("Пароль принят");
            }
            else
            {
                Console.WriteLine("Пароль не принят");
            }
            //#3
            int x = int.Parse(Console.ReadLine());
            int y = x / 1000;
            int y1 = x / 100 % 10;
            int y2 = x / 10 % 10;
            int y3 = x % 10;
            if (y + y3 == y1 - y2)
            {
                Console.WriteLine("ДА");
            }
            else
            {
                Console.WriteLine("НЕТ");
            }
            //#4
            int num = int.Parse(Console.ReadLine());
            if (num >= 18)
            {
                Console.WriteLine("Доступ разрешен");
            }
            else
            {
                Console.WriteLine("Доступ запрещен");
            }
            //#5
            int n1 = int.Parse(Console.ReadLine());
            int n2 = int.Parse(Console.ReadLine());
            if (n1 < n2)
            {
                Console.WriteLine(n1);
            }
            else
            {
                Console.WriteLine(n2);
            }
            //#6
            int num1 = int.Parse(Console.ReadLine());
            int num2 = int.Parse(Console.ReadLine());
            char num3 = char.Parse(Console.ReadLine());
            if (num3 == '+')
            {
                Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
            }
            else if (num3 == '-')
            {
                Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
            }
            else if (num3 == '*')
            {
                Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
            }
            else if (num3 == '/')
            {
                Console.WriteLine($"{num1} / {num2} = {(double)num1 / num2}");
            }
            //#7
            int day_number = int.Parse(Console.ReadLine());
            switch (day_number)
            {
                case 1:
                    Console.WriteLine("Понедельник");
                    break;
                case 2:
                    Console.WriteLine("Вторник");
                    break;
                case 3:
                    Console.WriteLine("Среда");
                    break;
                case 4:
                    Console.WriteLine("Четверг");
                    break;
                case 5:
                    Console.WriteLine("Пятница");
                    break;
                case 6:
                    Console.WriteLine("Суббота");
                    break;
                default:
                    Console.WriteLine("Воскресенье");
                    break;
            }
            //#8
            int num_1 = int.Parse(Console.ReadLine());
            int num_2 = int.Parse(Console.ReadLine());
            char num_3 = char.Parse(Console.ReadLine());
            switch (num_3)
            {
                case '+':
                    Console.WriteLine($"{num_1} + {num_2} = {num_1 + num_2}");
                    break;
                case '-':
                    Console.WriteLine($"{num_1} - {num_2} = {num_1 - num_2}");
                    break;
                case '*':
                    Console.WriteLine($"{num_1} * {num_2} = {num_1 * num_2}");
                    break;
                case '/':
                    Console.WriteLine($"{num_1} / {num_2} = {(double)num_1 / num_2}");
                    break;
            }
            //#9
            int level = int.Parse(Console.ReadLine());
            switch (level)
            {
                case 1:
                    Console.WriteLine("легкий");
                    break;
                case 2:
                    Console.WriteLine("средний");
                    break;
                case 3:
                    Console.WriteLine("сложный");
                    break;
            }
            //#10
            //namespace Program      Пространство имен помогает упорядочивать код,группируя связанные классы. Здесь оно называется Program, хотя название может быть любым другим.
            //{
            //    internal class Program        Класс - это шаблон для объектов с методами и свойствами. С помощью ключевого слова internal область видимости класса ограничивается пределами одной сборки. 

            //    {
            //        static int health = 100;      Объявлена статическая переменная health для хранения здоровья персонажа. Благодаря статичности она доступна напрямую через класс, без необходимости создавать ее экземпляр.
            //        static void Main(string[] args)    Программа всегда начинает свою работу с метода Main, это ее отправная точка.
            //        {
            //            Console.WriteLine($"Здоровье персонажа: {health}");   На экран выводится текущий уровень здоровья персонажа (начальное значение 100).
            //            TakeDamage(30);     Вызывается метод TakeDamage, передавая аргумент 30. Это имитирует нанесение урона персонажу.

            //        }
            //          static void TakeDamage(int damage)    Этот метод принимает количество наносимого урона (damage) и уменьшает здоровье персонажа на это значение.
            //        {
            //            health -= damage;    Значение здоровья уменьшается на величину полученного урона.
            //            Console.WriteLine($"Персонаж получил {damage} урона.Текущее здоровье: {health}.");   На экран выводится сообщение о полученном уроне и новое значение здоровья.
            //        }
            //    }
            //}
            //#11
            string fighter = Console.ReadLine();
            switch (fighter)
            {
                case "воин":
                    Console.WriteLine("ближний боец");
                    break;
                case "маг":
                    Console.WriteLine("дальнобойщик");
                    break;
                case "разбойник":
                    Console.WriteLine("ближний боец");
                    break;
                case "паладин":
                    Console.WriteLine("ближний боец");
                    break;
                case "варвар":
                    Console.WriteLine("ближний боец");
                    break;
                case "охотник":
                    Console.WriteLine("дальнобойщик");
                    break;
                case "друид":
                    Console.WriteLine("дальнобойщик");
                    break;
                case "жрец":
                    Console.WriteLine("дальнобойщик");
                    break;
            }
            //#12
            int number1 = int.Parse(Console.ReadLine());
            int number2 = int.Parse(Console.ReadLine());
            int number3 = int.Parse(Console.ReadLine());
            int sum = 0;
            if (number1 > 0)
            {
                sum += number1;
            }
            if (number2 > 0)
            {
                sum += number2;
            }
            if (number3 > 0)
            {
                sum += number3;
            }
            Console.WriteLine(sum);
            //#13
            char choice = char.Parse(Console.ReadLine());
            if (choice == 'A')
            {
                Console.WriteLine("Кто не дышит, но живет; хоть не нужно — много пьет; и в жизни, и в смерти тело как лед.");
                string answer1 = Console.ReadLine();
                if (answer1 == "рыба")
                {
                    Console.WriteLine("Проход дальше");
                }
                else
                {
                    Console.WriteLine("Ловушка");
                }
            }
            else if (choice == 'B')
            {
                int answer2 = int.Parse(Console.ReadLine());
                if (answer2 == 1)
                {
                    Console.WriteLine("Сокровища");
                }
                else
                {
                    Console.WriteLine("Ловушка");
                }
            }
        }
    }
}
