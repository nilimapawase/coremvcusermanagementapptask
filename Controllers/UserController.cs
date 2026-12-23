using CoreMvcUserManagementAppTaskUsingEF.Models;
using CoreMvcUserManagementAppTaskUsingEF.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CoreMvcUserManagementAppTaskUsingEF.Controllers
{
    public class UserController : Controller
    {
        IUserService userService;

        IWebHostEnvironment env;
        public UserController(IUserService userService,IWebHostEnvironment env)
        {
            this.userService = userService;
            this.env = env;
        }
        public IActionResult Profile(UserRegistrationModel um)
        {
            string data=HttpContext.Session.GetString("user");

            if (data != null)
            {
                UserRegistrationModel user=JsonConvert.DeserializeObject<UserRegistrationModel>(data);
                return View(user);
            }
            return View();
        }

        public IActionResult ChangePassword()
        {
            string user = HttpContext.Session.GetString("user");
            if (user == null)
            {
                return Redirect("/Account/Login");
            }
            UserRegistrationModel u = (UserRegistrationModel)JsonConvert.DeserializeObject<UserRegistrationModel>(user);
            ChangePasswordModel cp = new ChangePasswordModel()
            {
                UserId = u.UserId,
                EmailAddress = u.EmailAddress
            };
            return View(cp);
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordModel p)
        {

            UserLoginModel ur = new UserLoginModel()
            {
                EmailAddress = p.EmailAddress,
                Password = p.CurrentPassword
            };
            UserRegistrationModel urg = userService.UserLogin(ur);
            if (urg == null)
            {
                ViewBag.errormsg = "Current password not matched";
            }
            else if (p.NewPassword != p.ConfirmPassword)
            {
                ViewBag.errormsg = "New password & Current Password not matched";

            }
            else
            {

                userService.ChangePassword(p);
                ModelState.Clear();
                ViewBag.msg = "Password Changed successfully.";

            }

            string user = HttpContext.Session.GetString("user");
            if (user == null)
            {
                return Redirect("/Account/Login");
            }
            UserRegistrationModel u = (UserRegistrationModel)JsonConvert.DeserializeObject<UserRegistrationModel>(user);
            ChangePasswordModel cp = new ChangePasswordModel()
            {
                UserId = u.UserId,
                EmailAddress = u.EmailAddress
            };
            return View(cp);
        }

        public IActionResult ChangePhoto()
        {
            return View();
        }


        [HttpPost]
        public IActionResult ChangePhoto(UserRegistrationModel r, IFormFile Photo)
        {
            if (Photo != null)
            {
                Random rn = new Random();

                string folder = Path.Combine(env.WebRootPath, "users");
                string filename = r.UserName + rn.Next(1000, 100000) + Path.GetExtension(Photo.FileName);

                string fullpath = Path.Combine(folder, filename);
                FileStream fs = new FileStream(fullpath, FileMode.Create);
                Photo.CopyTo(fs);
                //fs.Close();
                string dbpath = "/Users/" + filename;
                string data = HttpContext.Session.GetString("user");
                UserRegistrationModel user = JsonConvert.DeserializeObject<UserRegistrationModel>(data);
                user.ProfilePhoto = dbpath;
                HttpContext.Session.SetString("user", JsonConvert.SerializeObject(user));
                ViewBag.photopath = dbpath;
                ViewBag.msg = "Photo uploaded successfully";


            }

            return View();
        }

    }
}
