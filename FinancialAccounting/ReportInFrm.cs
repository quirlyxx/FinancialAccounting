using FinancialAccounting.DAL;
using FinancialAccounting.Models;
using FinancialAccounting.BLL;

namespace FinancialAccounting
{
    public partial class ReportInFrm : Form
    {
        private SaveLoadData sld;
        private Report report;
        public ReportInFrm(SaveLoadData sld)
        {
            InitializeComponent();
            this.sld = sld;
            report = new Report(sld);
            FillTable();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FillTable()
        {
            dataGridView1.Rows.Clear();
            List<Finance>? finances = sld.LoadData(true);
            if (finances == null)
            {
                return;
            }
            int i = 0;
            foreach (var finance in finances)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells["Id"].Value = finance.Id.ToString();
                dataGridView1.Rows[i].Cells["Description"].Value = finance.Description;
                dataGridView1.Rows[i].Cells["Amount"].Value = finance.Amount.ToString();
                dataGridView1.Rows[i].Cells["Date"].Value = finance.Date.ToString();
                i++;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FillTable();
            lbl_amount.Text = report.Amount(true).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            List<Finance>? finances = sld.LoadData(true);
            if (finances == null)
            {
                return;
            }
            DateTime startDate = dtp_Start.Value.Date;
            DateTime endDate = dtp_end.Value.Date.AddDays(1).AddTicks(-1); ;
            finances = finances.Where(x => x.Date.Date >= startDate && x.Date.Date <= endDate).ToList();
            int i = 0;
            foreach (var finance in finances)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells["Id"].Value = finance.Id.ToString();
                dataGridView1.Rows[i].Cells["Description"].Value = finance.Description;
                dataGridView1.Rows[i].Cells["Amount"].Value = finance.Amount.ToString();
                dataGridView1.Rows[i].Cells["Date"].Value = finance.Date.ToString();
                i++;
            }
            decimal Amount = finances.Sum(x => x.Amount);
            lbl_amount.Text = Amount.ToString();
        }

        private void dtp_Start_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
