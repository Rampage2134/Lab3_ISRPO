namespace Lab3_ISRPO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            Console.WriteLine("Задание 1");
            TrafficLight current_light = TrafficLight.Green;
            switch (current_light)
            {
                case TrafficLight.Green:
                    Console.WriteLine($"Следующий цвет: {TrafficLight.Red}");
                    break;
            }

            //Задание 2
            Console.WriteLine();
            Console.WriteLine("Задание 2");
            Console.Write("Выберите статус заказа (New = 1, Processing = 2, Shipped = 3, Delivered = 4): ");
            int status_num = int.Parse(Console.ReadLine());

            OrderStatus status;
            switch (status_num)
            {
                case 1:
                    status = OrderStatus.New;
                    break;
                case 2:
                    status = OrderStatus.Processing;
                    break;
                case 3:
                    status = OrderStatus.Shipped;
                    break;
                case 4:
                    status = OrderStatus.Delivered;
                    break;
                default:
                    status = OrderStatus.New;
                    break;


            }
            switch (status)
            {
                case OrderStatus.New:
                case OrderStatus.Processing:
                    Console.WriteLine("Заказ возможно отменить");
                    break;
                default:
                    Console.WriteLine("Заказ невозможно отменить");
                    break;
            }

            //Задание 3
            Console.WriteLine();
            Console.WriteLine("Задание 3");
            for (int i = 10; i != 0; i--)
            {
                Console.WriteLine(i);
            }

            //Задание 4
            Console.WriteLine();
            Console.WriteLine("Задание 4");
            for (int i = 1; i < 11; i++)
            {
                Console.WriteLine($"5 * {i} = {5 * i}");
            }

            //Задание 5
            Console.WriteLine();
            Console.WriteLine("Задание 5");
            for (int i = 1; i < 11; i++)
            {
                Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
            }

            //Задание 6
            Console.WriteLine();
            Console.WriteLine("Задание 6");
            Console.Write("Введите число: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i <= n; i++)
            {
                Console.WriteLine($"Квадрат числа {i} равен {i * i}");
            }

            //Задание 7
            Console.WriteLine();
            Console.WriteLine("Задание 7");
            Console.Write("Введите текст: ");
            string text = Console.ReadLine();
            Console.Write("Введите количество повторений: ");
            int num = int.Parse(Console.ReadLine());
            while (num != 0)
            {
                Console.WriteLine(text);
                num--;
            }

            //Задание 8
            Console.WriteLine();
            Console.WriteLine("Задание 8");
            Console.Write("Введите последовательность из 10 чисел на разных строках: ");
            string true_false = "YES";
            for (int i = 0; i < 10; i++)
            {
                int number = int.Parse(Console.ReadLine());
                if (number % 2 != 0)
                {
                    true_false = "NO";
                }
            }
            Console.WriteLine(true_false);

            //Задание 9
            Console.WriteLine();
            Console.WriteLine("Задание 9");
            Console.WriteLine("Добро пожаловать на стрельбище!");
            Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");
            int shot = 0;
            while (true)
            {
                Console.Write("Нажмите Enter для выстрела: ");
                string input_str = Console.ReadLine();
                if (input_str == "Стоп" || input_str == "стоп")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Выстрел совершен.");
                    shot++;
                }
            }
            Console.WriteLine("Стрельба завершена.");
            Console.WriteLine($"Израсходовано боеприпасов: {shot}");
        }
    }
    enum TrafficLight { Red, Yellow, Green }

    enum OrderStatus { New, Processing, Shipped, Delivered }

}