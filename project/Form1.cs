using System;
using System.Windows.Forms;

namespace project
{
    public partial class Form1 : Form
    {
        // Constructor
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Nothing needed for now
        }

        // BUTTON: Guests (Toolbox: Button)
        private void btnGuests_Click(object sender, EventArgs e)
        {
            FormGuests f = new FormGuests();
            f.Show();
        }

        // BUTTON: Rooms (Toolbox: Button)
        private void btnRooms_Click(object sender, EventArgs e)
        {
            FormRooms f = new FormRooms();
            f.Show();
        }

        // BUTTON: Reservations (Toolbox: Button)
        private void btnReservations_Click(object sender, EventArgs e)
        {
            FormReservations f = new FormReservations();
            f.Show();
        }
    }
}
