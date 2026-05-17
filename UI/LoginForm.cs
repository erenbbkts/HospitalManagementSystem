using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.UI
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private User adminUser = new Admin("admin", "1234");

        public LoginForm()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        private void InitializeComponent()
        {
            this.Text = "Hastane Yönetim Sistemi - Giriş";
            this.Size = new Size(550, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTitle = new Label { Text = "HYS SİSTEMİNE GİRİŞ", Font = new Font("Arial", 20, FontStyle.Bold), Location = new Point(110, 50), AutoSize = true };
            
            lblUsername = new Label { Text = "Kullanıcı Adı:", Font = new Font("Arial", 12), Location = new Point(80, 150), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(220, 148), Width = 220, Font = new Font("Arial", 12) };
            
            lblPassword = new Label { Text = "Şifre:", Font = new Font("Arial", 12), Location = new Point(80, 210), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(220, 208), Width = 220, Font = new Font("Arial", 12), PasswordChar = '*' };
            
            btnLogin = new Button { Text = "Giriş Yap", Location = new Point(220, 280), Width = 220, Height = 50, Font = new Font("Arial", 12, FontStyle.Bold) };
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    throw new Exception("Lütfen kullanıcı adı ve şifreyi boş bırakmayınız.");
                }

                if (txtUsername.Text == adminUser.Username && adminUser.Login(txtPassword.Text))
                {
                    DashboardForm dashboard = new DashboardForm();
                    this.Hide();
                    dashboard.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
