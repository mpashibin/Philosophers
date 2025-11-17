// Author: Mady Pashibin
// Date: 2/19/2024
// Purpose: Instantiate a Dog Class

using System;
using System.Collections.Generic;
using System.Text;

namespace PhilosophersDogsAndCarsLab
{
    internal class Dog
    {
        // Define class level variables
        private string dBreed;
        private string dColor;
        private int dWeight;

        public string Breed
        {
            get { return dBreed; }
            set { dBreed = value; }
        }
        public string Color
        {
            get { return dColor; }
            set { dColor = value; }
        }
        public int Weight
        {
            get { return dWeight; }
            set { dWeight = value; }
        }

        // Default Constructor
        public Dog()
        {
            dBreed = string.Empty;
            dColor = string.Empty;
            dWeight = 0;
        }

        // Methods
        public string Pet()
        {
            // Display a message box indicating you are petting the dog
            return "Petting the " + dColor + " " + dBreed + ", who is " + dWeight + " pounds!";
        }
    }
}
