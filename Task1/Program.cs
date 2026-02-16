using System;

namespace Task1
{
    public abstract class SupportHandler
    {
        protected SupportHandler _nextHandler;

        public SupportHandler SetNext(SupportHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public abstract void HandleRequest(int choice);
    }

    public class Level1Handler : SupportHandler
    {
        public override void HandleRequest(int choice)
        {
            if (choice == 1)
            {
                Console.WriteLine("Базові питання");
                Console.WriteLine("Спробуйте увімкнути та вимкнути пристрій.");
            }
            else if (_nextHandler != null) _nextHandler.HandleRequest(choice);
        }
    }

    public class Level2Handler : SupportHandler
    {
        public override void HandleRequest(int choice)
        {
            if (choice == 2)
            {
                Console.WriteLine("Оплата та рахунки");
                Console.WriteLine("Перевірте баланс у мобільному додатку.");
            }
            else if (_nextHandler != null) _nextHandler.HandleRequest(choice);
        }
    }

    public class Level3Handler : SupportHandler
    {
        public override void HandleRequest(int choice)
        {
            if (choice == 3)
            {
                Console.WriteLine("Технічна підтримка");
                Console.WriteLine("Ми зареєстрували вашу заявку на ремонт.");
            }
            else if (_nextHandler != null) _nextHandler.HandleRequest(choice);
        }
    }

    public class Level4Handler : SupportHandler
    {
        public override void HandleRequest(int choice)
        {
            Console.WriteLine("Оператор");
            Console.WriteLine("Оператор: Доброго дня, я вас слухаю");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Ланцюжок відповідальностей");

            var level1 = new Level1Handler();
            var level2 = new Level2Handler();
            var level3 = new Level3Handler();
            var level4 = new Level4Handler();

            level1.SetNext(level2).SetNext(level3).SetNext(level4);

            while (true)
            {
                Console.WriteLine("\nОберіть проблему:");
                Console.WriteLine("1. Прості питання");
                Console.WriteLine("2. Оплата");
                Console.WriteLine("3. Технічні проблеми");
                Console.WriteLine("4. Оператор");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    if (choice == 0) break;
                    level1.HandleRequest(choice);
                }
            }
        }
    }
}