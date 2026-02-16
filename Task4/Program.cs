using System;

namespace Task4
{
    public interface IImageLoadingStrategy
    {
        void Load(string href);
    }

    public class FileSystemStrategy : IImageLoadingStrategy
    {
        public void Load(string href) => Console.WriteLine($"[File System] Читання файлу з диска: {href}");
    }

    public class NetworkStrategy : IImageLoadingStrategy
    {
        public void Load(string href) => Console.WriteLine($"[Network] Завантаження картинки з URL: {href}");
    }

    public abstract class LightNode { public abstract string OuterHTML { get; } }

    public class LightImageNode : LightNode
    {
        private string _href;
        private IImageLoadingStrategy _strategy;

        public LightImageNode(string href)
        {
            _href = href;
            if (_href.StartsWith("http"))
                _strategy = new NetworkStrategy();
            else
                _strategy = new FileSystemStrategy();
        }

        public override string OuterHTML => $"<img src=\"{_href}\" />";

        public void Download()
        {
            _strategy.Load(_href);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Стратегія");

            var localImg = new LightImageNode("\"D:\\JetBrain\\KPZ\\KPZLab4\\Task4\\bg.jpg\"");
            var webImg = new LightImageNode("https://photoboom.ua/uploads/fotoplenka_i_fotoparat.jpg?1510049961157");

            Console.WriteLine("1. Спроба завантажити локальний файл:");
            localImg.Download();

            Console.WriteLine("\n2. Спроба завантажити з мережі:");
            webImg.Download();

            Console.ReadKey();
        }
    }
}