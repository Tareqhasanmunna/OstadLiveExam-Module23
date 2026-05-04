//PART 1 — Create Admin (SuperAdmin only)

//File:

//'ECommerceApp/Areas/Admin/Controllers/UsersController.cs'

[Area("Admin")]

[Authorize(Roles = "SuperAdmin")] // TODO: Restrict to SuperAdmin only

public class UsersController : Controller

{

    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)

    {

        _userManager = userManager;

    }

    [HttpGet]

    public IActionResult CreateAdmin()

    {

        return View();

    }

    [HttpPost]

    public async Task<IActionResult> CreateAdmin(CreateAdminViewModel model)

    {

        if (!ModelState.IsValid)

            return View(model);

        var user = new ApplicationUser

        {

            UserName = model.Email,

            Email = model.Email

        };

        var result = await userManager.CreateAsync(user, model.Password); // TODO

        if (result.Succeeded)

        {

            // Assign Admin role

            await userManager.AddToRoleAsync(user, "Admin"); // TODO

            // Add FullName claim

            await userManager.AddClaimAsync(user,

                new Claim("FullName", model.FullName)); // TODO

            TempData["Success"] = "Admin created successfully";

            return RedirectToAction("CreateAdmin");

        }

        foreach (var error in result.Errors)

            ModelState.AddModelError("", error.Description);

        return View(model);

    }

}