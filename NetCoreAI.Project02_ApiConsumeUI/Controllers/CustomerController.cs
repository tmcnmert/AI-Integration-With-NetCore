using Microsoft.AspNetCore.Mvc;
using NetCoreAI.Project02_ApiConsumeUI.Dtos;
using Newtonsoft.Json;
using System.Text;

namespace NetCoreAI.Project02_ApiConsumeUI.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CustomerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> CustomerList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7092/api/Customers");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();//json verisini okuyoruz
                var values = JsonConvert.DeserializeObject<List<ResultCustomerDto>>(jsonData);//okuduğumuz json verisini de-serialize ediyoruz  de-serialize--->gelen metini tekrar objecte çevirme işlemi
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateCustomer()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createCustomerDto);//gönderilecek olan veriyi json formatına çeviriyoruz
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");//oluşturduğumuz json verisini stringcontent e çeviriyoruz
            var responseMessage = await client.PostAsync("https://localhost:7092/api/Customers", stringContent);//apiye post işlemi yapıyoruz
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CustomerList");
            }
            return View();
        }

        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"https://localhost:7092/api/Customers?id={id}");

            return RedirectToAction("CustomerList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCustomer(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7092/api/Customers/GetCustomer?id=" + id);//güncellenecek olan veriyi id ye göre getiriyoruz
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();//json verisini okuyoruz
                var value = JsonConvert.DeserializeObject<GetByIdCustomerDto>(jsonData);//okuduğumuz json verisini de-serialize ediyoruz  de-serialize--->gelen metini tekrar objecte çevirme işlemi
                return View(value);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto updateCustomerDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateCustomerDto);//gönderilecek olan veriyi json formatına çeviriyoruz
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");//oluşturduğumuz json verisini stringcontent e çeviriyoruz
            var responseMessage = await client.PutAsync("https://localhost:7092/api/Customers", stringContent);//apiye put işlemi yapıyoruz
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CustomerList");
            }
            return View();
        }
    }
}
