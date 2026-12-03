using System;

namespace ContractorProject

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

        //Overloaded constructor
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
}
