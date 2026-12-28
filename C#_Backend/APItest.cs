//Test the API
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.VisualBasic;

class Program {
    //Create the API Client
    private static HttpClient APIClient = new();

    static async Task getBearerToken()
    {
        string clientID = Environment.GetEnvironmentVariable("CLIENT_ID");
        string clientSecret = Environment.GetEnvironmentVariable("CLIENT_SECRET");
        string url=$"https://id.twitch.tv/oauth2/token?client_id={clientID}&client_secret={clientSecret}&grant_type=client_credentials";

        //Make a post request to the URL
        using HttpRequestMessage request = new(HttpMethod.Post, url);

        //Get the response from the request
        using HttpResponseMessage response = await APIClient.SendAsync(request);

        //Ensure that the response was successful and print
        if (response is { StatusCode: HttpStatusCode.OK })
        {
            Console.WriteLine("Response successful!");
            Console.WriteLine(response);
        }
        else
        {
            Console.WriteLine("Failure.");
        }
    }

    static async Task testAPI()
    {
        string baseURL="https://api.igdb.com/v4/games";
        string clientID = Environment.GetEnvironmentVariable("CLIENT_ID");
        string bearerToken = Environment.GetEnvironmentVariable("BEARER_ACCESS_TOKEN");

        Console.WriteLine(clientID);
        Console.WriteLine(bearerToken);

        //Set up a POST request to the base API address
        using HttpRequestMessage request = new(HttpMethod.Post, baseURL);

        //Prepare the headers

        //DefaultRequestHeaders are active for everything that goes through the HttpClient (Authorization Tokens)
        APIClient.DefaultRequestHeaders.Add("Client-ID", clientID);
        APIClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {bearerToken}");

        Console.WriteLine(APIClient.DefaultRequestHeaders);

        //Request Headers are on a per-request basis (Only accept JSON as a response)
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //Create the body of the request
        string body = "fields name, cover.image_id; limit 10;";

        //Prepare the body for the request
        using StringContent requestBody = new(
            body,
            Encoding.UTF8,
            "text/plain" //Goes in plaintext, not JSON
        );

        //Set the body of the request
        request.Content = requestBody;

        //Send the request to get the response
        using HttpResponseMessage response = await APIClient.SendAsync(request);
        
        //Ensure that the response was successful and print
        if (response is { StatusCode: HttpStatusCode.OK })
        {
            Console.WriteLine("Response successful!");
            string jsonResult = await response.Content.ReadAsStringAsync(); //Convert response to readable JSON
            Console.WriteLine(jsonResult);
        }
        else
        {
            Console.WriteLine("Failure.");
        }

        
    }

    static async Task Main()
    {
        await testAPI();
    }
}