using WtLab6Music.MinimalApi.Models;

namespace WtLab6Music.MinimalApi.Data;

// Единая временная коллекция для всех endpoints.
// Данные хранятся в памяти и сбрасываются после перезапуска процесса.
public static class TrackStore
{
    private static readonly object Sync = new();

    private static readonly List<Track> Tracks = new()
    {
        new Track { Id = 1, Title = "City Lights", ArtistName = "Neon Horizon", AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 214, IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2024, CoverImage = "/images/covers/city-lights.svg" },
        new Track { Id = 2, Title = "Blue Waves", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 203, IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2023, CoverImage = "/images/covers/blue-waves.svg" },
        new Track { Id = 3, Title = "Night Drive Live", ArtistName = "Neon Horizon", AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 312, IsAvailable = true, TrackType = "Концертная запись", ReleaseYear = 2025, CoverImage = "/images/covers/night-drive.svg" },
        new Track { Id = 4, Title = "Blue Waves Remix", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 226, IsAvailable = true, TrackType = "Ремикс", ReleaseYear = 2025, CoverImage = "/images/covers/blue-waves-remix.svg" },
        new Track { Id = 5, Title = "First Light", ArtistName = "The Echoes", AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 185, IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2022, CoverImage = "/images/covers/first-light.svg" },
        new Track { Id = 6, Title = "Golden Hour", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 198, IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2024, CoverImage = "/images/covers/golden-hour.svg" },
        new Track { Id = 7, Title = "Northern Sky", ArtistName = "The Echoes", AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 275, IsAvailable = false, TrackType = "Концертная запись", ReleaseYear = 2021, CoverImage = "/images/covers/northern-sky.svg" }
    };

    public static List<Track> GetAll(string? search = null)
    {
        lock (Sync)
        {
            IEnumerable<Track> query = Tracks;
            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();
                query = query.Where(track =>
                    track.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    track.ArtistName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    track.AlbumTitle.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    track.Genre.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    track.TrackType.Contains(term, StringComparison.OrdinalIgnoreCase));
            }
            return query.OrderBy(track => track.Id).Select(Clone).ToList();
        }
    }

    public static Track? GetById(int id)
    {
        lock (Sync)
        {
            Track? track = Tracks.FirstOrDefault(item => item.Id == id);
            return track is null ? null : Clone(track);
        }
    }

    public static Track Add(TrackInputModel input)
    {
        lock (Sync)
        {
            int newId = Tracks.Count == 0 ? 1 : Tracks.Max(track => track.Id) + 1;
            Track track = Map(input, newId);
            Tracks.Add(track);
            return Clone(track);
        }
    }

    public static Track? Update(int id, TrackInputModel input)
    {
        lock (Sync)
        {
            Track? existing = Tracks.FirstOrDefault(item => item.Id == id);
            if (existing is null) return null;

            Track updated = Map(input, id);
            existing.Title = updated.Title;
            existing.ArtistName = updated.ArtistName;
            existing.AlbumTitle = updated.AlbumTitle;
            existing.Genre = updated.Genre;
            existing.DurationSeconds = updated.DurationSeconds;
            existing.IsAvailable = updated.IsAvailable;
            existing.TrackType = updated.TrackType;
            existing.ReleaseYear = updated.ReleaseYear;
            existing.CoverImage = updated.CoverImage;
            return Clone(existing);
        }
    }

    public static bool Delete(int id)
    {
        lock (Sync)
        {
            Track? track = Tracks.FirstOrDefault(item => item.Id == id);
            return track is not null && Tracks.Remove(track);
        }
    }

    private static Track Map(TrackInputModel input, int id) => new()
    {
        Id = id,
        Title = input.Title.Trim(),
        ArtistName = input.ArtistName.Trim(),
        AlbumTitle = input.AlbumTitle.Trim(),
        Genre = input.Genre.Trim(),
        DurationSeconds = input.DurationSeconds,
        IsAvailable = input.IsAvailable,
        TrackType = input.TrackType.Trim(),
        ReleaseYear = input.ReleaseYear,
        CoverImage = input.CoverImage.Trim()
    };

    private static Track Clone(Track track) => new()
    {
        Id = track.Id,
        Title = track.Title,
        ArtistName = track.ArtistName,
        AlbumTitle = track.AlbumTitle,
        Genre = track.Genre,
        DurationSeconds = track.DurationSeconds,
        IsAvailable = track.IsAvailable,
        TrackType = track.TrackType,
        ReleaseYear = track.ReleaseYear,
        CoverImage = track.CoverImage
    };
}
