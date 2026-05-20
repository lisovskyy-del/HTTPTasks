using System;
using System.Collections.Generic;
using System.Text;

namespace MainProgram.Tasks;

class Task5
{
    public static async Task Run()
    {
        using var client = new HttpClient();

        string adress = InputHelpers.StringInput("\nEnter adress (example: https://httpbin.org/post): ");

        var payload = new { name = "Student", course = "Networking" };
        var json = System.Text.Json.JsonSerializer.Serialize(payload);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var postResponse = await client.PostAsync(adress, content);

        Console.WriteLine($"Status: {(int)postResponse.StatusCode} {postResponse.StatusCode}");
        Console.WriteLine();

        foreach (var header in postResponse.Headers)
        {
            Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
        }
        Console.WriteLine();

        string postBody = await postResponse.Content.ReadAsStringAsync();
        Console.WriteLine(postBody);
    }
}