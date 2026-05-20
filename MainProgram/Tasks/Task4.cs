using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Net.Http.Json;
using System.Net;

namespace MainProgram.Tasks;

class Task4
{
    public static async Task Run()
    {
        using var client = new HttpClient();

        string adress = InputHelpers.StringInput("\nEnter adress (example: https://httpbin.org/get): ");

        var getResponse = await client.GetAsync(adress);

        Console.WriteLine($"Status: {(int)getResponse.StatusCode} {getResponse.StatusCode}");
        Console.WriteLine();

        foreach (var header in getResponse.Headers)
        {
            Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
        }
        Console.WriteLine();

        string getBody = await getResponse.Content.ReadAsStringAsync();
        Console.WriteLine(getBody);
    }
}