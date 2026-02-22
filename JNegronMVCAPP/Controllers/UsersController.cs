using Microsoft.AspNetCore.Mvc;
using JNegronMVCAPP.Models;

namespace JNegronMVCAPP.Controllers
{
    public class UsersController : Controller
    {
        UsersContext uc = new();
        public IActionResult JNView()
        {
            return View(uc.JnegronTables.ToList());
        }
    }
}
