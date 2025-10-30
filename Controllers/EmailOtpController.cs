using EmailOtpGmailDemo.Models;
using EmailOtpGmailDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmailOtpGmailDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailOtpController : ControllerBase
    {
        private readonly EmailOtpService _emailOtpService;

        public EmailOtpController(EmailOtpService emailOtpService)
        {
            _emailOtpService = emailOtpService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendOtp([FromBody] EmailOtpRequest req) 
        {
            var sent = await _emailOtpService.SendOtpAsync(req.Email);
            if(!sent) return StatusCode(500, "Failed to send OTP.");
            return Ok("OTP sent successfully.");
        }

        [HttpPost("verify")]
        public IActionResult VerifyOtp([FromBody] VerifyOtpRequest req)
        {
            var valid = _emailOtpService.VerifyOtp(req.Email, req.Otp);
            if(!valid) return BadRequest("Invalid or expired OTP.");
            return Ok("OTP verified successfully.");
        }

    }
}
