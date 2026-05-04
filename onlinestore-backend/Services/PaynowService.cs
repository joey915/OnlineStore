using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineStoreAPI.Services
{
    public class PaynowService
    {
        private readonly HttpClient _client;

        public PaynowService(HttpClient client)
        {
            _client = client;
        }

        public async Task<string> CreatePayment(string reference, decimal amount)
        {
            var values = new Dictionary<string, string>
            {
                { "id", "YOUR_INTEGRATION_ID" },
                { "reference", reference },
                { "amount", amount.ToString() },
                { "returnurl", "https://localhost:3000/success" },
                { "resulturl", "https://localhost:7000/api/paynow/result" }
            };

            var content = new FormUrlEncodedContent(values);

            var response = await _client.PostAsync(
                "https://www.paynow.co.zw/interface/initiatetransaction",
                content
            );

            return await response.Content.ReadAsStringAsync();
        }
    }
}