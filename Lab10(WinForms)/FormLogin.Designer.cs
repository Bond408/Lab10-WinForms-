namespace Lab10_WinForms_
{
    partial class FormLogin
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.rbLoginPassword = new System.Windows.Forms.RadioButton();
            this.rbAuthCode = new System.Windows.Forms.RadioButton();
            this.rbKeyFile = new System.Windows.Forms.RadioButton();
            this.txtAuthCode = new System.Windows.Forms.TextBox();
            this.btnSelectKeyFile = new System.Windows.Forms.Button();
            this.lblKeyFilePath = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(335, 100);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(140, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Авторизация";
            // 
            // txtLogin
            // 
            this.txtLogin.Location = new System.Drawing.Point(316, 219);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(168, 20);
            this.txtLogin.TabIndex = 2;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(316, 245);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(168, 20);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnLogin.Location = new System.Drawing.Point(343, 370);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(86, 31);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMessage.Location = new System.Drawing.Point(301, 307);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 20);
            this.lblMessage.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Yellow;
            this.button1.Location = new System.Drawing.Point(279, 407);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(209, 31);
            this.button1.TabIndex = 7;
            this.button1.Text = "Регистрация нового пользователя";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // rbLoginPassword
            // 
            this.rbLoginPassword.AutoSize = true;
            this.rbLoginPassword.Checked = true;
            this.rbLoginPassword.Location = new System.Drawing.Point(349, 140);
            this.rbLoginPassword.Name = "rbLoginPassword";
            this.rbLoginPassword.Size = new System.Drawing.Size(99, 17);
            this.rbLoginPassword.TabIndex = 8;
            this.rbLoginPassword.TabStop = true;
            this.rbLoginPassword.Text = "Логин/Пароль";
            this.rbLoginPassword.UseVisualStyleBackColor = true;
            this.rbLoginPassword.CheckedChanged += new System.EventHandler(this.rbLoginPassword_CheckedChanged);
            // 
            // rbAuthCode
            // 
            this.rbAuthCode.AutoSize = true;
            this.rbAuthCode.Location = new System.Drawing.Point(349, 163);
            this.rbAuthCode.Name = "rbAuthCode";
            this.rbAuthCode.Size = new System.Drawing.Size(112, 17);
            this.rbAuthCode.TabIndex = 9;
            this.rbAuthCode.Text = "Код авторизации";
            this.rbAuthCode.UseVisualStyleBackColor = true;
            this.rbAuthCode.CheckedChanged += new System.EventHandler(this.rbAuthCode_CheckedChanged);
            // 
            // rbKeyFile
            // 
            this.rbKeyFile.AutoSize = true;
            this.rbKeyFile.Location = new System.Drawing.Point(349, 186);
            this.rbKeyFile.Name = "rbKeyFile";
            this.rbKeyFile.Size = new System.Drawing.Size(80, 17);
            this.rbKeyFile.TabIndex = 10;
            this.rbKeyFile.Text = "Ключ-файл";
            this.rbKeyFile.UseVisualStyleBackColor = true;
            this.rbKeyFile.CheckedChanged += new System.EventHandler(this.rbKeyFile_CheckedChanged);
            // 
            // txtAuthCode
            // 
            this.txtAuthCode.Location = new System.Drawing.Point(316, 219);
            this.txtAuthCode.Name = "txtAuthCode";
            this.txtAuthCode.Size = new System.Drawing.Size(168, 20);
            this.txtAuthCode.TabIndex = 12;
            // 
            // btnSelectKeyFile
            // 
            this.btnSelectKeyFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSelectKeyFile.Location = new System.Drawing.Point(305, 219);
            this.btnSelectKeyFile.Name = "btnSelectKeyFile";
            this.btnSelectKeyFile.Size = new System.Drawing.Size(193, 31);
            this.btnSelectKeyFile.TabIndex = 13;
            this.btnSelectKeyFile.Text = "Выберите файл-ключ";
            this.btnSelectKeyFile.UseVisualStyleBackColor = false;
            this.btnSelectKeyFile.Click += new System.EventHandler(this.btnSelectKeyFile_Click);
            // 
            // lblKeyFilePath
            // 
            this.lblKeyFilePath.AutoSize = true;
            this.lblKeyFilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblKeyFilePath.Location = new System.Drawing.Point(194, 275);
            this.lblKeyFilePath.Name = "lblKeyFilePath";
            this.lblKeyFilePath.Size = new System.Drawing.Size(0, 20);
            this.lblKeyFilePath.TabIndex = 14;
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblKeyFilePath);
            this.Controls.Add(this.btnSelectKeyFile);
            this.Controls.Add(this.txtAuthCode);
            this.Controls.Add(this.rbKeyFile);
            this.Controls.Add(this.rbAuthCode);
            this.Controls.Add(this.rbLoginPassword);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormLogin";
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton rbLoginPassword;
        private System.Windows.Forms.RadioButton rbAuthCode;
        private System.Windows.Forms.RadioButton rbKeyFile;
        private System.Windows.Forms.TextBox txtAuthCode;
        private System.Windows.Forms.Button btnSelectKeyFile;
        private System.Windows.Forms.Label lblKeyFilePath;
    }
}

