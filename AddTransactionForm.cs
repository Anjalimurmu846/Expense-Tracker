using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpenseTracker
{
    public partial class AddTransactionForm : Form
    {
        private int loggedInUserID;
        public AddTransactionForm(int userID)
        {
            InitializeComponent();

            loggedInUserID = userID;
           // MessageBox.Show("Transaction Form User ID: " + loggedInUserID);


            cmbType.Items.Add("Expense");
            cmbType.Items.Add("Income");

            // Add expense categories
            cmbCategory.Items.Add("Food");
            cmbCategory.Items.Add("Travel");
            cmbCategory.Items.Add("Shopping");
            cmbCategory.Items.Add("Bills");
            cmbCategory.Items.Add("Education");
            cmbCategory.Items.Add("Health");
            cmbCategory.Items.Add("Salary");
            cmbCategory.Items.Add("Other");

            // Select the first item by default
            cmbType.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;

        }
        public void SetTransactionType(string type)
        {
            cmbType.SelectedItem = type;
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount greater than zero.");
                txtAmount.Focus();
                return;
            }

            Transaction transaction = new Transaction();
            transaction.UserID = loggedInUserID;

            transaction.Type = cmbType.Text;
            transaction.Amount = amount;
            transaction.Category = cmbCategory.Text;
            transaction.Date = dtpDate.Value;
            transaction.Description = txtDescription.Text;

            try
            {
                // Save transaction into SQL Server
                DatabaseHelper.SaveTransaction(transaction);

                // Keep it in the list for the dashboard and history
                Form1.Transactions.Add(transaction);

                MessageBox.Show("Transaction saved successfully!");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving transaction: " + ex.Message);
            }
        }

    }
}
