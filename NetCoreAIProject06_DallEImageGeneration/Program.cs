using Newtonsoft.Json;

class Program
{
    public static async  Task Main(string[] args)
    {
        string apiKey = "key";
        Console.Write("Prompt: ");
        string prompt = Console.ReadLine();

        using (var client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var requestBody = new
            {
                model = "gpt-image-1",
                prompt = prompt,
                size = "1024x1024",
                quality = "low"
            };

            string jsonBody = JsonConvert.SerializeObject(requestBody);

            var content = new StringContent(
                jsonBody,
                System.Text.Encoding.UTF8,
                "application/json");

            HttpResponseMessage response =
                await client.PostAsync(
                    "https://api.openai.com/v1/images/generations",
                    content);

            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine(responseString);
                return;
            }

            dynamic result = JsonConvert.DeserializeObject(responseString);

            string base64 = result.data[0].b64_json.ToString();

            byte[] imageBytes = Convert.FromBase64String(base64);

            File.WriteAllBytes("image.png", imageBytes);

            Console.WriteLine("Resim başarıyla kaydedildi.");
            Console.WriteLine("Dosya: image.png");
        }
    }
}