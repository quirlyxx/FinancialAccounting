using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FinancialAccounting.DAL;
using FinancialAccounting.Models;
using FinancialAccounting.BLL;

namespace FinancialAccounting
{
    public partial class ReportOutFrm : Form
    {
        private SaveLoadData sld;
        private Report report;
        public ReportOutFrm(SaveLoadData sld)
        {
            InitializeComponent();
            this.sld = sld;
            report = new Report(sld);
            FillTable();
        }

        private void FillTable()
        {
            dataGridView1.Rows.Clear();
            List<Finance>? finances = sld.LoadData(false);
            if (finances == null)
            {
                return;
            }
            int i = 0;
            foreach (var finance in finances)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells["IdOut"].Value = finance.Id.ToString();
                dataGridView1.Rows[i].Cells["DescriptionOut"].Value = finance.Description;
                dataGridView1.Rows[i].Cells["AmountOut"].Value = finance.Amount.ToString();
                dataGridView1.Rows[i].Cells["DateOut"].Value = finance.Date.ToString();
                i++;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FillTable();
            lbl_amount.Text = report.Amount(false).ToString();
        }

        private void btn_equip_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            List<Finance>? finances = sld.LoadData(false);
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
                dataGridView1.Rows[i].Cells["IdOut"].Value = finance.Id.ToString();
                dataGridView1.Rows[i].Cells["DescriptionOut"].Value = finance.Description;
                dataGridView1.Rows[i].Cells["AmountOut"].Value = finance.Amount.ToString();
                dataGridView1.Rows[i].Cells["DateOut"].Value = finance.Date.ToString();
                i++;
            }
            lbl_amount.Text = report.Amount(false, startDate, endDate).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
