using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentCRUD
{
    public partial class Form1 : Form
    {
        private StudentRepository repo = new StudentRepository();
        private int selectedId = 0;   

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvStudents.CellClick += dgvStudents_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvStudents.DataSource = repo.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load data: " + ex.Message);
            }
        }

        private Student ReadForm()
        {
            return new Student
            {
                Id = selectedId,
                Name = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Department = txtDepartment.Text.Trim()
            };
        }

        private bool IsValid()
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Name is required.");
                return false;
            }
            if (txtEmail.Text.Trim() != "" && !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email.");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtDepartment.Clear();
            selectedId = 0;
            dgvStudents.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValid()) return;
            try
            {
                repo.Add(ReadForm());
                MessageBox.Show("Student added.");
                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a student from the table first.");
                return;
            }
            if (!IsValid()) return;
            try
            {
                repo.Update(ReadForm());
                MessageBox.Show("Student updated.");
                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a student from the table first.");
                return;
            }
            DialogResult answer = MessageBox.Show("Are you sure you want to delete this student?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer == DialogResult.Yes)
            {
                try
                {
                    repo.Delete(selectedId);
                    MessageBox.Show("Student deleted.");
                    LoadData();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   
            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtDepartment.Text = row.Cells["Department"].Value.ToString();
        }
    }
}