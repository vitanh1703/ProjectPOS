using BanHang.Controllers;
using BanHang.Models.Enitties;
using BanHang.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanHang.Views.Forms
{
    public partial class Login : Form
    {
        private string hashpass = string.Empty;
        private UserController _user = new UserController();
        private int failedLoginAttempts = 0; // Đếm số lần nhập sai
        private DateTime lockEndTime;
        private Timer lockTimer;
        private Dictionary<string, Tuple<string, DateTime>> otpStorage = new Dictionary<string, Tuple<string, DateTime>>();
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (IsAccountLocked())
            {
                MessageBox.Show($"Tài khoản bị khóa đến {lockEndTime:HH:mm:ss}. Vui lòng thử lại sau.");
                return;
            }

            if (string.IsNullOrEmpty(txtUser.Text))
            {
                lbCheckUser.Text = "Vui lòng nhập tài khoản.";
                lbCheckUser.ForeColor = Color.Red;
                return;
            }
            if (txtUser.Text.Length > 50)
            {
                lbCheckUser.Text = "Tên tài khoản không được vượt quá 50 ký tự.";
                lbCheckUser.ForeColor = Color.Red;
                return;
            }
            lbCheckUser.Text = string.Empty;

            if (string.IsNullOrEmpty(txtPass.Text))
            {
                lbCheckPass.Text = "Vui lòng nhập mật khẩu.";
                lbCheckPass.ForeColor = Color.Red;
                return;
            }
            lbCheckPass.Text = string.Empty;

            string username = txtUser.Text.Trim().ToLower();
            string passwordHash = HashPass.HashPassword(txtPass.Text).ToLower();
            List<UserModel> users = _user.GetAllUser(1, 1000);

            var user = users.FirstOrDefault(u => u.UserName.ToLower() == username);

            if (user == null)
            {
                lbCheckUser.Text = "Tài khoản không tồn tại.";
                lbCheckUser.ForeColor = Color.Red;
                return;
            }

            if (user.PasswordHash.ToLower() != passwordHash)
            {
                failedLoginAttempts++;
                lbCheckPass.Text = "Mật khẩu không đúng.";
                lbCheckPass.ForeColor = Color.Red;

                if (failedLoginAttempts >= 3)
                {
                    LockAccount();
                }
                return;
            }

            // Nếu đến đây thì đăng nhập thành công
            failedLoginAttempts = 0;
            Function function = new Function();
            function.init(user);
            function.CheckRole(user);
            function.ShowDialog();
            this.Close();
        }
        private bool IsAccountLocked()
        {
            return DateTime.Now < lockEndTime;
        }

        private void LockAccount()
        {
            lockEndTime = DateTime.Now.AddMinutes(1); // Khóa trong 5 phút
            btnLogin.Enabled = false;
            failedLoginAttempts = 0;

            lockTimer = new Timer();
            lockTimer.Interval = 1000; // 1 giây
            lockTimer.Tick += LockTimer_Tick;
            lockTimer.Start();
        }
        private void LockTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan remainingTime = lockEndTime - DateTime.Now;
            if (remainingTime.TotalSeconds <= 0)
            {
                lockTimer.Stop();
                btnLogin.Enabled = true;
                btnLogin.Text = "Đăng nhập";
            }
            else
            {
                btnLogin.Text = $"Đợi {remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
            }
        }

        private void txtPass_IconRightClick(object sender, EventArgs e)
        {
            if (txtPass.PasswordChar == '\0')
            {
                txtPass.PasswordChar = '*';
                txtPass.IconRight = Properties.Resources.eye;
            }
            else
            {
                txtPass.PasswordChar = '\0';
                txtPass.IconRight = Properties.Resources.view;
            }
        }

        private void btnForgotPass_Click(object sender, EventArgs e)
        {
            ForgotPass frmForgot = new ForgotPass();
            frmForgot.ShowDialog();
            // frmForgot.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
