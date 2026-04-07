using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MimeKit;
using Project2EmailNight.Dtos;
using Project2EmailNight.Entities;

namespace Project2EmailNight.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(UserRegisterDto userRegisterDto)
        {
            Random random = new Random();
            int code = random.Next(100000, 999999);

            AppUser appUser = new AppUser()
            {
                Name = userRegisterDto.Name,
                Surname = userRegisterDto.Surname,
                UserName = userRegisterDto.Email,
                Email = userRegisterDto.Email,
                ConfirmCode = code.ToString()
            };
            var result = await _userManager.CreateAsync(appUser, userRegisterDto.Password);

            if (result.Succeeded)
            {
                MimeMessage mimeMessage = new MimeMessage();

                MailboxAddress mailboxAddressFrom = new MailboxAddress("Admin Identity", "fur.zsoy@gmail.com");
                mimeMessage.From.Add(mailboxAddressFrom);

                MailboxAddress mailboxAddressTo = new MailboxAddress("User", appUser.Email);
                mimeMessage.To.Add(mailboxAddressTo);

                mimeMessage.Subject = "Kayıt Onay Kodu";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.TextBody = "Kayıt işlemini tamamlamak için onay kodunuz: " + code;
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                SmtpClient client = new SmtpClient();
                client.Connect("smtp.gmail.com", 587, false);
                client.Authenticate("fur.zsoy@gmail.com", "key");
                client.Send(mimeMessage);
                client.Disconnect(true);

                TempData["Mail"] = appUser.Email;
                return RedirectToAction("ConfirmMail");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return View(); 
        }

        [HttpGet]
        public IActionResult ConfirmMail()
        {
            var value = TempData["Mail"];
            ViewBag.v = value;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmMail(ConfirmMailDto confirmMailDto)
        {
            var user = await _userManager.FindByEmailAsync(confirmMailDto.Mail);
            if (user != null && user.ConfirmCode == confirmMailDto.ConfirmCode.ToString())
            {
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);
                return RedirectToAction("Index", "Login"); 
            }
            
            ModelState.AddModelError("", "Hatalı doğrulama kodu girdiniz.");
            return View(confirmMailDto);
        }
    }
}
