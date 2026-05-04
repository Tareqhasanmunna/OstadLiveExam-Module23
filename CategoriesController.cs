//PART 3 — Categories API

 //File:

//'ECommerce.API/Controllers/CategoriesController.cs'

[ApiController]

[Route("api/[controller]")]

public class CategoriesController : ControllerBase

{

    private readonly ICategoryViewModelProvider _provider;

    public CategoriesController(ICategoryViewModelProvider provider)

    {

        _provider = provider;

    }

    [HttpGet]

    public async Task<IActionResult> GetAll()

    {

        var categories = await provider.GetAllAsync(); // TODO

        return Ok(categories);

    }

    [HttpGet("{id}")]

    public async Task<IActionResult> Get(int id)

    {

        var category = await provider.GetByIdAsync(id); // TODO

        if (category == null)

            return NotFound(); // TODO

        return Ok(category);

    }

    [HttpPost]

    public async Task<IActionResult> Create(CategoryCreateViewModel model)

    {

        if (!ModelState.IsValid)

            return BadRequest(ModelState); // TODO

        var id = await provider.CreateAsync(model); // TODO

        return CreatedAtAction(nameof(Get), new { id }, model); // TODO

    }

    [HttpDelete("{id}")]

    public async Task<IActionResult> Delete(int id)

    {

        var success = await provider.DeleteAsync(id); // TODO

        if (!success)

            return NotFound();

        return NoContent();

    }

}