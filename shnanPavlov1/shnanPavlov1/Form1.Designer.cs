namespace shnanPavlov1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtPilot = new TextBox();
            label4 = new Label();
            cmbCar = new ComboBox();
            label5 = new Label();
            cmbTrack = new ComboBox();
            label6 = new Label();
            txtTime = new TextBox();
            label7 = new Label();
            lstResults = new ListBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblCount = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 78);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Пилот";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(238, 28);
            label2.TabIndex = 1;
            label2.Text = "Учебный автосимулятор";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 37);
            label3.Name = "label3";
            label3.Size = new Size(201, 15);
            label3.TabIndex = 2;
            label3.Text = "Первый прототип журнала заездов";
            // 
            // txtPilot
            // 
            txtPilot.Location = new Point(97, 75);
            txtPilot.Name = "txtPilot";
            txtPilot.Size = new Size(153, 23);
            txtPilot.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 120);
            label4.Name = "label4";
            label4.Size = new Size(76, 15);
            label4.TabIndex = 4;
            label4.Text = "Автомобиль";
            // 
            // cmbCar
            // 
            cmbCar.FormattingEnabled = true;
            cmbCar.Location = new Point(97, 120);
            cmbCar.Name = "cmbCar";
            cmbCar.Size = new Size(153, 23);
            cmbCar.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 170);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 6;
            label5.Text = "Трасса";
            // 
            // cmbTrack
            // 
            cmbTrack.FormattingEnabled = true;
            cmbTrack.Location = new Point(97, 167);
            cmbTrack.Name = "cmbTrack";
            cmbTrack.Size = new Size(153, 23);
            cmbTrack.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 219);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 8;
            label6.Text = "Время, с";
            // 
            // txtTime
            // 
            txtTime.Location = new Point(97, 219);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(153, 23);
            txtTime.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(293, 75);
            label7.Name = "label7";
            label7.Size = new Size(69, 15);
            label7.TabIndex = 10;
            label7.Text = "Результаты";
            // 
            // lstResults
            // 
            lstResults.FormattingEnabled = true;
            lstResults.Location = new Point(293, 96);
            lstResults.Name = "lstResults";
            lstResults.ScrollAlwaysVisible = true;
            lstResults.Size = new Size(216, 139);
            lstResults.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(13, 385);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(134, 23);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Добавить результат";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(175, 385);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(134, 23);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Удалить выбранное";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(339, 385);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(134, 23);
            btnClear.TabIndex = 14;
            btnClear.Text = "Очистить поля";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(16, 426);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(144, 15);
            lblCount.TabIndex = 15;
            lblCount.Text = "Добаленно результатов :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCount);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lstResults);
            Controls.Add(label7);
            Controls.Add(txtTime);
            Controls.Add(label6);
            Controls.Add(cmbTrack);
            Controls.Add(label5);
            Controls.Add(cmbCar);
            Controls.Add(label4);
            Controls.Add(txtPilot);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtPilot;
        private Label label4;
        private ComboBox cmbCar;
        private Label label5;
        private ComboBox cmbTrack;
        private Label label6;
        private TextBox txtTime;
        private Label label7;
        private ListBox lstResults;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;
        private Label lblCount;
    }
}
