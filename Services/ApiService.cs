using NewsApplication.Models;
using Newtonsoft.Json;

namespace NewsApplication.Services;

public class ApiService
{
	public async Task<Root> GetNews(string categoryName)
	{
		var httpClient = new HttpClient();
		var response = await httpClient.GetStringAsync($"https://gnews.io/api/v4/top-headlines?category={categoryName.ToLower()}&apikey=2acd9dfe92fafd6a8e7898191e515589&lang=en");
		return JsonConvert.DeserializeObject<Root>(response);
    }
}