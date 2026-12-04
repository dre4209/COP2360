using System;

namespace ContractorProject
{
    /// Base class that stores the general information every contractor has.
    public class Contractor
    {
        private string _name = "Unknown";
        private int _number = 0;
        private DateTime _startDate = DateTime.Today;

        public Contractor()
        {
            _name = "Unknown";
            _number = 0;
            _startDate = DateTime.Today;
        }

        // Overloaded constructor
        public Contractor(string name, int number, DateTime startDate)
        {
            Name = name;
            Number = number;
            StartDate = startDate;
        }

        // Accessors and mutators (C# properties)
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Contractor name cannot be empty.");
                _name = value.Trim();
            }
        }

        public int Number
        {
            get { return _number; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Contractor number must be a positive whole number.");
                _number = value;
            }
        }

        public DateTime StartDate
        {
            get { return _startDate; }
            set { _startDate = value; }
        }

        public override string ToString()
        {
            return $"Name: {Name}\nNumber: {Number}\nStart Date: {StartDate:MM/dd/yyyy}";
        }
    }

    // Subcontractor inherits from Contractor so we get Name, Number, and StartDate automatically CC
    public class Subcontractor : Contractor
    {
        // Backing fields for shift (1 = day, 2 = night) and hourly pay rate CC
        private int _shift = 1;
        private double _hourlyPayRate = 0.0;

        // Default constructor sets default shift to day (1) and pay rate to 0 CC
        public Subcontractor() : base()
        {
            _shift = 1;
            _hourlyPayRate = 0.0;
        }

        // Parameterized constructor passes base info up to Contractor and sets subcontractor fields CC
        public Subcontractor(string name, int number, DateTime startDate, int shift, double hourlyPayRate)
            : base(name, number, startDate)
        {
            Shift = shift;
            HourlyPayRate = hourlyPayRate;
        }

        // Accessor and mutator for Shift; only 1 (day) or 2 (night) is allowed CC
        public int Shift
        {
            get { return _shift; }
            set
            {
                if (value != 1 && value != 2)
                    throw new ArgumentException("Shift must be 1 (Day Shift) or 2 (Night Shift).");
                _shift = value;
            }
        }

        // Accessor and mutator for HourlyPayRate; makes sure pay rate isn't negative CC
        public double HourlyPayRate
        {
            get { return _hourlyPayRate; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Hourly pay rate cannot be negative.");
                _hourlyPayRate = value;
            }
        }

        // Computes pay and adds a 3% shift differential if working night shift (2) CC
        public float ComputePay(double hoursWorked)
        {
            if (hoursWorked < 0)
                throw new ArgumentException("Hours worked cannot be negative.");

            double basePay = HourlyPayRate * hoursWorked;

            // Apply 3% night shift differential when Shift == 2 CC
            if (Shift == 2)
            {
                basePay *= 1.03;
            }

            return (float)basePay;
        }

        // Friendly string output including shift and hourly rate info CC
        public override string ToString()
        {
            string shiftLabel = Shift == 2 ? "Night Shift (2)" : "Day Shift (1)";
            return $"{base.ToString()}\nShift: {shiftLabel}\nHourly Pay Rate: {HourlyPayRate:C}";
        }
    }

}