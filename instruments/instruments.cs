using System;

namespace instruments
{
    public interface IInstrument
    {
        string Name { get; }
        int Year { get; }
        void Play();
        void DisplayInfo();
    }

    public abstract class Instrument : IInstrument
    {
        public string Name { get; protected set; }
        public int Year { get; protected set; }

        public Instrument(string name, int year)
        {
            Name = name;
            Year = year;
        }

        public abstract void Play();

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Instrument: {Name}");
            Console.WriteLine($"Year: {Year}");
        }
    }

    public class Guitar : Instrument
    {
        public int NumberOfStrings { get; private set; }

        public Guitar(string name, int year, int numberOfStrings)
            : base(name, year)
        {
            NumberOfStrings = numberOfStrings;
        }

        public override void Play()
        {
            Console.WriteLine($"🎸 Playing the guitar with {NumberOfStrings} strings...");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Number of Strings: {NumberOfStrings}");
        }
    }

    public class Piano : Instrument
    {
        public int NumberOfKeys { get; private set; }

        public Piano(string name, int year, int numberOfKeys)
            : base(name, year)
        {
            NumberOfKeys = numberOfKeys;
        }

        public override void Play()
        {
            Console.WriteLine($"🎹 Playing the piano with {NumberOfKeys} keys...");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Number of Keys: {NumberOfKeys}");
        }
    }
}
