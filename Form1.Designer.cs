namespace project_node
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            splitContainer1 = new SplitContainer();
            pictureBox1 = new PictureBox();
            button5 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            button6 = new Button();
            button4 = new Button();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(4, 3, 4, 3);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.AutoScroll = true;
            splitContainer1.Panel1.BackColor = Color.DarkGray;
            splitContainer1.Panel1.BackgroundImage = (Image)resources.GetObject("splitContainer1.Panel1.BackgroundImage");
            splitContainer1.Panel1.Controls.Add(pictureBox1);
            splitContainer1.Panel1.Controls.Add(button5);
            splitContainer1.Panel1.Controls.Add(button3);
            splitContainer1.Panel1.Controls.Add(button2);
            splitContainer1.Panel1.Controls.Add(button1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.Black;
            splitContainer1.Panel2.Controls.Add(label7);
            splitContainer1.Panel2.Controls.Add(label6);
            splitContainer1.Panel2.Controls.Add(label5);
            splitContainer1.Panel2.Controls.Add(label4);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Panel2.Controls.Add(button6);
            splitContainer1.Panel2.Controls.Add(button4);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(1772, 803);
            splitContainer1.SplitterDistance = 418;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(12, 56);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(401, 337);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // button5
            // 
            button5.BackColor = Color.Black;
            button5.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(60, 702);
            button5.Margin = new Padding(4, 3, 4, 3);
            button5.Name = "button5";
            button5.Size = new Size(324, 64);
            button5.TabIndex = 4;
            button5.Text = "Информация";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Black;
            button3.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(60, 608);
            button3.Margin = new Padding(4, 3, 4, 3);
            button3.Name = "button3";
            button3.Size = new Size(324, 64);
            button3.TabIndex = 2;
            button3.Text = "Редактирование";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(60, 514);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(324, 64);
            button2.TabIndex = 1;
            button2.Text = "Удаление";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Black;
            button1.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(60, 419);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(324, 64);
            button1.TabIndex = 0;
            button1.Text = "Добавление";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(1287, 715);
            label7.Name = "label7";
            label7.Size = new Size(29, 23);
            label7.TabIndex = 16;
            label7.Text = "0";
            // 
            // label6
            // 
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(1044, 715);
            label6.Name = "label6";
            label6.Size = new Size(152, 19);
            label6.TabIndex = 15;
            label6.Text = "Всего удалено : ";
            // 
            // label5
            // 
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(1044, 672);
            label5.Name = "label5";
            label5.Size = new Size(162, 26);
            label5.TabIndex = 14;
            label5.Text = "Всего добавлено :";
            // 
            // label4
            // 
            label4.Font = new Font("Candara", 18F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(1125, 631);
            label4.Name = "label4";
            label4.Size = new Size(136, 32);
            label4.TabIndex = 13;
            label4.Text = "Статистика";
            // 
            // label3
            // 
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(1287, 676);
            label3.Name = "label3";
            label3.Size = new Size(29, 22);
            label3.TabIndex = 12;
            label3.Text = "0";
            // 
            // button6
            // 
            button6.BackColor = Color.Red;
            button6.Font = new Font("Corbel", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button6.Location = new Point(1208, 12);
            button6.Name = "button6";
            button6.Size = new Size(53, 31);
            button6.TabIndex = 10;
            button6.Text = "RU";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DodgerBlue;
            button4.Font = new Font("Corbel", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button4.Location = new Point(1267, 12);
            button4.Name = "button4";
            button4.Size = new Size(53, 31);
            button4.TabIndex = 9;
            button4.Text = "EN";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // label1
            // 
            label1.BackColor = Color.Black;
            label1.Font = new Font("Candara", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(577, 12);
            label1.Name = "label1";
            label1.Size = new Size(226, 31);
            label1.TabIndex = 8;
            label1.Text = "Список приборов";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = SystemColors.ControlLight;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Constantia", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(17, 56);
            dataGridView1.Margin = new Padding(4, 3, 4, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(1302, 572);
            dataGridView1.TabIndex = 7;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightGray;
            groupBox1.Controls.Add(label18);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(17, 634);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1020, 157);
            groupBox1.TabIndex = 29;
            groupBox1.TabStop = false;
            // 
            // label18
            // 
            label18.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label18.ForeColor = Color.Black;
            label18.Location = new Point(695, 128);
            label18.Name = "label18";
            label18.Size = new Size(330, 23);
            label18.TabIndex = 28;
            label18.Text = "0";
            // 
            // label17
            // 
            label17.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label17.ForeColor = Color.Black;
            label17.Location = new Point(695, 93);
            label17.Name = "label17";
            label17.Size = new Size(330, 23);
            label17.TabIndex = 27;
            label17.Text = "0";
            // 
            // label16
            // 
            label16.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(695, 53);
            label16.Name = "label16";
            label16.Size = new Size(330, 23);
            label16.TabIndex = 26;
            label16.Text = "0";
            // 
            // label15
            // 
            label15.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label15.ForeColor = Color.Black;
            label15.Location = new Point(695, 16);
            label15.Name = "label15";
            label15.Size = new Size(330, 23);
            label15.TabIndex = 25;
            label15.Text = "0";
            // 
            // label14
            // 
            label14.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label14.ForeColor = Color.Black;
            label14.Location = new Point(354, 128);
            label14.Name = "label14";
            label14.Size = new Size(335, 23);
            label14.TabIndex = 24;
            label14.Text = "0";
            // 
            // label13
            // 
            label13.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label13.ForeColor = Color.Black;
            label13.Location = new Point(354, 93);
            label13.Name = "label13";
            label13.Size = new Size(335, 23);
            label13.TabIndex = 23;
            label13.Text = "0";
            // 
            // label12
            // 
            label12.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(354, 53);
            label12.Name = "label12";
            label12.Size = new Size(335, 23);
            label12.TabIndex = 22;
            label12.Text = "0";
            // 
            // label11
            // 
            label11.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(354, 16);
            label11.Name = "label11";
            label11.Size = new Size(335, 23);
            label11.TabIndex = 21;
            label11.Text = "0";
            // 
            // label10
            // 
            label10.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(9, 128);
            label10.Name = "label10";
            label10.Size = new Size(339, 23);
            label10.TabIndex = 20;
            label10.Text = "0";
            // 
            // label9
            // 
            label9.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(9, 93);
            label9.Name = "label9";
            label9.Size = new Size(339, 23);
            label9.TabIndex = 19;
            label9.Text = "0";
            // 
            // label8
            // 
            label8.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(9, 53);
            label8.Name = "label8";
            label8.Size = new Size(339, 23);
            label8.TabIndex = 18;
            label8.Text = "0";
            // 
            // label2
            // 
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(9, 16);
            label2.Name = "label2";
            label2.Size = new Size(339, 23);
            label2.TabIndex = 17;
            label2.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1772, 803);
            Controls.Add(splitContainer1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Узел";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private PictureBox pictureBox1;
        private Label label1;
        private Button button4;
        private Button button6;
        private Label label3;
        private Label label5;
        private Label label4;
        private Label label7;
        private Label label6;
        private Label label2;
        private Label label9;
        private Label label8;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private GroupBox groupBox1;
    }
}

