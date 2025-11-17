// Author: Mady Pashibin
// Date: 2/19/2024
// Purpose: To manage user input

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PhilosophersDogsAndCarsLab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Create Binding Lists for each class
        private BindingList<Car> cars = new BindingList<Car>();

        private BindingList<Dog> dogs = new BindingList<Dog>();

        private BindingList<Philosopher> philosophers = new BindingList<Philosopher>();

        private void Form1_Load(object sender, EventArgs e)
        {
            // Bind each BindingList to its respective ListBox
            carListBox.DataSource = cars;
            dogListBox.DataSource = dogs;
            philosopherListBox.DataSource = philosophers;
        }

        // Message Boxes
        public void Msg(string msg)
        {
            MessageBox.Show(msg, "Application", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }

        private void createCarButton_Click(object sender, EventArgs e)
        {
            // Validate all data in Textboxes
            if ((makeTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Make cannot be blank.");
                makeTextBox.Focus();
                return;
            }
            else if ((modelTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Model cannot be blank.");
                modelTextBox.Focus();
                return;
            }
            else if ((carColorTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Color cannot be blank.");
                carColorTextBox.Focus();
                return;
            }
            else
            {
                // Create a new instance of the Car Class
                Car newCar = new Car
                {
                    Make = makeTextBox.Text,
                    Model = modelTextBox.Text,
                    Color = carColorTextBox.Text,
                };

                cars.Add(newCar);

                // Display and then clear labels
                DisplayCarRecord();
                ClearCarLabels();
            }
        }

        private void createDogButton_Click(object sender, EventArgs e)
        {
            // Validate all data in Textboxes
            if ((breedTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Breed cannot be blank.");
                breedTextBox.Focus();
                return;
            }
            else if ((dogColorTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Color cannot be blank.");
                dogColorTextBox.Focus();
                return;
            }
            else if ((weightTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Weight cannot be blank.");
                weightTextBox.Focus();
                return;
            }
            else
            {
                // Create a new instance of the Dog Class
                Dog newDog = new Dog
                {
                    Breed = breedTextBox.Text,
                    Color = dogColorTextBox.Text,
                    Weight = int.Parse(weightTextBox.Text),
                };

                dogs.Add(newDog);

                // Display and then clear labels
                DisplayDogRecord();
                ClearDogLabels();
            }
        }

        private void createPhilosopherButton_Click(object sender, EventArgs e)
        {
            // Validate all data in Textboxes
            if ((nameTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Name cannot be blank.");
                nameTextBox.Focus();
                return;
            }
            else if ((quoteTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Quote cannot be blank.");
                quoteTextBox.Focus();
                return;
            }
            else if ((dateTextBox.Text ?? "") == (String.Empty ?? ""))
            {
                Msg("Date cannot be blank.");
                dateTextBox.Focus();
                return;
            }
            else
            {
                // Create a new instance of the Philosopher Class
                Philosopher newPhilosopher = new Philosopher
                {
                    Name = nameTextBox.Text,
                    Quote = quoteTextBox.Text,
                    Date = DateTime.Parse(dateTextBox.Text),
                };

                philosophers.Add(newPhilosopher);

                // Display and then clear labels
                DisplayPhilosopherRecord();
                ClearPhilospherLabels();
            }
        }

        private void DisplayCarRecord()
        {
            // Display the information of the object selected in the Listbox
            Car selectedCarObject = (Car)carListBox.SelectedItem;
        }

        private void ClearCarLabels()
        {
            this.makeTextBox.Text = String.Empty;
            this.modelTextBox.Text = String.Empty;
            this.carColorTextBox.Text = String.Empty;
        }

        private void DisplayDogRecord()
        {
            // Display the information of the object selected in the Listbox
            Dog selectedDogObject = (Dog)dogListBox.SelectedItem;
        }

        private void ClearDogLabels()
        {
            this.breedTextBox.Text = String.Empty;
            this.dogColorTextBox.Text = String.Empty;
            this.weightTextBox.Text = String.Empty;
        }

        private void DisplayPhilosopherRecord()
        {
            // Display the information of the object selected in the Listbox
            Philosopher selectedPhilosopherObject = (Philosopher)philosopherListBox.SelectedItem;
        }

        private void ClearPhilospherLabels()
        {
            this.nameTextBox.Text = String.Empty;
            this.quoteTextBox.Text = String.Empty;
            this.dateTextBox.Text = String.Empty;
        }

        private void car_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayCarRecord();
        }

        private void dog_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayDogRecord();
        }

        private void philosopher_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayPhilosopherRecord();
        }
    }
}
