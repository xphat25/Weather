using System;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks; // <-- BẮT BUỘC

namespace WeatherServer
{
    class Program
    {
        static string API_KEY = "455765fd2d9b475e77d4fd72d1307526";

        static void Main()
        {
            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();

            Console.WriteLine("[SERVER] Listening on port 5000...");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("[SERVER] Client connected");

                Thread t = new Thread(() =>
                {
                    HandleClient(client).GetAwaiter().GetResult();
                });
                t.Start();
            }
        }

        static async Task HandleClient(TcpClient client)
        {
            using NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[4096];

            try
            {
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string city = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Console.WriteLine("[SERVER] City request: " + city);

                string json = await GetWeatherFromAPI(city);

                byte[] response = Encoding.UTF8.GetBytes(json);
                stream.Write(response, 0, response.Length);

                Console.WriteLine("[SERVER] Data sent");
            }
            catch (Exception ex)
            {
                Console.WriteLine("[SERVER ERROR] " + ex.Message);
            }
            finally
            {
                client.Close();
            }
        }

        static async Task<string> GetWeatherFromAPI(string city)
        {
            using HttpClient http = new HttpClient();

            string url =
                $"https://api.openweathermap.org/data/2.5/weather" +
                $"?q={city}&appid={API_KEY}&units=metric";

            string response = await http.GetStringAsync(url);

            using JsonDocument doc = JsonDocument.Parse(response);
            JsonElement root = doc.RootElement;

            var result = new
            {
                city = root.GetProperty("name").GetString(),
                temp = root.GetProperty("main").GetProperty("temp").GetDouble(),
                feels_like = root.GetProperty("main").GetProperty("feels_like").GetDouble(),
                humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
                pressure = root.GetProperty("main").GetProperty("pressure").GetInt32(),
                description = root.GetProperty("weather")[0].GetProperty("description").GetString(),
                wind = root.GetProperty("wind").GetProperty("speed").GetDouble()
            };

            return JsonSerializer.Serialize(result);
        }
    }
}
