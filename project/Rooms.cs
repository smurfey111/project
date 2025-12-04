using System;
using System.Data;
using System.Windows.Forms;

namespace project
{
    public partial class FormRooms : Form
    {
        public FormRooms()
        {
            InitializeComponent();
        }

        private void FormRooms_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Room Number");
            dt.Columns.Add("Type");
            dt.Columns.Add("Rate");
            dt.Columns.Add("Status");

            dt.Rows.Add("101", "Single", "1000", "Available");
            dt.Rows.Add("102", "Double", "1500", "Occupied");

            dataGridViewRooms.DataSource = dt;
        }

        private void InitializeComponent()
        {
            dataGridViewRooms = new DataGridView();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnAddRoom = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRooms).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewRooms
            // 
            dataGridViewRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRooms.Location = new Point(160, 250);
            dataGridViewRooms.Name = "dataGridViewRooms";
            dataGridViewRooms.RowHeadersWidth = 51;
            dataGridViewRooms.Size = new Size(570, 204);
            dataGridViewRooms.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(172, 178);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(166, 27);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(371, 178);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(168, 27);
            textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(556, 178);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(166, 27);
            textBox3.TabIndex = 3;
            // 
            // btnAddRoom
            // 
            btnAddRoom.Location = new Point(771, 27);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(175, 124);
            btnAddRoom.TabIndex = 4;
            btnAddRoom.Text = "Add Room";
            btnAddRoom.UseVisualStyleBackColor = true;
            btnAddRoom.Click += btnAddRoom_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F);
            label1.Location = new Point(160, 36);
            label1.Name = "label1";
            label1.Size = new Size(342, 54);
            label1.TabIndex = 5;
            label1.Text = "Room Reservation";
            // 
            // FormRooms
            // 
            ClientSize = new Size(1028, 561);
            Controls.Add(label1);
            Controls.Add(btnAddRoom);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(dataGridViewRooms);
            Name = "FormRooms";
            Load += FormRooms_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRooms).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        // BUTTON: Add Room (Toolbox)
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Room created! (Sample)");
        }

        private void FormRooms_Load_1(object sender, EventArgs e)
        {

        }

        private DataGridView dataGridViewRooms;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label1;
        private Button btnAddRoom;

        private void btnAddRoom_Click_1(object sender, EventArgs e)
        {

        }
    }
}
