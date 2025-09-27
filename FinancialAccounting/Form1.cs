using FinancialAccounting.BLL;
using FinancialAccounting.DAL;
using FinancialAccounting.Models;

namespace FinancialAccounting
{
    public partial class Form1 : Form
    {
        FileDataBase fileDataBase;
        SaveLoadData sld;
        public Form1()
        {
            InitializeComponent();
            fileDataBase = Settings.LoadSetting();
            sld = new SaveLoadData(fileDataBase.DatabasePath);
            FillTableIn();
            FillTableOut();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Finance finance = new Finance()
            {
                Id = Guid.NewGuid(),
                Description = txt_in_comment.Text,
                Amount = Convert.ToDecimal(txt_in_suma.Text),
                Date = dateTimePicker1.Value,
                Type = true
            };
            if (finance.Amount > 0)
            {
                sld.SaveData(finance);
                FillTableIn();
            }
            else
            {
                MessageBox.Show("Сума повинна бути більшою за 0", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        //Заповнення таблиці доходів
        private void FillTableIn()
        {
            dgrv_in.Rows.Clear();
            List<Finance>? finances = sld.LoadData(true);
            if (finances == null)
            {
                return;
            }
            int i = 0;
            foreach (var finance in finances)
            {
                dgrv_in.Rows.Add();
                dgrv_in.Rows[i].Cells["Id"].Value = finance.Id.ToString();
                dgrv_in.Rows[i].Cells["Description"].Value = finance.Description;
                dgrv_in.Rows[i].Cells["Amount"].Value = finance.Amount.ToString();
                dgrv_in.Rows[i].Cells["Date"].Value = finance.Date.ToString();
                i++;
            }
        }
        //Заповнення таблиці видатків
        private void FillTableOut()
        {
            List<Finance>? finances = sld.LoadData(false);
            dgrv_out.Rows.Clear();
            if (finances == null)
            {
                return;
            }
            int i = 0;
            foreach (var finance in finances)
            {
                dgrv_out.Rows.Add();
                dgrv_out.Rows[i].Cells["IdOut"].Value = finance.Id.ToString();
                dgrv_out.Rows[i].Cells["DescriptionOut"].Value = finance.Description;
                dgrv_out.Rows[i].Cells["AmountOut"].Value = finance.Amount.ToString();
                dgrv_out.Rows[i].Cells["DateOut"].Value = finance.Date.ToString();
                i++;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FillTableIn();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int currentRowIndex = dgrv_in.CurrentCell.RowIndex;
            if (currentRowIndex >= 0)
            {
                Guid Id = Guid.Parse(dgrv_in.Rows[currentRowIndex].Cells["Id"].Value.ToString());
                DialogResult result = MessageBox.Show("Ви дійсно хочете видалити цей запис?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    sld.Delete(Id);
                    FillTableIn();
                }
            }

        }

        private void btn_out_add_Click(object sender, EventArgs e)
        {
            Finance finance = new Finance()
            {
                Id = Guid.NewGuid(),
                Description = txt_out_coment.Text,
                Amount = Convert.ToDecimal(txt_out_suma.Text),
                Date = dateTimePicker2.Value,
                Type = false
            };
            if (finance.Amount > 0)
            {
                sld.SaveData(finance);
                FillTableOut();
            }
            else
            {
                MessageBox.Show("Сума повинна бути більшою за 0", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btn_out_refresh_Click(object sender, EventArgs e)
        {
            FillTableOut();
        }

        private void btn_out_delete_Click(object sender, EventArgs e)
        {
            int currentRowIndex = dgrv_out.CurrentCell.RowIndex;
            if (currentRowIndex >= 0)
            {
                Guid Id = Guid.Parse(dgrv_out.Rows[currentRowIndex].Cells["IdOut"].Value.ToString());
                DialogResult result = MessageBox.Show("Ви дійсно хочете видалити цей запис?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    sld.Delete(Id);
                    FillTableOut();
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Ви дійсно хочете вийти?", "Підтвердження виходу", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDilog = new OpenFileDialog();
            openFileDilog.Filter = "JSON files (*.json)|*.json";
            if (openFileDilog.ShowDialog() == DialogResult.OK)
            {
                sld.FilePath = openFileDilog.FileName;
                FillTableIn();
                FillTableOut();
                fileDataBase.DatabasePath = sld.FilePath;
                Settings.SaveSetting(fileDataBase);
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "JSON files (*.json)|*.json";
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                sld.FilePath = saveFile.FileName;
                FillTableIn();
                FillTableOut();
                fileDataBase.DatabasePath = sld.FilePath;
                Settings.SaveSetting(fileDataBase);
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportInFrm reportIn = new ReportInFrm(sld);
            reportIn.ShowDialog();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportOutFrm reportOut = new ReportOutFrm(sld);
            reportOut.ShowDialog();
        }
    }
}
