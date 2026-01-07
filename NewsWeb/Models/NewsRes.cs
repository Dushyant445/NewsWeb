using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewsWeb.Models
{
    public class NewsRes
    {
        [JsonProperty("articles")]
        public List<Article> Articles { get; set; }
    }
}