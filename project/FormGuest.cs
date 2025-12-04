using System;
using System.Windows.Forms;

namespace project
{
    public partial class FormGuests : Form
    {
        public FormGuests()
        {
            InitializeComponent();

            // Attach button events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            // Attach DataGridView click event
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void FormGuests_Load(object sender, EventArgs e)
        {
            // Setup DataGridView columns
            dataGridView1.ColumnCount = 4;
            dataGridView1.Columns[0].Name = "Guest ID";
            dataGridView1.Columns[1].Name = "Full Name";
            dataGridView1.Columns[2].Name = "Address";
            dataGridView1.Columns[3].Name = "Contact No";
        }

        // ADD
        private void btnAdd_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
                txtGuestID.Text,
                txtFullName.Text,
                txtAddress.Text,
                txtContact.Text
            );

            MessageBox.Show("Guest added!");
            ClearFields();
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                row.Cells[0].Value = txtGuestID.Text;
                row.Cells[1].Value = txtFullName.Text;
                row.Cells[2].Value = txtAddress.Text;
                row.Cells[3].Value = txtContact.Text;

                MessageBox.Show("Guest updated!");
                ClearFields();
            }
            else
            {
                MessageBox.Show("Select a row to update.");
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
                MessageBox.Show("Guest deleted!");
                ClearFields();
            }
            else
            {
                MessageBox.Show("Select a row to delete.");
            }
        }

        // CLEAR
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Clear TextBoxes
        private void ClearFields()
        {
            txtGuestID.Clear();
            txtFullName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
        }

        private void InitializeComponent()
        {
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            dataGridView1 = new DataGridView();
            GuestID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            Contact = new DataGridViewTextBoxColumn();
            txtContact = new TextBox();
            txtAddress = new TextBox();
            txtFullName = new TextBox();
            txtGuestID = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnClear
            // 
            btnClear.Location = new Point(726, 97);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 112);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(587, 97);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(124, 108);
            btnDelete.TabIndex = 24;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(403, 189);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(169, 57);
            btnUpdate.TabIndex = 23;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(403, 89);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(169, 60);
            btnAdd.TabIndex = 22;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { GuestID, FullName, Address, Contact });
            dataGridView1.Location = new Point(123, 277);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(535, 169);
            dataGridView1.TabIndex = 21;
            // 
            // GuestID
            // 
            GuestID.HeaderText = "Guest ID";
            GuestID.MinimumWidth = 6;
            GuestID.Name = "GuestID";
            GuestID.Width = 125;
            // 
            // FullName
            // 
            FullName.HeaderText = "Full Name";
            FullName.MinimumWidth = 6;
            FullName.Name = "FullName";
            FullName.Width = 125;
            // 
            // Address
            // 
            Address.HeaderText = "Address";
            Address.MinimumWidth = 6;
            Address.Name = "Address";
            Address.Width = 125;
            // 
            // Contact
            // 
            Contact.HeaderText = "Contact No";
            Contact.MinimumWidth = 6;
            Contact.Name = "Contact";
            Contact.Width = 125;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(123, 219);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(247, 27);
            txtContact.TabIndex = 20;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(123, 177);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(247, 27);
            txtAddress.TabIndex = 19;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(123, 135);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(247, 27);
            txtFullName.TabIndex = 18;
            // 
            // txtGuestID
            // 
            txtGuestID.Location = new Point(123, 97);
            txtGuestID.Name = "txtGuestID";
            txtGuestID.Size = new Size(247, 27);
            txtGuestID.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 219);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 16;
            label4.Text = "Contact No.: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 177);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 15;
            label3.Text = "Address:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 135);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 14;
            label2.Text = "Full Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 97);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 13;
            label1.Text = "Guest ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F);
            label5.Location = new Point(49, 9);
            label5.Name = "label5";
            label5.Size = new Size(372, 54);
            label5.TabIndex = 26;
            label5.Text = "Guest Management";
            // 
            // FormGuests
            // 
            ClientSize = new Size(1173, 519);
            Controls.Add(label5);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(txtContact);
            Controls.Add(txtAddress);
            Controls.Add(txtFullName);
            Controls.Add(txtGuestID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormGuests";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        // Load row values into TextBoxes
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtGuestID.Text = row.Cells[0].Value?.ToString();
                txtFullName.Text = row.Cells[1].Value?.ToString();
                txtAddress.Text = row.Cells[2].Value?.ToString();
                txtContact.Text = row.Cells[3].Value?.ToString();
            }
        }
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private TextBox txtContact;
        private TextBox txtAddress;
        private TextBox txtFullName;
        private TextBox txtGuestID;
        private Label label4;
        private Label label3;
        private Label label2;
        private DataGridViewTextBoxColumn GuestID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn Contact;
        private Label label5;
        private Label label1;
    }
}
