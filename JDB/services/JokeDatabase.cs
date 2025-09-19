using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using JDB.models;

namespace JDB.services
{
    public static class JokeDatabase
    {
        private static readonly string JokeFilePath = Path.Combine(AppContext.BaseDirectory, "data", "Jokes.json");

        public static async Task<List<Joke>> GetAllJokesAsync()
        {
            if (!File.Exists(JokeFilePath))
                return new List<Joke>();

            var json = await File.ReadAllTextAsync(JokeFilePath);
            var jokes = JsonSerializer.Deserialize<List<Joke>>(json);
            return jokes ?? new List<Joke>();
        }
    }
}
