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
    public partial class Form1 : Form
    {
        private string loggedInUserName = "";
        public int LoggedInUserID { get; set; }
        public LoginForm LoginScreen { get; set; }

        public string LoggedInUserName
        {
            get
            {
                return loggedInUserName;
            }
            set
            {
                loggedInUserName = value;

                if (lblGreeting != null)
                {
                    lblGreeting.Text = "Hello, " + loggedInUserName +
                        "! Here's an overview of your finances.";
                }
            }
        }

        public static List<Transaction> Transactions =
            new List<Transaction>();

        public Form1()
        {
            InitializeComponent();

            lblGreeting.Text = "Hello! Here's an overview of your finances.";

           
        }

        public void UpdateDashboard()
        {
            decimal totalIncome = 0;
            decimal totalExpense = 0;

            List<Transaction> transactions = DatabaseHelper.GetTransactions(LoggedInUserID);

            foreach (Transaction transaction in transactions)
            {
                if (transaction.Type == "Income")
                {
                    totalIncome += transaction.Amount;
                }
                else if (transaction.Type == "Expense")
                {
                    totalExpense += transaction.Amount;
                }
            }

            decimal balance = totalIncome - totalExpense;

            lblIncomeAmount.Text = "₹ " + totalIncome.ToString("N2");
            lblExpenseAmount.Text = "₹ " + totalExpense.ToString("N2");
            lblBalanceAmount.Text = "₹ " + balance.ToString("N2");
            LoadRecentTransactions();
        }


        private void LoadRecentTransactions()
        {
            try
            {
                List<Transaction> transactions =
                    DatabaseHelper.GetTransactions(LoggedInUserID);
                MessageBox.Show("User ID: " + LoggedInUserID +
                "\nTransactions found: " + transactions.Count);

                var recentTransactions = transactions
                    .OrderByDescending(t => t.Date)
                    .Take(5)
                    .ToList();

                dgvRecentTransactions.AutoGenerateColumns = false;
                dgvRecentTransactions.DataSource = null;
                dgvRecentTransactions.DataSource = recentTransactions;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading recent transactions: " + ex.Message);
            }
        }




        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            AddTransactionForm form = new AddTransactionForm(LoggedInUserID);
            form.SetTransactionType("Expense");
            form.ShowDialog();
            UpdateDashboard();
        }

        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            AddTransactionForm form = new AddTransactionForm(LoggedInUserID);
            form.SetTransactionType("Income");
            form.ShowDialog();
            UpdateDashboard();
        }



        private void button3_Click(object sender, EventArgs e)
        {
            TransactionHistoryForm form =
                new TransactionHistoryForm(LoggedInUserID);

            form.ShowDialog();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            UpdateDashboard();
        }

        private void lblIncome_Click(object sender, EventArgs e)
        {

        }

        private void lblIncome_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dgvRecentTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvRecentTransactions.AutoGenerateColumns = false;
            TransactionHistoryForm form =
               new TransactionHistoryForm(LoggedInUserID);

            form.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoginScreen.Show();
                this.Close();
            }
        }
    }
}
