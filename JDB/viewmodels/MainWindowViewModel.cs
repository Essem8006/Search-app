using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using ReactiveUI;
using JDB.models;
using JDB.services;

namespace JDB.viewmodels
{
    public class MainWindowViewModel : ReactiveObject
    {
        public ObservableCollection<Joke> Jokes { get; } = new();
        public string Greeting => "Search for jokes...";

        private Joke? _selectedJoke;
        public Joke? SelectedJoke
        {
            get => _selectedJoke;
            set => this.RaiseAndSetIfChanged(ref _selectedJoke, value);
        }

        private string? _SearchText;
        public string? SearchText
        {
            get => _SearchText;
            set => this.RaiseAndSetIfChanged(ref _SearchText, value);
        }

        public MainWindowViewModel()
        {
            this.WhenAnyValue(x => x.SearchText)
                .Throttle(TimeSpan.FromMilliseconds(300))
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(_ => LoadAllJokes());
            LoadAllJokes();
        }

        private async void LoadAllJokes()
        {
            var allJokes = await JokeDatabase.GetAllJokesAsync();
            var filteredJokes = allJokes;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var searchWords = SearchText
                    .Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(word => word.ToLowerInvariant())
                    .ToList();
                filteredJokes = allJokes
                    .Select(joke =>
                    {
                        var jokeText = joke.Title?.ToLowerInvariant() ?? "";
                        var matchCount = searchWords.Count(word => jokeText.Contains(word));
                        return new { Joke = joke, MatchCount = matchCount };
                    })
                    .Where(x => x.MatchCount > 0)
                    .OrderByDescending(x => x.MatchCount)
                    .Select(x => x.Joke)
                    .ToList();
            }

            Jokes.Clear();
            foreach (var joke in filteredJokes)
            {
                Jokes.Add(joke);
            }
        }
    }
}
