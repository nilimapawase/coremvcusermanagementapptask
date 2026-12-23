using CoreMvcUserManagementAppTaskUsingEF.Models;

namespace CoreMvcUserManagementAppTaskUsingEF.Services
{
    public class UserService : IUserService
    {
        //db connectivity
        //when we use 10 services then it create instance of each service but dependency injection says that create only one instance and share to all services.only initialize userdbcontext as once and use more times.
        UserTaskDbContext db;

        IExtraService extraService;

        //public UserService()
        //{
        //    db = new UserTaskDbContext();
        //}


        public UserService(UserTaskDbContext db,IExtraService extraService)
        {
            this.db = db;
            this.extraService = extraService;
        }

        public UserRegistrationModel AddUser(UserRegistrationModel r)
        {
            string password = extraService.GeneratePassword(8);
            Tbluser u = new Tbluser()
            {
                UserName = r.UserName,
                BirthDate = r.BirthDate,
                EmailAddress = r.EmailAddress,
                Gender = r.Gender,
                MobileNumber = r.MobileNumber,
                Password=password,
                //Password=r.Password,  //no password field so generate password random from starting at the function.
                ProfilePhoto = r.ProfilePhoto
            };
            db.Tblusers.Add(u);
            db.SaveChanges();

            string message = $"<h2>Dear, {u.UserName} ,</h2><p>Your account has been created successfully.<br/>You can access your account by following login credentials.</p><p>Email Address= {u.EmailAddress} <br/> Password = {u.Password}<br/></p>";
            EmailModel em = new EmailModel()
            {
                UserName = u.UserName,
                EmailAddress = u.EmailAddress,
                Subject = "Registration Confirmation",
                Message = message
            };
            extraService.SendMail(em);

            //first add data into db
            //send mail for rmail confirmation complete.
            //after that it have userid so in useregistrationmodel have not userid then also db have userid so collect data from userregistration model to return user.
            //collect data

            UserRegistrationModel ur = new UserRegistrationModel()
            {
                UserId = u.UserId,
                UserName = u.UserName,
                BirthDate = u.BirthDate,
                EmailAddress = u.EmailAddress,
                Gender = u.Gender,
                MobileNumber = u.MobileNumber,
                ProfilePhoto = u.ProfilePhoto
            };
            return ur;
        }


        public void ChangePassword(ChangePasswordModel c)
        {
            Tbluser u = db.Tblusers.Find(c.UserId);
            u.Password = c.NewPassword;
            db.SaveChanges();

        }

        public UserRegistrationModel UserLogin(UserLoginModel user)
        {
            Tbluser u = db.Tblusers.FirstOrDefault(e =>
            e.EmailAddress.ToLower().Equals(user.EmailAddress.ToLower()) &
            e.Password.ToLower().Equals(user.Password.ToLower()));

            if(u!=null)
            {
                UserRegistrationModel ur = new UserRegistrationModel()
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    BirthDate = u.BirthDate,
                    EmailAddress = u.EmailAddress,
                    Gender = u.Gender,
                    MobileNumber = u.MobileNumber,
                    ProfilePhoto = u.ProfilePhoto
                };
                return ur;
            }
            else
            {
                return null;
            }
        }

        public UserRegistrationModel GetUserByEmail(string email)
        {
            var u = db.Tblusers.FirstOrDefault(x => x.EmailAddress == email);

            if (u == null) return null;

            UserRegistrationModel model = new UserRegistrationModel()
            {
                UserId = u.UserId,
                UserName = u.UserName,
                EmailAddress = u.EmailAddress,
                MobileNumber = u.MobileNumber,
                Gender = u.Gender,
                BirthDate = u.BirthDate,
                ProfilePhoto = u.ProfilePhoto,
                ResetToken = u.ResetToken,
                TokenExpiry = u.TokenExpiry
            };

            return model;
        }

        public void SaveResetToken(string email, string token)
        {
            var user = db.Tblusers.FirstOrDefault(x => x.EmailAddress == email);
            if (user != null)
            {
                user.ResetToken = token;
                user.TokenExpiry = DateTime.Now.AddMinutes(15);
                db.SaveChanges();
            }
        }

        public UserRegistrationModel ValidateToken(string email, string token)
        {
            var u = db.Tblusers.FirstOrDefault(x =>
                x.EmailAddress == email &&
                x.ResetToken == token &&
                x.TokenExpiry > DateTime.Now);

            if (u == null) return null;

            return new UserRegistrationModel()
            {
                UserId = u.UserId,
                EmailAddress = u.EmailAddress,
                ResetToken = u.ResetToken,
                TokenExpiry = u.TokenExpiry
            };
        }

        public void UpdatePassword(string email, string password)
        {
            var user = db.Tblusers.FirstOrDefault(x => x.EmailAddress == email);
            if (user != null)
            {
                user.Password = password;
                user.ResetToken = null;
                user.TokenExpiry = null;
                db.SaveChanges();
            }
        }

    }
}
