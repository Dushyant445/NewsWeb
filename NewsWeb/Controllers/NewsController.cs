using NewsWeb.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace NewsWeb.Controllers
{
    
    public class NewsController : Controller
    {
        private string Search;

        public async Task<ActionResult> Index()
        {
            if (Session["Users"] == null) 
            {
                return RedirectToAction("Login", "Account");
            }
            string apiKey = "c9e1100d258b40fc888d3a72ca047e3b";
            string url = "https://newsapi.org/v2/everything?q=news";


            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
                client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);

                HttpResponseMessage response = await client.GetAsync(url);
                string jsonData = await response.Content.ReadAsStringAsync();

                NewsRes newsData = JsonConvert.DeserializeObject<NewsRes>(jsonData);

                return View(newsData.Articles); 
            }
        }
    }
}