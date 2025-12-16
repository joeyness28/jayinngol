using System;
using System.Windows.Forms;
using christphil.Model;
using christphil.Repository;
namespace christphil
{
    public partial class Form1 : Form
    {
        private readonly ResidentRepository repository = new ResidentRepository();

        public Form1()
        {
            InitializeComponent();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = repository.GetAll();
            dataGridView1.ClearSelection();
            this.Tag = null; // store selected ID
        }
        private void ClearFields()
        {
            txtName.Text = "";
            txtAge.Text = "";
            txtSex.Text = "";
            txtContact.Text = "";
            this.Tag = null; // reset selected ID
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Please fill in Name and Age.");
                return;
            }

            try
            {
                // Create new Resident object
                Resident resident = new Resident
                {
                    Name = txtName.Text,
                    Age = int.Parse(txtAge.Text),
                    Sex = txtSex.Text,
                    ContactNo = txtContact.Text
                };

                // Add to database via repository
                repository.Add(resident);

                MessageBox.Show("Record Added Successfully!");

                // Refresh DataGridView
                LoadData();

                // Clear TextBoxes
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            try
            {
                // Get selected ID
                int id = Convert.ToInt32(this.Tag);

                // Delete from database via repository
                repository.Delete(id);

                MessageBox.Show("Record Deleted Successfully!");

                // Refresh DataGridView
                LoadData();

                // Clear input fields
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Please fill in Name and Age.");
                return;
            }

            try
            {
                // Create Resident object with updated values
                Resident resident = new Resident
                {
                    Id = Convert.ToInt32(this.Tag), // use selected ID
                    Name = txtName.Text,
                    Age = int.Parse(txtAge.Text),
                    Sex = txtSex.Text,
                    ContactNo = txtContact.Text
                };

                // Update in database via repository
                repository.Update(resident);

                MessageBox.Show("Record Updated Successfully!");

                // Refresh DataGridView
                LoadData();

                // Clear input fields
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];

                txtName.Text = row.Cells[1].Value.ToString();      // Name
                txtAge.Text = row.Cells[2].Value.ToString();       // Age
                txtSex.Text = row.Cells[3].Value.ToString();       // Sex
                txtContact.Text = row.Cells[4].Value.ToString();   // ContactNo

                this.Tag = row.Cells[0].Value;                     // Id
            }
        }
    }
}