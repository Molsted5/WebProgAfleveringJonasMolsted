using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Task.Data;
using Task.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace Task.Controllers {
    public class WebUserController : Controller {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly ApplicationDbContext _db;
        public WebUserController(ApplicationDbContext db, IWebHostEnvironment webHost) {
            _db = db;
            webHostEnvironment = webHost;
        }
        
        [Authorize]
        public IActionResult Create() {
            return View();
        }
        [Authorize]
        [HttpPost]
        public IActionResult Create(Pictures pictures) {
            string uniqueFileName = UploadedFile(pictures);
            pictures.ImageUrl = uniqueFileName;
            pictures.Uploader = HttpContext.User.Identity.Name;
            _db.Pictures.Add(pictures); 
            _db.SaveChanges(); 
            return RedirectToAction("Index");
        }
        
        private string UploadedFile(Pictures pictures) {
            string uniqueFileName = null;
            if(pictures.FrontImage != null ) {
                string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + pictures.FrontImage.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create ) ) {
                    pictures.FrontImage.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }

        [Authorize]
        public IActionResult Edit(int? id) {
            if (id == null || id == 0) {
                return NotFound();
            }
            Pictures? pictureFromDb = _db.Pictures.Find(id);
            //WebUser? webUserFromDb1 = _db.WebUsers.FirstOrDefault(u=>u.Id==id);
            //WebUser? webUserFromDb2 = _db.WebUsers.Where(u=>u.Id == id).FirstOrDefault();
            if(pictureFromDb == null) {
                return NotFound();
            }
            return View(pictureFromDb);
        }
        [Authorize]
        [HttpPost]
        public IActionResult Edit(Pictures obj) {
            if (ModelState.IsValid) {
                _db.Pictures.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        [Authorize]
        public IActionResult Delete(int? id) {
            if (id == null || id == 0) {
                return NotFound();
            }
            Pictures? pictureFromDb = _db.Pictures.Find(id);
            if(pictureFromDb == null) {
                return NotFound();
            }
            return View(pictureFromDb );
        }
        [Authorize]
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id) {
            Pictures obj = _db.Pictures.Find(id);
            if(obj == null) {
                return NotFound();
            }
            _db.Pictures.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Account
        public IActionResult SignUserUp() {
            return View();
        }

        [HttpPost]
        public IActionResult SignUserUp(SignUpViewModel obj) {
            if( ModelState.IsValid ) {
                UserAccount account = new UserAccount();
                account.UserName = obj.UserName;
                account.Password = obj.Password;

                try {
                    _db.UserAccounts.Add(account); 
                    _db.SaveChanges();

                    ModelState.Clear();
                    ViewBag.Message = $"{account.UserName} registered. Please login";
                }
                catch (DbUpdateException e ) {
                    ModelState.AddModelError("", "Please enter unique Username or Password");
                    return View(obj);
                }
                return View();
            }
            return View(obj);
        }

        public IActionResult LogUserIn() {
            return View();
        }

        [HttpPost]
        public IActionResult LogUserIn(LoginViewModel obj) {
            if( ModelState.IsValid ) {
                var user = _db.UserAccounts.Where(o =>  o.UserName == obj.UserName && o.Password == obj.Password).FirstOrDefault();
                if( user != null ) {
                    // Succes so have a cookie
                    var claims = new List<Claim> {
                        new Claim(ClaimTypes.Name, user.UserName),
                        new Claim(ClaimTypes.Role, "User")
                    };
                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
                    return RedirectToAction("SecurePage");
                }
                else {
                    ModelState.AddModelError("", "Username or Password is not correct");
                }
            }
            return View(obj);
        }

        [Authorize]
        public IActionResult Index() {
            ViewBag.Name = HttpContext.User.Identity.Name;
            List<Pictures> objPicturesList = _db.Pictures.ToList();
            return View(objPicturesList);
        }

        [Authorize]
        public IActionResult ListUsers() {
            List<Pictures> objPicturesList = _db.Pictures.ToList();
            ViewBag.Pictures = objPicturesList;
            List<UserAccount> objUserAccountsList = _db.UserAccounts.ToList();
            return View(objUserAccountsList);
        }

        public IActionResult LogOut() {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("LogUserIn");
        }

        [Authorize]
        public IActionResult SecurePage() {
            ViewBag.Name = HttpContext.User.Identity.Name;
            return View();
        }

        /*
        public IActionResult Users() {
            List<UserLogin> objUserLoginList = _db.UserLogin.ToList();
            return View(objUserLoginList);
        }
        
        public IActionResult SignUp() {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(UserLogin obj) {
            if( ModelState.IsValid ) {
                _db.UserLogin.Add(obj); 
                _db.SaveChanges(); 
                return RedirectToAction("Index");
            }
            return View();
        }

        int currentUserLoggedIn;
        bool isLoggedIn;
        List<string> pictures = new List<string>();

        public IActionResult LogIn() {
            return View();
        }

        public IActionResult LogIn(UserLogin obj) {
            if( ModelState.IsValid ) {
                currentUserLoggedIn = obj.Id;
                isLoggedIn = true;
                pictures.Clear();
                List<WebUser> objWebUserList = _db.WebUsers.ToList();
                for(int i = 0; i < objWebUserList.Count; i++ ) {
                    if(currentUserLoggedIn == objWebUserList.ElementAt(i).Id) {
                        pictures.Add(objWebUserList.ElementAt(i).ImageUrl);
                    }
                }
                return RedirectToAction("Index");
            }
            return View();
        }*/

    }
}
