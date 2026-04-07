using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using Project2EmailNight.Context;
using Project2EmailNight.Entities;

namespace Project2EmailNight.Controllers
{
    public class MessageController : Controller
    {
        private readonly EmailContex _contex;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContex contex, UserManager<AppUser> userManager)
        {
            _contex = contex;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> CreateMessage()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.SenderEmail = user.Email;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(Message message)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            message.SenderEmail = user.Email;
            message.SendDate = DateTime.Now;
            message.IsStatus = false;
            message.IsStarred = false;
            message.IsDeleted = false;
            _contex.Messages.Add(message);
            _contex.SaveChanges();

          
            MimeMessage mimeMessage = new MimeMessage();
            MailboxAddress mailboxAddressFrom = new MailboxAddress(user.Name + " " + user.Surname, "fur.zsoy@gmail.com");
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo = new MailboxAddress("Alıcı", message.ReceiverEmail);
            mimeMessage.To.Add(mailboxAddressTo);

            mimeMessage.Subject = message.Subject;

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = message.MessageDetail;
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            SmtpClient client = new SmtpClient();
            client.Connect("smtp.gmail.com", 587, false);
            client.Authenticate("fur.zsoy@gmail.com", "tksc yjml vcqw wxsx");
            client.Send(mimeMessage);
            client.Disconnect(true);

            return RedirectToAction("Inbox");
        }

        public async Task<IActionResult> Inbox(string category = "")
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var query = _contex.Messages.Where(x => x.ReceiverEmail == user.Email && x.IsDeleted == false);
            
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(x => x.CategoryName == category);
            }
            
            var messageList = query.OrderByDescending(x => x.SendDate).ToList();
            return View(messageList);
        }

        public IActionResult MessageDetail(int id)
        {
            var message = _contex.Messages.FirstOrDefault(x => x.MessageId == id);
            return View(message);
        }

        public async Task<IActionResult> SendBox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messageList = _contex.Messages
                .Where(x => x.SenderEmail == user.Email && x.IsDeleted == false)
                .OrderByDescending(x => x.SendDate)
                .ToList();
            return View(messageList);
        }

      
        public async Task<IActionResult> StarredMessages()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messageList = _contex.Messages
                .Where(x => (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email)
                    && x.IsStarred == true && x.IsDeleted == false)
                .OrderByDescending(x => x.SendDate)
                .ToList();
            return View(messageList);
        }

      
        public async Task<IActionResult> DeletedMessages()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messageList = _contex.Messages
                .Where(x => (x.ReceiverEmail == user.Email || x.SenderEmail == user.Email)
                    && x.IsDeleted == true)
                .OrderByDescending(x => x.SendDate)
                .ToList();
            return View(messageList);
        }

       
        [HttpPost]
        public IActionResult ToggleStar(int id)
        {
            var message = _contex.Messages.FirstOrDefault(x => x.MessageId == id);
            if (message != null)
            {
                message.IsStarred = !message.IsStarred;
                _contex.SaveChanges();
                return Json(new { success = true, isStarred = message.IsStarred });
            }
            return Json(new { success = false });
        }

        
        [HttpPost]
        public IActionResult DeleteMessage(int id)
        {
            var message = _contex.Messages.FirstOrDefault(x => x.MessageId == id);
            if (message != null)
            {
                message.IsDeleted = true;
                _contex.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        
        [HttpPost]
        public IActionResult RestoreMessage(int id)
        {
            var message = _contex.Messages.FirstOrDefault(x => x.MessageId == id);
            if (message != null)
            {
                message.IsDeleted = false;
                _contex.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
