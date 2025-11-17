// Author: Mady Pashibin
// Date: 2/19/2024
// Purpose: Instantiate a Car Class

using System;
using System.Collections.Generic;
using System.Text;

namespace PhilosophersDogsAndCarsLab
{
    internal class Car
    {
        // Define class level variables
        private string cMake;
        private string cModel;
        private string cColor;

        public string Make
        {
            get { return cMake; }
            set { cMake = value; }
        }
        public string Model
        {
            get { return cModel; }
            set { cModel = value; }
        }
        public string Color
        {
            get { return cColor; }
            set { cColor = value; }
        }
       
        // Default Constructor
        public Car()
        {
            cMake = string.Empty;
            cModel = string.Empty;
            cColor = string.Empty;
        }

        // Methods
        public string Drive()
        {
            // Display a message box indicating the car is driving
            return "Driving the " + cColor + " " + cMake + " " + cModel + "!";
        }
    }

}
