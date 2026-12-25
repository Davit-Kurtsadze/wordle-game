namespace Wordle.Desktop
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpAuth = new GroupBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            pnlGame = new Panel();
            txtInput = new TextBox();
            btnSubmitGuess = new Button();
            btnShowStats = new Button();
            grpAuth.SuspendLayout();
            SuspendLayout();
            // 
            // grpAuth
            // 
            grpAuth.Controls.Add(lblEmail);
            grpAuth.Controls.Add(txtEmail);
            grpAuth.Controls.Add(lblPassword);
            grpAuth.Controls.Add(txtPassword);
            grpAuth.Controls.Add(btnLogin);
            grpAuth.Controls.Add(btnRegister);
            grpAuth.Location = new Point(29, 33);
            grpAuth.Margin = new Padding(4, 5, 4, 5);
            grpAuth.Name = "grpAuth";
            grpAuth.Padding = new Padding(4, 5, 4, 5);
            grpAuth.Size = new Size(371, 333);
            grpAuth.TabIndex = 0;
            grpAuth.TabStop = false;
            grpAuth.Text = "ავტორიზაცია / რეგისტრაცია";
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(21, 50);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(143, 33);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(21, 83);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(313, 31);
            txtEmail.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(21, 142);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(143, 33);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(21, 175);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(313, 31);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(21, 242);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(143, 58);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "შესვლა";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(193, 242);
            btnRegister.Margin = new Padding(4, 5, 4, 5);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(143, 58);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "რეგისტრაცია";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // pnlGame
            // 
            pnlGame.Location = new Point(457, 33);
            pnlGame.Margin = new Padding(4, 5, 4, 5);
            pnlGame.Name = "pnlGame";
            pnlGame.Size = new Size(357, 467);
            pnlGame.TabIndex = 2;
            pnlGame.Visible = false;
            // 
            // txtInput
            // 
            txtInput.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            txtInput.Location = new Point(457, 525);
            txtInput.Margin = new Padding(4, 5, 4, 5);
            txtInput.MaxLength = 5;
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(141, 45);
            txtInput.TabIndex = 1;
            txtInput.TextAlign = HorizontalAlignment.Center;
            txtInput.Visible = false;
            // 
            // btnSubmitGuess
            // 
            btnSubmitGuess.Location = new Point(621, 525);
            btnSubmitGuess.Margin = new Padding(4, 5, 4, 5);
            btnSubmitGuess.Name = "btnSubmitGuess";
            btnSubmitGuess.Size = new Size(193, 53);
            btnSubmitGuess.TabIndex = 1;
            btnSubmitGuess.Text = "გაგზავნა";
            btnSubmitGuess.UseVisualStyleBackColor = true;
            btnSubmitGuess.Visible = false;
            btnSubmitGuess.Click += btnSubmitGuess_Click;
            // 
            // btnShowStats
            // 
            btnShowStats.Location = new Point(457, 608);
            btnShowStats.Margin = new Padding(4, 5, 4, 5);
            btnShowStats.Name = "btnShowStats";
            btnShowStats.Size = new Size(357, 58);
            btnShowStats.TabIndex = 0;
            btnShowStats.Text = "ჩემი სტატისტიკა";
            btnShowStats.UseVisualStyleBackColor = true;
            btnShowStats.Visible = false;
            btnShowStats.Click += btnShowStats_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(886, 733);
            Controls.Add(btnShowStats);
            Controls.Add(btnSubmitGuess);
            Controls.Add(txtInput);
            Controls.Add(pnlGame);
            Controls.Add(grpAuth);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Wordle Game";
            Load += Form1_Load_1;
            grpAuth.ResumeLayout(false);
            grpAuth.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpAuth;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Panel pnlGame;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnSubmitGuess;
        private System.Windows.Forms.Button btnShowStats;
    }
}