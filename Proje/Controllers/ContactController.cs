using Microsoft.AspNetCore.Mvc;
using Proje.Models;
using System.Net;
using System.Net.Mail;

namespace Proje.Controllers
{
    public class ContactController : Controller
    {
        private readonly ProjeDbContext _context;
        private readonly IConfiguration _config;

        public ContactController(ProjeDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string fullName, string email, string subject, string message)
        {
            // ✅ 1. DB'ye kaydet
            var contact = new ContactMessage
            {
                FullName = fullName,
                Email = email,
                Subject = subject,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            _context.ContactMessages.Add(contact);
            _context.SaveChanges();

            // ✅ 2. SMTP ile mail gönder
            try
            {
                var from = _config["EmailSettings:From"];
                var password = _config["EmailSettings:Password"];

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(from);
                mail.To.Add(from);
                mail.Subject = subject ?? "Yeni İletişim Mesajı";
                mail.Body =
$@"Yeni mesaj alındı:

Ad Soyad: {fullName}
Email: {email}

Mesaj:
{message}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(from, password);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
            catch
            {
                // Mail hatası siteyi düşürmesin diye boş
            }

            ViewBag.Success = "Mesajınız başarıyla gönderildi.";
            return View();
        }
    }
}
