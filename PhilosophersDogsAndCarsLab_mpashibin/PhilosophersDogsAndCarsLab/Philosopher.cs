// Author: Mady Pashibin
// Date: 2/19/2024
// Purpose: Instantiate a Philosopher Class

using System;
using System.Collections.Generic;
using System.Text;

namespace PhilosophersDogsAndCarsLab
{
    internal class Philosopher
    {
        // Define class level variables
        private string pName;
        private string pQuote;
        private DateTime pDate;

        public string Name
        {
            get { return pName; }
            set { pName = value; }
        }
        public string Quote
        {
            get { return pQuote; }
            set { pQuote = value; }
        }
        public DateTime Date
        {
            get { return pDate; }
            set { pDate = value; }
        }

        // Default Constructor
        public Philosopher()
        {
            pName = string.Empty;
            pQuote = string.Empty;
            pDate= DateTime.MinValue;
        }

        // Methods
        public string Philosophize()
        {
            // Display a message box of the philosopher'se wise words
            return "The philosopher " + pName + " said " + pQuote + " on " + pDate + ".";
        }
    }
}
