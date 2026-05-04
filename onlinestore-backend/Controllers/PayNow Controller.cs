using Microsoft.AspNetCore.Mvc;
using OnlineStoreAPI.Models;
using System.Security.Cryptography;
using System.Text;

[Route("api/paynow")]
[ApiController]
public class PayNowController : ControllerBase
{
    private readonly AppDbContext _context;

    public PayNowController(AppDbContext context)
    {
        _context = context;
    }

    // =========================
    // CREATE PAYMENT
    // =========================
    [HttpPost("create")]
    public IActionResult CreatePayment([FromBody] PayNowRequest request)
    {
        string integrationId = "YOUR_INTEGRATION_ID";
        string merchantId = "YOUR_MERCHANT_ID";
        string integrationKey = "YOUR_INTEGRATION_KEY";

        var order = _context.Orders.Find(request.OrderId);

        if (order == null)
            return BadRequest("Order not found");

        string reference = Guid.NewGuid().ToString();

        order.PayNowReference = reference;
        _context.SaveChanges();

        var data = new Dictionary<string, string>
        {
            { "id", integrationId },
            { "reference", reference },
            { "amount", request.Amount.ToString("0.00") },
            { "merchant", merchantId }
        };

        string hash = GenerateHash(data, integrationKey);

        string redirectUrl =
            $"https://www.paynow.co.zw/Payment/Link?reference={reference}&amount={request.Amount}&id={integrationId}&hash={hash}";

        return Ok(new
        {
            redirectUrl
        });
    }

    // =========================
    // CALLBACK (PAYMENT STATUS)
    // =========================
    [HttpPost("callback")]
    public IActionResult Callback([FromBody] PayNowCallback callback)
    {
        var order = _context.Orders
            .FirstOrDefault(o => o.PayNowReference == callback.Reference);

        if (order == null)
            return NotFound();

        if (callback.Status == "Paid")
        {
            order.Status = "Paid";
        }
        else
        {
            order.Status = "Failed";
        }

        _context.SaveChanges();

        return Ok();
    }

    // =========================
    // HASH GENERATION
    // =========================
    private string GenerateHash(Dictionary<string, string> data, string key)
    {
        var sorted = data.OrderBy(x => x.Key);
        var builder = new StringBuilder();

        foreach (var item in sorted)
        {
            builder.Append(item.Value);
        }

        builder.Append(key);

        using (var sha = SHA256.Create())
        {
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(builder.ToString()));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}