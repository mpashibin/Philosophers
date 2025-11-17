namespace PhilosophersDogsAndCarsLab
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.carGroupBox = new System.Windows.Forms.GroupBox();
            this.carListBox = new System.Windows.Forms.ListBox();
            this.createCarButton = new System.Windows.Forms.Button();
            this.modelTextBox = new System.Windows.Forms.TextBox();
            this.makeTextBox = new System.Windows.Forms.TextBox();
            this.colorLabel = new System.Windows.Forms.Label();
            this.modelLabel = new System.Windows.Forms.Label();
            this.makeLabel = new System.Windows.Forms.Label();
            this.dogGroupBox = new System.Windows.Forms.GroupBox();
            this.dogListBox = new System.Windows.Forms.ListBox();
            this.createDogButton = new System.Windows.Forms.Button();
            this.weightTextBox = new System.Windows.Forms.TextBox();
            this.breedTextBox = new System.Windows.Forms.TextBox();
            this.weightLabel = new System.Windows.Forms.Label();
            this.dogColorLabel = new System.Windows.Forms.Label();
            this.breedLabel = new System.Windows.Forms.Label();
            this.philosopherGroupBox = new System.Windows.Forms.GroupBox();
            this.philosopherListBox = new System.Windows.Forms.ListBox();
            this.createPhilosopherButton = new System.Windows.Forms.Button();
            this.dateTextBox = new System.Windows.Forms.TextBox();
            this.quoteTextBox = new System.Windows.Forms.TextBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.dateLabel = new System.Windows.Forms.Label();
            this.quoteLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.carColorTextBox = new System.Windows.Forms.TextBox();
            this.dogColorTextBox = new System.Windows.Forms.TextBox();
            this.carGroupBox.SuspendLayout();
            this.dogGroupBox.SuspendLayout();
            this.philosopherGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // carGroupBox
            // 
            this.carGroupBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.carGroupBox.Controls.Add(this.carColorTextBox);
            this.carGroupBox.Controls.Add(this.carListBox);
            this.carGroupBox.Controls.Add(this.createCarButton);
            this.carGroupBox.Controls.Add(this.modelTextBox);
            this.carGroupBox.Controls.Add(this.makeTextBox);
            this.carGroupBox.Controls.Add(this.colorLabel);
            this.carGroupBox.Controls.Add(this.modelLabel);
            this.carGroupBox.Controls.Add(this.makeLabel);
            this.carGroupBox.Location = new System.Drawing.Point(10, 8);
            this.carGroupBox.Name = "carGroupBox";
            this.carGroupBox.Size = new System.Drawing.Size(567, 139);
            this.carGroupBox.TabIndex = 0;
            this.carGroupBox.TabStop = false;
            this.carGroupBox.Text = "Car";
            // 
            // carListBox
            // 
            this.carListBox.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.carListBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.carListBox.FormattingEnabled = true;
            this.carListBox.Location = new System.Drawing.Point(388, 16);
            this.carListBox.Name = "carListBox";
            this.carListBox.Size = new System.Drawing.Size(164, 106);
            this.carListBox.TabIndex = 8;
            // 
            // createCarButton
            // 
            this.createCarButton.Location = new System.Drawing.Point(296, 57);
            this.createCarButton.Name = "createCarButton";
            this.createCarButton.Size = new System.Drawing.Size(75, 23);
            this.createCarButton.TabIndex = 7;
            this.createCarButton.Text = "Create";
            this.createCarButton.UseVisualStyleBackColor = true;
            this.createCarButton.Click += new System.EventHandler(this.createCarButton_Click);
            // 
            // modelTextBox
            // 
            this.modelTextBox.Location = new System.Drawing.Point(77, 60);
            this.modelTextBox.Name = "modelTextBox";
            this.modelTextBox.Size = new System.Drawing.Size(191, 20);
            this.modelTextBox.TabIndex = 4;
            // 
            // makeTextBox
            // 
            this.makeTextBox.Location = new System.Drawing.Point(77, 21);
            this.makeTextBox.Name = "makeTextBox";
            this.makeTextBox.Size = new System.Drawing.Size(191, 20);
            this.makeTextBox.TabIndex = 2;
            // 
            // colorLabel
            // 
            this.colorLabel.Location = new System.Drawing.Point(25, 105);
            this.colorLabel.Name = "colorLabel";
            this.colorLabel.Size = new System.Drawing.Size(100, 23);
            this.colorLabel.TabIndex = 5;
            this.colorLabel.Text = "Color";
            // 
            // modelLabel
            // 
            this.modelLabel.Location = new System.Drawing.Point(24, 63);
            this.modelLabel.Name = "modelLabel";
            this.modelLabel.Size = new System.Drawing.Size(100, 23);
            this.modelLabel.TabIndex = 3;
            this.modelLabel.Text = "Model:";
            // 
            // makeLabel
            // 
            this.makeLabel.Location = new System.Drawing.Point(24, 24);
            this.makeLabel.Name = "makeLabel";
            this.makeLabel.Size = new System.Drawing.Size(128, 24);
            this.makeLabel.TabIndex = 1;
            this.makeLabel.Text = "Make: ";
            // 
            // dogGroupBox
            // 
            this.dogGroupBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.dogGroupBox.Controls.Add(this.dogColorTextBox);
            this.dogGroupBox.Controls.Add(this.dogListBox);
            this.dogGroupBox.Controls.Add(this.createDogButton);
            this.dogGroupBox.Controls.Add(this.weightTextBox);
            this.dogGroupBox.Controls.Add(this.breedTextBox);
            this.dogGroupBox.Controls.Add(this.weightLabel);
            this.dogGroupBox.Controls.Add(this.dogColorLabel);
            this.dogGroupBox.Controls.Add(this.breedLabel);
            this.dogGroupBox.Location = new System.Drawing.Point(10, 162);
            this.dogGroupBox.Name = "dogGroupBox";
            this.dogGroupBox.Size = new System.Drawing.Size(567, 139);
            this.dogGroupBox.TabIndex = 9;
            this.dogGroupBox.TabStop = false;
            this.dogGroupBox.Text = "Dog";
            // 
            // dogListBox
            // 
            this.dogListBox.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.dogListBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dogListBox.FormattingEnabled = true;
            this.dogListBox.Location = new System.Drawing.Point(388, 16);
            this.dogListBox.Name = "dogListBox";
            this.dogListBox.Size = new System.Drawing.Size(164, 106);
            this.dogListBox.TabIndex = 17;
            // 
            // createDogButton
            // 
            this.createDogButton.Location = new System.Drawing.Point(296, 65);
            this.createDogButton.Name = "createDogButton";
            this.createDogButton.Size = new System.Drawing.Size(75, 23);
            this.createDogButton.TabIndex = 16;
            this.createDogButton.Text = "Create";
            this.createDogButton.UseVisualStyleBackColor = true;
            this.createDogButton.Click += new System.EventHandler(this.createDogButton_Click);
            // 
            // weightTextBox
            // 
            this.weightTextBox.Location = new System.Drawing.Point(77, 104);
            this.weightTextBox.Name = "weightTextBox";
            this.weightTextBox.Size = new System.Drawing.Size(190, 20);
            this.weightTextBox.TabIndex = 15;
            // 
            // breedTextBox
            // 
            this.breedTextBox.Location = new System.Drawing.Point(77, 28);
            this.breedTextBox.Name = "breedTextBox";
            this.breedTextBox.Size = new System.Drawing.Size(191, 20);
            this.breedTextBox.TabIndex = 11;
            // 
            // weightLabel
            // 
            this.weightLabel.Location = new System.Drawing.Point(24, 104);
            this.weightLabel.Name = "weightLabel";
            this.weightLabel.Size = new System.Drawing.Size(100, 23);
            this.weightLabel.TabIndex = 14;
            this.weightLabel.Text = "Weight:";
            // 
            // dogColorLabel
            // 
            this.dogColorLabel.Location = new System.Drawing.Point(24, 68);
            this.dogColorLabel.Name = "dogColorLabel";
            this.dogColorLabel.Size = new System.Drawing.Size(100, 23);
            this.dogColorLabel.TabIndex = 12;
            this.dogColorLabel.Text = "Color:";
            // 
            // breedLabel
            // 
            this.breedLabel.Location = new System.Drawing.Point(24, 31);
            this.breedLabel.Name = "breedLabel";
            this.breedLabel.Size = new System.Drawing.Size(100, 23);
            this.breedLabel.TabIndex = 10;
            this.breedLabel.Text = "Breed:";
            // 
            // philosopherGroupBox
            // 
            this.philosopherGroupBox.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.philosopherGroupBox.Controls.Add(this.philosopherListBox);
            this.philosopherGroupBox.Controls.Add(this.createPhilosopherButton);
            this.philosopherGroupBox.Controls.Add(this.dateTextBox);
            this.philosopherGroupBox.Controls.Add(this.quoteTextBox);
            this.philosopherGroupBox.Controls.Add(this.nameTextBox);
            this.philosopherGroupBox.Controls.Add(this.dateLabel);
            this.philosopherGroupBox.Controls.Add(this.quoteLabel);
            this.philosopherGroupBox.Controls.Add(this.nameLabel);
            this.philosopherGroupBox.Location = new System.Drawing.Point(10, 320);
            this.philosopherGroupBox.Name = "philosopherGroupBox";
            this.philosopherGroupBox.Size = new System.Drawing.Size(567, 148);
            this.philosopherGroupBox.TabIndex = 18;
            this.philosopherGroupBox.TabStop = false;
            this.philosopherGroupBox.Text = "Philosopher";
            // 
            // philosopherListBox
            // 
            this.philosopherListBox.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.philosopherListBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.philosopherListBox.FormattingEnabled = true;
            this.philosopherListBox.Location = new System.Drawing.Point(388, 18);
            this.philosopherListBox.Name = "philosopherListBox";
            this.philosopherListBox.Size = new System.Drawing.Size(164, 106);
            this.philosopherListBox.TabIndex = 26;
            // 
            // createPhilosopherButton
            // 
            this.createPhilosopherButton.Location = new System.Drawing.Point(296, 69);
            this.createPhilosopherButton.Name = "createPhilosopherButton";
            this.createPhilosopherButton.Size = new System.Drawing.Size(75, 23);
            this.createPhilosopherButton.TabIndex = 25;
            this.createPhilosopherButton.Text = "Create";
            this.createPhilosopherButton.UseVisualStyleBackColor = true;
            this.createPhilosopherButton.Click += new System.EventHandler(this.createPhilosopherButton_Click);
            // 
            // dateTextBox
            // 
            this.dateTextBox.Location = new System.Drawing.Point(77, 113);
            this.dateTextBox.Name = "dateTextBox";
            this.dateTextBox.Size = new System.Drawing.Size(190, 20);
            this.dateTextBox.TabIndex = 24;
            // 
            // quoteTextBox
            // 
            this.quoteTextBox.Location = new System.Drawing.Point(77, 71);
            this.quoteTextBox.Name = "quoteTextBox";
            this.quoteTextBox.Size = new System.Drawing.Size(190, 20);
            this.quoteTextBox.TabIndex = 22;
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(77, 33);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(190, 20);
            this.nameTextBox.TabIndex = 20;
            // 
            // dateLabel
            // 
            this.dateLabel.Location = new System.Drawing.Point(25, 113);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(100, 23);
            this.dateLabel.TabIndex = 23;
            this.dateLabel.Text = "Date:";
            // 
            // quoteLabel
            // 
            this.quoteLabel.Location = new System.Drawing.Point(25, 71);
            this.quoteLabel.Name = "quoteLabel";
            this.quoteLabel.Size = new System.Drawing.Size(100, 25);
            this.quoteLabel.TabIndex = 21;
            this.quoteLabel.Text = "Quote:";
            // 
            // nameLabel
            // 
            this.nameLabel.Location = new System.Drawing.Point(25, 33);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(100, 23);
            this.nameLabel.TabIndex = 19;
            this.nameLabel.Text = "Name:";
            // 
            // carColorTextBox
            // 
            this.carColorTextBox.Location = new System.Drawing.Point(77, 102);
            this.carColorTextBox.Name = "carColorTextBox";
            this.carColorTextBox.Size = new System.Drawing.Size(190, 20);
            this.carColorTextBox.TabIndex = 6;
            // 
            // dogColorTextBox
            // 
            this.dogColorTextBox.Location = new System.Drawing.Point(77, 68);
            this.dogColorTextBox.Name = "dogColorTextBox";
            this.dogColorTextBox.Size = new System.Drawing.Size(190, 20);
            this.dogColorTextBox.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(629, 602);
            this.Controls.Add(this.philosopherGroupBox);
            this.Controls.Add(this.dogGroupBox);
            this.Controls.Add(this.carGroupBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.carGroupBox.ResumeLayout(false);
            this.carGroupBox.PerformLayout();
            this.dogGroupBox.ResumeLayout(false);
            this.dogGroupBox.PerformLayout();
            this.philosopherGroupBox.ResumeLayout(false);
            this.philosopherGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox carGroupBox;
        private System.Windows.Forms.GroupBox dogGroupBox;
        private System.Windows.Forms.Label makeLabel;
        private System.Windows.Forms.GroupBox philosopherGroupBox;
        private System.Windows.Forms.Label colorLabel;
        private System.Windows.Forms.Label modelLabel;
        private System.Windows.Forms.TextBox modelTextBox;
        private System.Windows.Forms.TextBox makeTextBox;
        private System.Windows.Forms.ListBox carListBox;
        private System.Windows.Forms.Button createCarButton;
        private System.Windows.Forms.TextBox breedTextBox;
        private System.Windows.Forms.Label weightLabel;
        private System.Windows.Forms.Label dogColorLabel;
        private System.Windows.Forms.Label breedLabel;
        private System.Windows.Forms.ListBox dogListBox;
        private System.Windows.Forms.Button createDogButton;
        private System.Windows.Forms.TextBox weightTextBox;
        private System.Windows.Forms.ListBox philosopherListBox;
        private System.Windows.Forms.Button createPhilosopherButton;
        private System.Windows.Forms.TextBox dateTextBox;
        private System.Windows.Forms.TextBox quoteTextBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Label quoteLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox carColorTextBox;
        private System.Windows.Forms.TextBox dogColorTextBox;
    }
}

