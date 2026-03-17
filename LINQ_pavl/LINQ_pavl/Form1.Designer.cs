namespace LINQ_pavl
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
            this.btnTask1 = new System.Windows.Forms.Button();
            this.listBoxResults = new System.Windows.Forms.ListBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.btnTask2A = new System.Windows.Forms.Button();
            this.btnTask2B = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTask1
            // 
            this.btnTask1.Location = new System.Drawing.Point(24, 110);
            this.btnTask1.Margin = new System.Windows.Forms.Padding(4);
            this.btnTask1.Name = "btnTask1";
            this.btnTask1.Size = new System.Drawing.Size(135, 70);
            this.btnTask1.TabIndex = 0;
            this.btnTask1.Text = "Task1";
            this.btnTask1.UseVisualStyleBackColor = true;
            this.btnTask1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBoxResults
            // 
            this.listBoxResults.FormattingEnabled = true;
            this.listBoxResults.ItemHeight = 22;
            this.listBoxResults.Location = new System.Drawing.Point(337, 9);
            this.listBoxResults.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.Size = new System.Drawing.Size(672, 378);
            this.listBoxResults.TabIndex = 1;
            this.listBoxResults.Tag = "listBoxResults";
            this.listBoxResults.SelectedIndexChanged += new System.EventHandler(this.listBoxResults_SelectedIndexChanged);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(42, 9);
            this.lblCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(78, 22);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "lblCount";
            this.lblCount.Click += new System.EventHandler(this.lblCount_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(24, 44);
            this.txtFilePath.Margin = new System.Windows.Forms.Padding(4);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new System.Drawing.Size(265, 30);
            this.txtFilePath.TabIndex = 3;
            this.txtFilePath.Text = "Введите путь к файлу!!";
            this.txtFilePath.TextChanged += new System.EventHandler(this.txtFilePath_TextChanged);
            // 
            // btnTask2A
            // 
            this.btnTask2A.Location = new System.Drawing.Point(24, 188);
            this.btnTask2A.Margin = new System.Windows.Forms.Padding(4);
            this.btnTask2A.Name = "btnTask2A";
            this.btnTask2A.Size = new System.Drawing.Size(135, 70);
            this.btnTask2A.TabIndex = 4;
            this.btnTask2A.Text = "TASK 2A";
            this.btnTask2A.UseVisualStyleBackColor = true;
            this.btnTask2A.Click += new System.EventHandler(this.btnTask2A_Click);
            // 
            // btnTask2B
            // 
            this.btnTask2B.Location = new System.Drawing.Point(24, 266);
            this.btnTask2B.Margin = new System.Windows.Forms.Padding(4);
            this.btnTask2B.Name = "btnTask2B";
            this.btnTask2B.Size = new System.Drawing.Size(135, 70);
            this.btnTask2B.TabIndex = 5;
            this.btnTask2B.Text = "TASK 2B";
            this.btnTask2B.UseVisualStyleBackColor = true;
            this.btnTask2B.Click += new System.EventHandler(this.btnTask2B_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(24, 344);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(4);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(135, 70);
            this.btnBrowse.TabIndex = 6;
            this.btnBrowse.Text = "Dialog";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1368, 675);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnTask2B);
            this.Controls.Add(this.btnTask2A);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.listBoxResults);
            this.Controls.Add(this.btnTask1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTask1;
        private System.Windows.Forms.ListBox listBoxResults;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnTask2A;
        private System.Windows.Forms.Button btnTask2B;
        private System.Windows.Forms.Button btnBrowse;
    }
}

