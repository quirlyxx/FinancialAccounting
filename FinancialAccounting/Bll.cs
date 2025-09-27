using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAccounting
{
    internal class Bll
    {
        public void SumAmount(DataGridView dataGridView, Label lblAmount)
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.Cells["Amount"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["Amount"].Value);
                }
            }
            lblAmount.Text = "Сума: "+total.ToString();
        }
    }
}
