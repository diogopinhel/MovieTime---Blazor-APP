using Microsoft.JSInterop;
using MovieTime.Models;
using System.Text.Json;

namespace MovieTime.Services
{
    public class FavoritesService(IJSRuntime jsRuntime)
    {
        private readonly string _localStorageKey = "favorites";

        public event Action<Movie, bool>? FavoriteChanged;

        public async Task<List<Movie>> GetFavorites()
        {
            var json = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", _localStorageKey);
            return string.IsNullOrWhiteSpace(json)
                ? []
                : JsonSerializer.Deserialize<List<Movie>>(json) ?? [];
        }

        public async Task SaveFavorites(List<Movie> movies)
        {
            var json = JsonSerializer.Serialize(movies);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", _localStorageKey, json);
        }

        public async Task<bool> ToggleFavorite(Movie movie)
        {
            var currentMovies = await GetFavorites();
            var existingMovie = currentMovies.FirstOrDefault(favorite => favorite.Id == movie.Id);
            var isFavorite = existingMovie is null;

            if (isFavorite)
            {
                currentMovies.Add(movie);
            }
            else
            {
                currentMovies.Remove(existingMovie!);
            }

            await SaveFavorites(currentMovies);
            FavoriteChanged?.Invoke(movie, isFavorite);
            return isFavorite;
        }

        public async Task<bool> IsFavorite(int id)
        {
            var currentMovies = await GetFavorites();
            return currentMovies.Any(favorite => favorite.Id == id);
        }
    }
}
