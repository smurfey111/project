namespace project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGuests = new Button();
            btnRooms = new Button();
            btnReservations = new Button();
            SuspendLayout();
            // 
            // btnGuests
            // 
            btnGuests.Location = new Point(185, 111);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(177, 47);
            btnGuests.TabIndex = 0;
            btnGuests.Text = "button1";
            btnGuests.UseVisualStyleBackColor = true;
            btnGuests.Click += btnGuests_Click;
            // 
            // btnRooms
            // 
            btnRooms.Location = new Point(378, 111);
            btnRooms.Name = "btnRooms";
            btnRooms.Size = new Size(177, 47);
            btnRooms.TabIndex = 1;
            btnRooms.Text = "button2";
            btnRooms.UseVisualStyleBackColor = true;
            btnRooms.Click += btnRooms_Click;
            // 
            // btnReservations
            // 
            btnReservations.Location = new Point(574, 111);
            btnReservations.Name = "btnReservations";
            btnReservations.Size = new Size(177, 47);
            btnReservations.TabIndex = 2;
            btnReservations.Text = "button3";
            btnReservations.UseVisualStyleBackColor = true;
            btnReservations.Click += btnReservations_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReservations);
            Controls.Add(btnRooms);
            Controls.Add(btnGuests);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnGuests;
        private Button btnRooms;
        private Button btnReservations;
    }
}
