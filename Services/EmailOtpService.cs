using System.Net;
using System.Net.Mail;

namespace EmailOtpGmailDemo.Services
{
    public class EmailOtpService
    {
        private readonly IConfiguration _config;
        private readonly Dictionary<string, (string Otp, DateTime Expiry)> _otpStore = new();

        public EmailOtpService(IConfiguration config)
        {
            _config = config;
        }

        private static string GenerateOtp() 
        {
         return new Random().Next(100000, 999999).ToString();
        }

        public async Task<bool> SendOtpAsync(string email) 
        { 
            var otp = GenerateOtp();
            var expiry = DateTime.UtcNow.AddMinutes(
                int.Parse(_config["OtpSettings:ExpiryMinutes"] ?? "5")
                );

            _otpStore[email] = (otp, expiry);

            var client = new SmtpClient(_config["Email:Host"])
            {
                Port = int.Parse(_config["Email:Port"] ?? "587"),
                Credentials = new NetworkCredential(
                    _config["Email:User"],
                    _config["Email:Pass"]
                    ),
                EnableSsl = true,
            };

            var message = new MailMessage
            {
                From = new MailAddress(_config["Email:User"], "MyApp Verification"),
                Subject = "Your OTP Code",
                Body = $"Your OTP code is: {otp}. It will expire in 5 minutes.",
                IsBodyHtml = false,
            };

            message.To.Add(email);

            await client.SendMailAsync(message);

            return true;
        }

        public bool VerifyOtp(string email, string otp)
        {
            if (!_otpStore.TryGetValue(email, out var entry)) 
            {
                return false;
            }

            if (entry.Expiry < DateTime.UtcNow) 
            {
                _otpStore.Remove(email);
                return false;
            }

            if (entry.Otp == otp) 
            {
                _otpStore.Remove(email);
                return true;
            }
            return false;
        }


    }
}
