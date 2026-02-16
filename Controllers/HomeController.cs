using AgricultureFarmer.Models;
using FarmerAgriculture.Controllers;
using FarmerAgriculture.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace AgricultureFarmer.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private string url = "https://localhost:64432/api/Farmer/";
        HttpClient client = new HttpClient();



        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult FarmerData()
        {
            List<Farmers> Farmers = new List<Farmers>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if(response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                var std = JsonConvert.DeserializeObject<List<Farmers>>(data);
                if(std!=null)
                {
                    Farmers = std;
                }
                

            }
            return View(Farmers);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult create(Farmers Farmers)
        {
            string data = JsonConvert.SerializeObject(Farmers);
            StringContent Content = new StringContent(data, Encoding.UTF8, "application/Json");
            HttpResponseMessage response = client.PostAsync(url, Content).Result;
            {
                TempData["insert_massge"] = "insert data successfully";
                return RedirectToAction("index");
            }

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {

            Farmers farmer = new Farmers();
            HttpResponseMessage response = client.GetAsync(url+ id).Result;
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                var std = JsonConvert.DeserializeObject<Farmers>(data);
                if (std != null)
                {
                    farmer = std;
                }


            }
            return View(farmer);

        }
        [HttpPost]
        public IActionResult Edit(Farmers std)
        {
            string data = JsonConvert.SerializeObject(std);
            StringContent Content = new StringContent(data, Encoding.UTF8, "application/Json");
            HttpResponseMessage response = client.PutAsync(url + std.Id, Content).Result;
            {
                TempData["Update_massge"] = "update data successfully";
                return RedirectToAction("index");
            }

        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            Farmers farmer = new Farmers();
            HttpResponseMessage response = client.GetAsync(url + id).Result;
            if (response.IsSuccessStatusCode)
            {

                string data = response.Content.ReadAsStringAsync().Result;
                var std = JsonConvert.DeserializeObject<Farmers>(data);
                if (std != null)
                {
                    farmer = std;

                }

            }
            return View(farmer);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Farmers farmer = new Farmers();
            HttpResponseMessage response = client.GetAsync(url + id).Result;
            if (response.IsSuccessStatusCode)
            {

                string data = response.Content.ReadAsStringAsync().Result;
                var std = JsonConvert.DeserializeObject<Farmers>(data);
                if (std != null)
                {
                    farmer = std;

                }

            }
            return View(farmer);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirm(int id)
        {

            HttpResponseMessage response = client.DeleteAsync(url + id).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["Delete_mesesege"] = "Delete Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Farmer(int id)
        {
            Farmers farmer = new Farmers();

            HttpResponseMessage response = await client.GetAsync(url + id);  // e.g., "https://api.example.com/farmers/"
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                farmer = JsonConvert.DeserializeObject<Farmers>(data);
                return View("Farmer", farmer);
            }

            ModelState.AddModelError(string.Empty, "Farmer not found.");
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
