namespace ProjectManagerMediator
{
    partial class MainForm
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
            this.txtLog = new System.Windows.Forms.TextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnProgrammer = new System.Windows.Forms.Button();
            this.btnTester = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(12, 12);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(167, 174);
            this.txtLog.TabIndex = 0;
            // 
            // txtMessage
            // 
            this.txtMessage.Location = new System.Drawing.Point(185, 12);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(109, 22);
            this.txtMessage.TabIndex = 1;
            // 
            // btnCustomer
            // 
            this.btnCustomer.Location = new System.Drawing.Point(185, 86);
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.Size = new System.Drawing.Size(109, 31);
            this.btnCustomer.TabIndex = 2;
            this.btnCustomer.Text = "Customer";
            this.btnCustomer.UseVisualStyleBackColor = true;
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);
            // 
            // btnProgrammer
            // 
            this.btnProgrammer.Location = new System.Drawing.Point(185, 122);
            this.btnProgrammer.Name = "btnProgrammer";
            this.btnProgrammer.Size = new System.Drawing.Size(109, 31);
            this.btnProgrammer.TabIndex = 3;
            this.btnProgrammer.Text = "Programmer";
            this.btnProgrammer.UseVisualStyleBackColor = true;
            this.btnProgrammer.Click += new System.EventHandler(this.btnProgrammer_Click);
            // 
            // btnTester
            // 
            this.btnTester.Location = new System.Drawing.Point(185, 155);
            this.btnTester.Name = "btnTester";
            this.btnTester.Size = new System.Drawing.Size(109, 31);
            this.btnTester.TabIndex = 4;
            this.btnTester.Text = "Tester";
            this.btnTester.UseVisualStyleBackColor = true;
            this.btnTester.Click += new System.EventHandler(this.btnTester_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(306, 198);
            this.Controls.Add(this.btnTester);
            this.Controls.Add(this.btnProgrammer);
            this.Controls.Add(this.btnCustomer);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.txtLog);
            this.Name = "MainForm";
            this.Text = "team";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnProgrammer;
        private System.Windows.Forms.Button btnTester;
    }
}

