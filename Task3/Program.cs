using System;
using System.Collections.Generic;

namespace Task3
{
    public interface IObserver
    {
        void Update(string eventType);
    }

    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }

        private Dictionary<string, List<IObserver>> _listeners = new Dictionary<string, List<IObserver>>();

        public void AddEventListener(string eventType, IObserver observer)
        {
            if (!_listeners.ContainsKey(eventType))
                _listeners[eventType] = new List<IObserver>();
            
            _listeners[eventType].Add(observer);
            Console.WriteLine($"[Listener] Додано слухача на подію '{eventType}'");
        }

        public void DispatchEvent(string eventType)
        {
            Console.WriteLine($"\n[Event] Викликана подія: {eventType}");
            if (_listeners.ContainsKey(eventType))
            {
                foreach (var observer in _listeners[eventType])
                {
                    observer.Update(eventType);
                }
            }
        }
    }

    public class LightElementNode : LightNode
    {
        string _tag;
        public LightElementNode(string tag) => _tag = tag;
        public override string OuterHTML => $"<{_tag}></{_tag}>";
    }

    public class ClickListener : IObserver
    {
        public void Update(string eventType)
        {
            Console.WriteLine($" - ClickListener зреагував! Виконую код для {eventType}...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Спостерігач");

            LightNode button = new LightElementNode("button");
            
            IObserver clickHandler = new ClickListener();
            button.AddEventListener("click", clickHandler);
            button.AddEventListener("mouseover", clickHandler);
            
            button.DispatchEvent("click");
            button.DispatchEvent("mouseover");
            
            button.DispatchEvent("focus");

            Console.ReadKey();
        }
    }
}