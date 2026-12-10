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
    public partial class TransactionHistoryForm : Form
    {
        public TransactionHistoryForm(int userID)
        {
            InitializeComponent();

            List<Transaction> transactions =
                DatabaseHelper.GetTransactions(userID);

            dgvTransactions.DataSource = transactions;
        }

        private void TransactionHistoryForm_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
