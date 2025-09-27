namespace FinancialAccounting
{
    partial class ReportOutFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox_dgv = new GroupBox();
            dataGridView1 = new DataGridView();
            IdOut = new DataGridViewTextBoxColumn();
            DescriptionOut = new DataGridViewTextBoxColumn();
            AmountOut = new DataGridViewTextBoxColumn();
            DateOut = new DataGridViewTextBoxColumn();
            groupBox_manage = new GroupBox();
            button2 = new Button();
            button1 = new Button();
            lbl_amount = new Label();
            label3 = new Label();
            btn_equip = new Button();
            dtp_end = new DateTimePicker();
            dtp_Start = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            groupBox_dgv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox_manage.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox_dgv
            // 
            groupBox_dgv.Controls.Add(dataGridView1);
            groupBox_dgv.Font = new Font("Segoe UI", 14F);
            groupBox_dgv.Location = new Point(11, 16);
            groupBox_dgv.Margin = new Padding(3, 4, 3, 4);
            groupBox_dgv.Name = "groupBox_dgv";
            groupBox_dgv.Padding = new Padding(3, 4, 3, 4);
            groupBox_dgv.Size = new Size(1515, 669);
            groupBox_dgv.TabIndex = 0;
            groupBox_dgv.TabStop = false;
            groupBox_dgv.Text = "Таблиця витрат";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IdOut, DescriptionOut, AmountOut, DateOut });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 36);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1509, 629);
            dataGridView1.TabIndex = 0;
            // 
            // IdOut
            // 
            IdOut.HeaderText = "Column1";
            IdOut.MinimumWidth = 6;
            IdOut.Name = "IdOut";
            IdOut.Visible = false;
            // 
            // DescriptionOut
            // 
            DescriptionOut.HeaderText = "Опис витрати";
            DescriptionOut.MinimumWidth = 6;
            DescriptionOut.Name = "DescriptionOut";
            // 
            // AmountOut
            // 
            AmountOut.HeaderText = "Сума";
            AmountOut.MinimumWidth = 6;
            AmountOut.Name = "AmountOut";
            // 
            // DateOut
            // 
            DateOut.HeaderText = "Дата";
            DateOut.MinimumWidth = 6;
            DateOut.Name = "DateOut";
            // 
            // groupBox_manage
            // 
            groupBox_manage.Controls.Add(button2);
            groupBox_manage.Controls.Add(button1);
            groupBox_manage.Controls.Add(lbl_amount);
            groupBox_manage.Controls.Add(label3);
            groupBox_manage.Controls.Add(btn_equip);
            groupBox_manage.Controls.Add(dtp_end);
            groupBox_manage.Controls.Add(dtp_Start);
            groupBox_manage.Controls.Add(label2);
            groupBox_manage.Controls.Add(label1);
            groupBox_manage.Font = new Font("Segoe UI", 14F);
            groupBox_manage.Location = new Point(11, 693);
            groupBox_manage.Margin = new Padding(3, 4, 3, 4);
            groupBox_manage.Name = "groupBox_manage";
            groupBox_manage.Padding = new Padding(3, 4, 3, 4);
            groupBox_manage.Size = new Size(1515, 227);
            groupBox_manage.TabIndex = 1;
            groupBox_manage.TabStop = false;
            groupBox_manage.Text = "Керування";
            // 
            // button2
            // 
            button2.Location = new Point(1333, 153);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(165, 43);
            button2.TabIndex = 8;
            button2.Text = "Закрити";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(557, 144);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(181, 43);
            button1.TabIndex = 7;
            button1.Text = "Всі записи";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lbl_amount
            // 
            lbl_amount.AutoSize = true;
            lbl_amount.Location = new Point(627, 60);
            lbl_amount.Name = "lbl_amount";
            lbl_amount.Size = new Size(27, 32);
            lbl_amount.TabIndex = 6;
            lbl_amount.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(557, 59);
            label3.Name = "label3";
            label3.Size = new Size(70, 32);
            label3.TabIndex = 5;
            label3.Text = "Сума";
            // 
            // btn_equip
            // 
            btn_equip.Location = new Point(359, 60);
            btn_equip.Margin = new Padding(3, 4, 3, 4);
            btn_equip.Name = "btn_equip";
            btn_equip.Size = new Size(181, 128);
            btn_equip.TabIndex = 4;
            btn_equip.Text = "Застосувати";
            btn_equip.UseVisualStyleBackColor = true;
            btn_equip.Click += btn_equip_Click;
            // 
            // dtp_end
            // 
            dtp_end.Location = new Point(119, 144);
            dtp_end.Margin = new Padding(3, 4, 3, 4);
            dtp_end.Name = "dtp_end";
            dtp_end.Size = new Size(233, 39);
            dtp_end.TabIndex = 3;
            // 
            // dtp_Start
            // 
            dtp_Start.Location = new Point(119, 59);
            dtp_Start.Margin = new Padding(3, 4, 3, 4);
            dtp_Start.Name = "dtp_Start";
            dtp_Start.Size = new Size(233, 39);
            dtp_Start.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 153);
            label2.Name = "label2";
            label2.Size = new Size(87, 32);
            label2.TabIndex = 1;
            label2.Text = "Кінець";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 68);
            label1.Name = "label1";
            label1.Size = new Size(107, 32);
            label1.TabIndex = 0;
            label1.Text = "Початок";
            // 
            // ReportOutFrm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1541, 936);
            Controls.Add(groupBox_manage);
            Controls.Add(groupBox_dgv);
            Name = "ReportOutFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Звіт про витрати";
            groupBox_dgv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox_manage.ResumeLayout(false);
            groupBox_manage.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox_dgv;
        private DataGridView dataGridView1;
        private GroupBox groupBox_manage;
        private Label label1;
        private Label label2;
        private DateTimePicker dtp_Start;
        private DateTimePicker dtp_end;
        private Button btn_equip;
        private Label label3;
        private Label lbl_amount;
        private Button button1;
        private DataGridViewTextBoxColumn IdOut;
        private DataGridViewTextBoxColumn DescriptionOut;
        private DataGridViewTextBoxColumn AmountOut;
        private DataGridViewTextBoxColumn DateOut;
        private Button button2;
    }
}