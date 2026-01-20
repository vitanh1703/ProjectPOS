using BanHang.Controllers;
using BanHang.Models.Enitties;
using BanHang.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanHang.Views.Forms
{
    public partial class ForgotPass : Form
    {
        private Dictionary<string, Tuple<string, DateTime>> otpStorage = new Dictionary<string, Tuple<string, DateTime>>();
        private UserController _user = new UserController();
        public ForgotPass()
        {
            InitializeComponent();
            txtNewPassword.Enabled = false;
            btnUpdateNewPass.Enabled = false;
        }
        private string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString(); // OTP 6 số
        }

        private bool SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("diema448@gmail.com", "gyykaypfhslrkvew");
                    smtp.EnableSsl = true;

                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress("your-email@gmail.com");
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    smtp.Send(mail);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email: " + ex.Message);
                return false;
            }
        }

        private void btnAuthOTP_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();
            string enteredOtp = txtOTP.Text.Trim();

            if (!otpStorage.ContainsKey(email))
            {
                MessageBox.Show("OTP không tồn tại hoặc đã hết hạn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var otpData = otpStorage[email];

            if (DateTime.Now > otpData.Item2) // Kiểm tra thời gian hết hạn
            {
                otpStorage.Remove(email);
                MessageBox.Show("OTP đã hết hạn. Vui lòng yêu cầu mã mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (otpData.Item1 != enteredOtp) // Kiểm tra mã OTP
            {
                MessageBox.Show("OTP không đúng. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Xác thực OTP thành công, cho phép nhập mật khẩu mới
            txtNewPassword.Enabled = true;
            btnUpdateNewPass.Enabled = true;
        }

        private void btnUpdateNewPass_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Mã hóa mật khẩu mới
            string hashedPass = HashPass.HashPassword(newPassword);

            // Cập nhật mật khẩu vào database
            UpdatePasswordByEmail(email, hashedPass);
            MessageBox.Show("Mật khẩu đã được cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            otpStorage.Remove(email); // Xóa OTP khỏi bộ nhớ
        }

        public static void UpdatePasswordByEmail(string email, string newPassword)
        {
            try
            {
                using (var conn = new ConnectDatabase().GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UpdatePasswordByEmail", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@NewPassword", newPassword);
                        int rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void ptbExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập email đã đăng ký!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra email trong danh sách users đã tải trước đó
            List<UserModel> users = _user.GetAllUser();
            UserModel user = users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());

            if (user == null)
            {
                MessageBox.Show("Email này không tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Tạo mã OTP ngẫu nhiên
            string otpCode = GenerateOTP();
            DateTime expiryTime = DateTime.Now.AddMinutes(5);

            // Lưu OTP vào bộ nhớ tạm thời
            otpStorage[email] = Tuple.Create(otpCode, expiryTime);

            // Gửi email OTP
            bool isSent = SendEmail(email, "Mã OTP đặt lại mật khẩu", $"Mã OTP của bạn là: {otpCode}. Hết hạn sau 5 phút.");
            if (isSent)
            {
                MessageBox.Show("Mã OTP đã được gửi tới email của bạn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Gửi email thất bại. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNewPassword_IconRightClick(object sender, EventArgs e)
        {
            if (txtNewPassword.PasswordChar == '\0')
            {
                txtNewPassword.PasswordChar = '*';
                txtNewPassword.IconRight = Properties.Resources.eye;
            }
            else
            {
                txtNewPassword.PasswordChar = '\0';
                txtNewPassword.IconRight = Properties.Resources.view;
            }
        }
    }
}
