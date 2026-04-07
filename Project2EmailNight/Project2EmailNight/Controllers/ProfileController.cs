using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project2EmailNight.Context;
using Project2EmailNight.Dtos;
using Project2EmailNight.Entities;

namespace Project2EmailNight.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContex _contex;

        public ProfileController(UserManager<AppUser> userManager, EmailContex contex)
        {
            _userManager = userManager;
            _contex = contex;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            UserEditDto userEditDto = new UserEditDto();
            userEditDto.Name = user.Name;
            userEditDto.Surname = user.Surname;
            userEditDto.Email = user.Email;
            userEditDto.ImageUrl = user.ImageUrl;
            userEditDto.About = user.About;

            // İstatistikler
            var userEmail = user.Email;
            ViewBag.TotalMessages = _contex.Messages.Count(x => x.ReceiverEmail == userEmail || x.SenderEmail == userEmail);
            ViewBag.SentMessages = _contex.Messages.Count(x => x.SenderEmail == userEmail);
            ViewBag.WorkMessages = _contex.Messages.Count(x => (x.ReceiverEmail == userEmail || x.SenderEmail == userEmail) && x.CategoryName == "İş");
            ViewBag.EducationMessages = _contex.Messages.Count(x => (x.ReceiverEmail == userEmail || x.SenderEmail == userEmail) && x.CategoryName == "Eğitim");
            ViewBag.FamilyMessages = _contex.Messages.Count(x => (x.ReceiverEmail == userEmail || x.SenderEmail == userEmail) && x.CategoryName == "Aile");
            ViewBag.StarredMessages = _contex.Messages.Count(x => (x.ReceiverEmail == userEmail || x.SenderEmail == userEmail) && x.IsStarred == true && x.IsDeleted == false);
            ViewBag.DeletedMessages = _contex.Messages.Count(x => (x.ReceiverEmail == userEmail || x.SenderEmail == userEmail) && x.IsDeleted == true);
            ViewBag.UnreadMessages = _contex.Messages.Count(x => x.ReceiverEmail == userEmail && x.IsStatus == false);
            ViewBag.About = user.About;

            return View(userEditDto);
        }

        [HttpPost]
        public async Task<IActionResult> Index(UserEditDto userEditDto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            user.Name = userEditDto.Name;
            user.Surname = userEditDto.Surname;
            user.Email = userEditDto.Email;
            user.About = userEditDto.About;
            if (!string.IsNullOrEmpty(userEditDto.Password))
            {
                if (userEditDto.Password == userEditDto.ConfirmPasword)
                {
                    user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, userEditDto.Password);
                }
                else
                {
                    ModelState.AddModelError("", "Şifreler uyuşmuyor");
                    return View(userEditDto);
                }
            }
            if (userEditDto.Image != null)
            {
                var resource = Directory.GetCurrentDirectory();
                var extension = Path.GetExtension(userEditDto.Image.FileName);
                var imageName = Guid.NewGuid() + extension;
                var saveLocation = resource + "/wwwroot/images/" + imageName;
                var stream = new FileStream(saveLocation, FileMode.Create);
                await userEditDto.Image.CopyToAsync(stream);
                user.ImageUrl = imageName;
            }
            else
            {
                user.ImageUrl = userEditDto.ImageUrl;
            }
            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                return RedirectToAction("Inbox", "Message");
            }
            return View(userEditDto);
        }
    }
}
