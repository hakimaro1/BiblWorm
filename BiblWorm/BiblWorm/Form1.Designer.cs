namespace BiblWorm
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBoxPublishHouse = new System.Windows.Forms.TextBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown3 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown4 = new System.Windows.Forms.NumericUpDown();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonView = new System.Windows.Forms.Button();
            this.labelMagTitle = new System.Windows.Forms.Label();
            this.labelMagVolume = new System.Windows.Forms.Label();
            this.labelMagNumber = new System.Windows.Forms.Label();
            this.labelMagYear = new System.Windows.Forms.Label();
            this.labelMagInvNumber = new System.Windows.Forms.Label();
            this.textBoxMagTitle = new System.Windows.Forms.TextBox();
            this.numericUpDownMagVolume = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownMagNumber = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownMagYear = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownMagInvNumber = new System.Windows.Forms.NumericUpDown();
            this.checkBoxMagTaken = new System.Windows.Forms.CheckBox();
            this.checkBoxMagSubs = new System.Windows.Forms.CheckBox();
            this.buttonAddMagazine = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagInvNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(1, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(315, 396);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.buttonAdd);
            this.tabPage1.Controls.Add(this.checkBox2);
            this.tabPage1.Controls.Add(this.checkBox1);
            this.tabPage1.Controls.Add(this.numericUpDown4);
            this.tabPage1.Controls.Add(this.numericUpDown3);
            this.tabPage1.Controls.Add(this.numericUpDown2);
            this.tabPage1.Controls.Add(this.numericUpDown1);
            this.tabPage1.Controls.Add(this.textBoxPublishHouse);
            this.tabPage1.Controls.Add(this.textBox2);
            this.tabPage1.Controls.Add(this.textBox1);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(307, 370);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Книги";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.buttonAddMagazine);
            this.tabPage2.Controls.Add(this.checkBoxMagSubs);
            this.tabPage2.Controls.Add(this.checkBoxMagTaken);
            this.tabPage2.Controls.Add(this.numericUpDownMagInvNumber);
            this.tabPage2.Controls.Add(this.numericUpDownMagYear);
            this.tabPage2.Controls.Add(this.numericUpDownMagNumber);
            this.tabPage2.Controls.Add(this.numericUpDownMagVolume);
            this.tabPage2.Controls.Add(this.textBoxMagTitle);
            this.tabPage2.Controls.Add(this.labelMagInvNumber);
            this.tabPage2.Controls.Add(this.labelMagYear);
            this.tabPage2.Controls.Add(this.labelMagNumber);
            this.tabPage2.Controls.Add(this.labelMagVolume);
            this.tabPage2.Controls.Add(this.labelMagTitle);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(307, 370);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Журналы";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Автор";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Название";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Издательство";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Количество страниц";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 146);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Год издания";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(11, 182);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Инвентарный";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(11, 216);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Срок пользования";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(182, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(182, 29);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 8;
            // 
            // textBoxPublishHouse
            // 
            this.textBoxPublishHouse.Location = new System.Drawing.Point(182, 62);
            this.textBoxPublishHouse.Name = "textBoxPublishHouse";
            this.textBoxPublishHouse.Size = new System.Drawing.Size(100, 20);
            this.textBoxPublishHouse.TabIndex = 9;
            this.textBoxPublishHouse.TextChanged += new System.EventHandler(this.textBoxPublishHouse_TextChanged);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(182, 112);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown1.TabIndex = 10;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(182, 146);
            this.numericUpDown2.Maximum = new decimal(new int[] {
            2030,
            0,
            0,
            0});
            this.numericUpDown2.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown2.TabIndex = 11;
            this.numericUpDown2.Value = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            // 
            // numericUpDown3
            // 
            this.numericUpDown3.Location = new System.Drawing.Point(182, 174);
            this.numericUpDown3.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.numericUpDown3.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown3.Name = "numericUpDown3";
            this.numericUpDown3.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown3.TabIndex = 12;
            this.numericUpDown3.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDown4
            // 
            this.numericUpDown4.Location = new System.Drawing.Point(182, 208);
            this.numericUpDown4.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numericUpDown4.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown4.Name = "numericUpDown4";
            this.numericUpDown4.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown4.TabIndex = 13;
            this.numericUpDown4.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(14, 264);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(69, 17);
            this.checkBox1.TabIndex = 14;
            this.checkBox1.Text = "Наличие";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(148, 264);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(125, 17);
            this.checkBox2.TabIndex = 15;
            this.checkBox2.Text = "Возвращает в срок";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(467, 382);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(159, 17);
            this.checkBox3.TabIndex = 1;
            this.checkBox3.Text = "Сортировка по инвентарю";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(322, 34);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(304, 325);
            this.richTextBox1.TabIndex = 2;
            this.richTextBox1.Text = "";
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(14, 321);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(259, 23);
            this.buttonAdd.TabIndex = 16;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonView
            // 
            this.buttonView.Location = new System.Drawing.Point(322, 378);
            this.buttonView.Name = "buttonView";
            this.buttonView.Size = new System.Drawing.Size(114, 23);
            this.buttonView.TabIndex = 17;
            this.buttonView.Text = "Посмотреть";
            this.buttonView.UseVisualStyleBackColor = true;
            this.buttonView.Click += new System.EventHandler(this.buttonView_Click);
            // 
            // labelMagTitle
            // 
            this.labelMagTitle.AutoSize = true;
            this.labelMagTitle.Location = new System.Drawing.Point(11, 10);
            this.labelMagTitle.Name = "labelMagTitle";
            this.labelMagTitle.Size = new System.Drawing.Size(100, 13);
            this.labelMagTitle.TabIndex = 0;
            this.labelMagTitle.Text = "Название журнала";
            // 
            // labelMagVolume
            // 
            this.labelMagVolume.AutoSize = true;
            this.labelMagVolume.Location = new System.Drawing.Point(11, 50);
            this.labelMagVolume.Name = "labelMagVolume";
            this.labelMagVolume.Size = new System.Drawing.Size(32, 13);
            this.labelMagVolume.TabIndex = 1;
            this.labelMagVolume.Text = "Том";
            // 
            // labelMagNumber
            // 
            this.labelMagNumber.AutoSize = true;
            this.labelMagNumber.Location = new System.Drawing.Point(11, 90);
            this.labelMagNumber.Name = "labelMagNumber";
            this.labelMagNumber.Size = new System.Drawing.Size(41, 13);
            this.labelMagNumber.TabIndex = 2;
            this.labelMagNumber.Text = "Номер";
            // 
            // labelMagYear
            // 
            this.labelMagYear.AutoSize = true;
            this.labelMagYear.Location = new System.Drawing.Point(11, 130);
            this.labelMagYear.Name = "labelMagYear";
            this.labelMagYear.Size = new System.Drawing.Size(25, 13);
            this.labelMagYear.TabIndex = 3;
            this.labelMagYear.Text = "Год";
            // 
            // labelMagInvNumber
            // 
            this.labelMagInvNumber.AutoSize = true;
            this.labelMagInvNumber.Location = new System.Drawing.Point(11, 170);
            this.labelMagInvNumber.Name = "labelMagInvNumber";
            this.labelMagInvNumber.Size = new System.Drawing.Size(76, 13);
            this.labelMagInvNumber.TabIndex = 4;
            this.labelMagInvNumber.Text = "Инвентарный";
            // 
            // textBoxMagTitle
            // 
            this.textBoxMagTitle.Location = new System.Drawing.Point(130, 7);
            this.textBoxMagTitle.Name = "textBoxMagTitle";
            this.textBoxMagTitle.Size = new System.Drawing.Size(150, 20);
            this.textBoxMagTitle.TabIndex = 5;
            // 
            // numericUpDownMagVolume
            // 
            this.numericUpDownMagVolume.Location = new System.Drawing.Point(130, 48);
            this.numericUpDownMagVolume.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownMagVolume.Name = "numericUpDownMagVolume";
            this.numericUpDownMagVolume.Size = new System.Drawing.Size(150, 20);
            this.numericUpDownMagVolume.TabIndex = 6;
            this.numericUpDownMagVolume.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDownMagNumber
            // 
            this.numericUpDownMagNumber.Location = new System.Drawing.Point(130, 88);
            this.numericUpDownMagNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownMagNumber.Name = "numericUpDownMagNumber";
            this.numericUpDownMagNumber.Size = new System.Drawing.Size(150, 20);
            this.numericUpDownMagNumber.TabIndex = 7;
            this.numericUpDownMagNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDownMagYear
            // 
            this.numericUpDownMagYear.Location = new System.Drawing.Point(130, 128);
            this.numericUpDownMagYear.Maximum = new decimal(new int[] {
            2030,
            0,
            0,
            0});
            this.numericUpDownMagYear.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.numericUpDownMagYear.Name = "numericUpDownMagYear";
            this.numericUpDownMagYear.Size = new System.Drawing.Size(150, 20);
            this.numericUpDownMagYear.TabIndex = 8;
            this.numericUpDownMagYear.Value = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            // 
            // numericUpDownMagInvNumber
            // 
            this.numericUpDownMagInvNumber.Location = new System.Drawing.Point(130, 168);
            this.numericUpDownMagInvNumber.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.numericUpDownMagInvNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownMagInvNumber.Name = "numericUpDownMagInvNumber";
            this.numericUpDownMagInvNumber.Size = new System.Drawing.Size(150, 20);
            this.numericUpDownMagInvNumber.TabIndex = 9;
            this.numericUpDownMagInvNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // checkBoxMagTaken
            // 
            this.checkBoxMagTaken.AutoSize = true;
            this.checkBoxMagTaken.Location = new System.Drawing.Point(14, 210);
            this.checkBoxMagTaken.Name = "checkBoxMagTaken";
            this.checkBoxMagTaken.Size = new System.Drawing.Size(69, 17);
            this.checkBoxMagTaken.TabIndex = 10;
            this.checkBoxMagTaken.Text = "Наличие";
            this.checkBoxMagTaken.UseVisualStyleBackColor = true;
            // 
            // checkBoxMagSubs
            // 
            this.checkBoxMagSubs.AutoSize = true;
            this.checkBoxMagSubs.Location = new System.Drawing.Point(130, 210);
            this.checkBoxMagSubs.Name = "checkBoxMagSubs";
            this.checkBoxMagSubs.Size = new System.Drawing.Size(70, 17);
            this.checkBoxMagSubs.TabIndex = 11;
            this.checkBoxMagSubs.Text = "Подписка";
            this.checkBoxMagSubs.UseVisualStyleBackColor = true;
            // 
            // buttonAddMagazine
            // 
            this.buttonAddMagazine.Location = new System.Drawing.Point(14, 250);
            this.buttonAddMagazine.Name = "buttonAddMagazine";
            this.buttonAddMagazine.Size = new System.Drawing.Size(266, 23);
            this.buttonAddMagazine.TabIndex = 12;
            this.buttonAddMagazine.Text = "Добавить журнал";
            this.buttonAddMagazine.UseVisualStyleBackColor = true;
            this.buttonAddMagazine.Click += new System.EventHandler(this.buttonAddMagazine_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(654, 411);
            this.Controls.Add(this.buttonView);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.checkBox3);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Библиотека";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMagInvNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox textBoxPublishHouse;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.NumericUpDown numericUpDown4;
        private System.Windows.Forms.NumericUpDown numericUpDown3;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button buttonView;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Label labelMagTitle;
        private System.Windows.Forms.Label labelMagVolume;
        private System.Windows.Forms.Label labelMagNumber;
        private System.Windows.Forms.Label labelMagYear;
        private System.Windows.Forms.Label labelMagInvNumber;
        private System.Windows.Forms.TextBox textBoxMagTitle;
        private System.Windows.Forms.NumericUpDown numericUpDownMagVolume;
        private System.Windows.Forms.NumericUpDown numericUpDownMagNumber;
        private System.Windows.Forms.NumericUpDown numericUpDownMagYear;
        private System.Windows.Forms.NumericUpDown numericUpDownMagInvNumber;
        private System.Windows.Forms.CheckBox checkBoxMagTaken;
        private System.Windows.Forms.CheckBox checkBoxMagSubs;
        private System.Windows.Forms.Button buttonAddMagazine;
    }
}

