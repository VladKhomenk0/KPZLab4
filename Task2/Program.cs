using System;
using System.Collections.Generic;

namespace Task2
{
    public interface IMediator
    {
        void Notify(object sender, string ev);
    }

    public abstract class BaseComponent
    {
        protected IMediator _mediator;
        public void SetMediator(IMediator mediator) => _mediator = mediator;
    }

    public class Runway : BaseComponent
    {
        public bool IsFree { get; private set; } = true;

        public void Land()
        {
            IsFree = false;
            Console.WriteLine("Runway: Літак прийнято. Смуга зайнята.");
        }

        public void Clear()
        {
            IsFree = true;
            Console.WriteLine("Runway: Смуга вільна.");
            _mediator.Notify(this, "RunwayFree");
        }
    }

    public class Aircraft : BaseComponent
    {
        public string Name { get; }
        public Aircraft(string name) => Name = name;

        public void RequestLanding()
        {
            Console.WriteLine($"Aircraft {Name}: Запит на посадку.");
            _mediator.Notify(this, "LandingRequest");
        }

        public void Land() => Console.WriteLine($"Aircraft {Name}: Приземлився.");

        public void TakeOff()
        {
            Console.WriteLine($"Aircraft {Name}: Злітаю.");
            _mediator.Notify(this, "TakingOff");
        }
    }

    public class CommandCentre : IMediator
    {
        private Runway _runway;
        private List<Aircraft> _aircrafts = new List<Aircraft>();

        public CommandCentre(Runway runway)
        {
            _runway = runway;
            _runway.SetMediator(this);
        }

        public void RegisterAircraft(Aircraft aircraft)
        {
            _aircrafts.Add(aircraft);
            aircraft.SetMediator(this);
        }

        public void Notify(object sender, string ev)
        {
            if (ev == "LandingRequest")
            {
                if (_runway.IsFree)
                {
                    Console.WriteLine("CommandCentre: Дозвіл надано.");
                    _runway.Land();
                    (sender as Aircraft).Land();
                }
                else
                {
                    Console.WriteLine("CommandCentre: Відмовлено. Смуга зайнята.");
                }
            }
            else if (ev == "TakingOff")
            {
                 Console.WriteLine("CommandCentre: Прийнято. Звільняю смугу.");
                 _runway.Clear();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Посередник");

            Runway runway = new Runway();
            CommandCentre tower = new CommandCentre(runway);

            Aircraft a1 = new Aircraft("Boeing 747");
            Aircraft a2 = new Aircraft("Airbus A320");

            tower.RegisterAircraft(a1);
            tower.RegisterAircraft(a2);

            a1.RequestLanding();
            a2.RequestLanding();
            
            Console.WriteLine();
            
            a1.TakeOff();
            a2.RequestLanding();

            Console.ReadKey();
        }
    }
}