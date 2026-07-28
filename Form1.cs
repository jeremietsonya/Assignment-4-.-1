using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_4_._1
{
    public partial class Form1 : Form
    {
        private Dictionary<string, Person> phoneBook = new Dictionary<string, Person>(StringComparer.OrdinalIgnoreCase);
        private BindingSource bindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            dgvContacts.DataSource = bindingSource;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            bindingSource.DataSource = phoneBook.Values.ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var first = txtFirstName.Text.Trim();
            var last = txtLastName.Text.Trim();
            if (string.IsNullOrWhiteSpace(first) && string.IsNullOrWhiteSpace(last))
            {
                MessageBox.Show("Enter first name or last name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var key = (first + " " + last).Trim();
            var person = new Person
            {
                FirstName = first,
                LastName = last,
                MobilePhone = txtMobile.Text.Trim(),
                WorkPhone = txtWork.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            if (phoneBook.ContainsKey(key))
            {
                var res = MessageBox.Show("A contact with this name already exists. Overwrite?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.No) return;
            }

            phoneBook[key] = person;
            RefreshGrid();
            ClearEntryFields();
        }

        private void ClearEntryFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtMobile.Text = "";
            txtWork.Text = "";
            txtAddress.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Select a contact to delete from the grid.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var person = dgvContacts.CurrentRow.DataBoundItem as Person;
            if (person == null) return;
            var key = (person.FirstName + " " + person.LastName).Trim();
            var res = MessageBox.Show($"Delete {key}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                phoneBook.Remove(key);
                RefreshGrid();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var key = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Enter a name to search (First Last).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (phoneBook.TryGetValue(key, out var person))
            {
                // show details in entry fields
                txtFirstName.Text = person.FirstName;
                txtLastName.Text = person.LastName;
                txtMobile.Text = person.MobilePhone;
                txtWork.Text = person.WorkPhone;
                txtAddress.Text = person.Address;

                // select row in grid
                for (int i = 0; i < dgvContacts.Rows.Count; i++)
                {
                    var rowPerson = dgvContacts.Rows[i].DataBoundItem as Person;
                    if (rowPerson != null && string.Equals((rowPerson.FirstName + " " + rowPerson.LastName).Trim(), key, StringComparison.OrdinalIgnoreCase))
                    {
                        dgvContacts.CurrentCell = dgvContacts.Rows[i].Cells[0];
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Contact not found.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvContacts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var person = dgvContacts.Rows[e.RowIndex].DataBoundItem as Person;
            if (person == null) return;
            txtFirstName.Text = person.FirstName;
            txtLastName.Text = person.LastName;
            txtMobile.Text = person.MobilePhone;
            txtWork.Text = person.WorkPhone;
            txtAddress.Text = person.Address;
        }
    }
}
