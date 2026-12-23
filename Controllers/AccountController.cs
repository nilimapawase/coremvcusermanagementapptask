using CoreMvcUserManagementAppTaskUsingEF.Models;
using CoreMvcUserManagementAppTaskUsingEF.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CoreMvcUserManagementAppTaskUsingEF.Controllers
{
    public class AccountController : Controller
    {
        //UserTaskDbContext db;

        //public AccountController()
        //{
        //    db = new UserTaskDbContext();
        //}

        //use services as below

        //create instance and give memory as program.cs and use only one connection in overall project.
        IUserService userService;

        IExtraService extraService;

        IWebHostEnvironment env;
        public AccountController(IUserService userService, IExtraService extraService, IWebHostEnvironment env)
        {
            this.userService = userService;
            this.extraService = extraService;
            this.env = env;
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserRegistrationModel r, IFormFile Photo)
        {
            //when username is same then genrate random number in front of username so it identify users photo or image.
            Random rm = new Random();
            string imgname = r.UserName + rm.Next(1000, 100000) + Path.GetExtension(Photo.FileName);
            string imgpath = env.WebRootPath + "/Users/" + imgname;
            FileStream fs = new FileStream(imgpath, FileMode.Create);
            Photo.CopyTo(fs);
            r.ProfilePhoto = imgname;

            //HttpContext.Session.SetString("user",r) r is object not string so convert object into string
            HttpContext.Session.SetString("user", JsonConvert.SerializeObject(r));
            string otp = extraService.GenerateOTP(6);
            HttpContext.Session.SetString("otp", otp);
            string message = $"<h2>Dear {r.UserName}, </h2> <p>Your Email Confirmation Otp is</p><p><h4>{otp}</h4></p>";
            EmailModel em = new EmailModel()
            {
                UserName = r.UserName,
                EmailAddress = r.EmailAddress,
                Subject = "OTP For Email Verification",
                Message = message
            };
            extraService.SendMail(em);
            return RedirectToAction("ConfirmOtp");
        }

        public IActionResult ConfirmOtp()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ConfirmOtp(string user_otp)
        {
            string otp = HttpContext.Session.GetString("otp");
            if (otp == user_otp)
            {
                string u = HttpContext.Session.GetString("user");
                UserRegistrationModel user = (UserRegistrationModel)JsonConvert.DeserializeObject<UserRegistrationModel>(u);
                userService.AddUser(user);
                //ViewBag.msg = "OTP Matched";
                //ViewBag.msg = "User registered successfully. please check your email";
                return RedirectToAction("Login","Account");
            }
            else
            {
                ViewBag.errormsg = "OTP Not Matched";
                return View();
            }
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(UserLoginModel u)
        {

            UserRegistrationModel user = userService.UserLogin(u);
            if (user != null)
            {
                HttpContext.Session.SetString("user", JsonConvert.SerializeObject(user));
                return Redirect("/User/Profile");
            }
            else
            {
                ViewBag.msg = "Invalid email address or password";
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("user");
            return RedirectToAction("Login");
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordModel model)
        {
            var user = userService.GetUserByEmail(model.EmailAddress);

            if (user != null)
            {
                string token = Guid.NewGuid().ToString();

                userService.SaveResetToken(model.EmailAddress, token);

                string link = $"https://localhost:7171/Account/ResetPassword?email={model.EmailAddress}&token={token}";

                string message = $"Click here to reset password: <a href='{link}'>Reset Password</a>";

                EmailModel em = new EmailModel()
                {
                    EmailAddress = model.EmailAddress,
                    Subject = "Reset Password",
                    Message = message
                };

                extraService.SendMail(em);

                ViewBag.msg = "Reset link sent to email";
            }
            else
            {
                ViewBag.errormsg = "Email not found";
            }

            return View();
        }

        public IActionResult ResetPassword(string email, string token)
        {
            var user = userService.ValidateToken(email, token);

            if (user == null)
            {
                return Content("Invalid or expired link");
            }

            ResetPasswordModel m = new ResetPasswordModel()
            {
                EmailAddress = email,
                Token = token
            };

            return View(m);
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordModel model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                ViewBag.errormsg = "Passwords do not match";
                return View(model);
            }

            var user = userService.ValidateToken(model.EmailAddress, model.Token);

            if (user == null)
            {
                return Content("Invalid or expired link");
            }

            userService.UpdatePassword(model.EmailAddress, model.NewPassword);

            ViewBag.msg = "Password updated successfully";
            return View();
        }
    }
}
