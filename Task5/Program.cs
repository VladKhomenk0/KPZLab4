using System;
using System.Collections.Generic;

namespace Task5
{
    public class TextMemento
    {
        public string Text { get; }
        public TextMemento(string text) => Text = text;
    }

    public class TextDocument
    {
        private string _text = "";

        public void SetText(string text) => _text = text;
        public string GetText() => _text;
        
        public TextMemento Save() => new TextMemento(_text);
        
        public void Restore(TextMemento memento)
        {
            _text = memento.Text;
        }
    }

    public class TextEditor
    {
        private TextDocument _doc = new TextDocument();
        private Stack<TextMemento> _history = new Stack<TextMemento>();

        public void Type(string words)
        {
            SaveState();
            string current = _doc.GetText();
            _doc.SetText(current + words);
            Console.WriteLine($"[Editor]: Додано '{words}'. Результат: '{_doc.GetText()}'");
        }

        public void SaveState()
        {
            _history.Push(_doc.Save());
        }

        public void Undo()
        {
            if (_history.Count > 0)
            {
                var memento = _history.Pop();
                _doc.Restore(memento);
                Console.WriteLine($"[Editor]: UNDO! Повернуто до: '{_doc.GetText()}'");
            }
            else
            {
                Console.WriteLine("[Editor]: Немає дій для скасування.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Мементо");

            TextEditor editor = new TextEditor();

            editor.Type("Hello, ");
            editor.Type("World!");
            editor.Type(" Error");

            Console.WriteLine("\nСкасування дій");
            editor.Undo();
            editor.Undo();
            editor.Undo();

            Console.ReadKey();
        }
    }
}