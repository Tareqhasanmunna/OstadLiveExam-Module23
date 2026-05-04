//PART 2 — Orders

 //(A) Customer Order List

 ///File: 'OrdersController.cs'

[Authorize(Roles = "Customer")] // TODO: Customer only

public async Task<IActionResult> MyOrders()

{

    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var orders = await orderService.GetOrdersByUserIdAsync(userId); // TODO

    return View(orders);

}

------------------------------------------------------------------------------------------------------------

 //(B) Order Details (Security check)

[Authorize]

public async Task<IActionResult> Details(int id)

{

    var order = await _orderService.GetByIdAsync(id);

    if (order == null)

        return NotFound();

    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    // TODO: Restrict customers to their own orders

    if (User.IsInRole("Customer") && order.UserId != userId)

    {

        return Forbid(); // TODO (forbidden)

    }

    return View(order);

}

------------------------------------------------------------------------------------------------------------

 //(C) Mark as Delivered (Admin/SuperAdmin only)

[HttpPost]

[Authorize(Roles = "Admin,SuperAdmin")] // TODO: Admin + SuperAdmin

public async Task<IActionResult> MarkDelivered(int id)

{

    var order = await _orderService.GetByIdAsync(id);

    if (order == null)

        return NotFound();

    // TODO: update status

    order.Status = "Delivered";

    await orderService.UpdateAsync(order); // TODO

    TempData["Success"] = "Order marked as delivered";

    return RedirectToAction("Details", new { id });

}