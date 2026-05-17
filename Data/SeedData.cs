using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.Oop.FinalProject.Data.Entities;

namespace Tyuiu.Hits.Oop.FinalProject.Data
{
    public static class SeedData
    {
        public const string AdminEmail = "oleg@music.local";
        public const string AdminPassword = "Oleg123!";

        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var context = provider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

            await CreateRoleAsync(roleManager, "Admin");
            await CreateRoleAsync(roleManager, "User");

            var admin = await userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, AdminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
            else if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            await EnsureUsersHaveUserRoleAsync(userManager);

            if (!await context.Artists.AnyAsync())
            {
                await AddMusicDataAsync(context, admin.Id);
            }

            await UpdateAlbumCoversAsync(context);
        }

        private static async Task CreateRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private static async Task EnsureUsersHaveUserRoleAsync(UserManager<ApplicationUser> userManager)
        {
            var users = await userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                if (await userManager.IsInRoleAsync(user, "Admin"))
                {
                    continue;
                }

                if (!await userManager.IsInRoleAsync(user, "User"))
                {
                    await userManager.AddToRoleAsync(user, "User");
                }
            }
        }

        private static async Task AddMusicDataAsync(ApplicationDbContext context, string adminId)
        {
            var kino = new Artist { Name = "Кино", Country = "Россия", Description = "Рок-группа Виктора Цоя." };
            var queen = new Artist { Name = "Queen", Country = "Великобритания", Description = "Классическая рок-группа с сильными вокальными партиями." };
            var daftPunk = new Artist { Name = "Daft Punk", Country = "Франция", Description = "Электронный дуэт с узнаваемым звучанием." };
            var zemfira = new Artist { Name = "Земфира", Country = "Россия", Description = "Исполнительница русского рока." };

            context.Artists.AddRange(kino, queen, daftPunk, zemfira);
            await context.SaveChangesAsync();

            var bloodType = new Album
            {
                Title = "Группа крови",
                ArtistId = kino.Id,
                ReleaseYear = 1988,
                Genre = "Рок",
                CoverUrl = "/covers/kino-blood-type.svg",
                Description = "Один из самых известных альбомов группы."
            };

            var nightAtOpera = new Album
            {
                Title = "A Night at the Opera",
                ArtistId = queen.Id,
                ReleaseYear = 1975,
                Genre = "Рок",
                CoverUrl = "/covers/queen-opera.svg",
                Description = "Альбом Queen с одной из самых известных композиций группы."
            };

            var discovery = new Album
            {
                Title = "Discovery",
                ArtistId = daftPunk.Id,
                ReleaseYear = 2001,
                Genre = "Электроника",
                CoverUrl = "/covers/daft-punk-discovery.svg",
                Description = "Электронный альбом с танцевальным звучанием."
            };

            var forgiveMe = new Album
            {
                Title = "Прости меня моя любовь",
                ArtistId = zemfira.Id,
                ReleaseYear = 2000,
                Genre = "Рок",
                CoverUrl = "/covers/zemfira-love.svg",
                Description = "Один из популярных альбомов исполнительницы."
            };

            context.Albums.AddRange(bloodType, nightAtOpera, discovery, forgiveMe);
            await context.SaveChangesAsync();

            var tracks = new List<Composition>
            {
                new Composition { Title = "Группа крови", ArtistId = kino.Id, AlbumId = bloodType.Id, Genre = "Рок", DurationSeconds = 285, ReleaseYear = 1988, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-1.mp3" },
                new Composition { Title = "Закрой за мной дверь", ArtistId = kino.Id, AlbumId = bloodType.Id, Genre = "Рок", DurationSeconds = 259, ReleaseYear = 1988, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-2.mp3" },
                new Composition { Title = "Спокойная ночь", ArtistId = kino.Id, AlbumId = bloodType.Id, Genre = "Рок", DurationSeconds = 366, ReleaseYear = 1988, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-3.mp3" },
                new Composition { Title = "Bohemian Rhapsody", ArtistId = queen.Id, AlbumId = nightAtOpera.Id, Genre = "Рок", DurationSeconds = 354, ReleaseYear = 1975, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-4.mp3" },
                new Composition { Title = "Love of My Life", ArtistId = queen.Id, AlbumId = nightAtOpera.Id, Genre = "Рок", DurationSeconds = 217, ReleaseYear = 1975, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-5.mp3" },
                new Composition { Title = "One More Time", ArtistId = daftPunk.Id, AlbumId = discovery.Id, Genre = "Электроника", DurationSeconds = 320, ReleaseYear = 2001, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-6.mp3" },
                new Composition { Title = "Digital Love", ArtistId = daftPunk.Id, AlbumId = discovery.Id, Genre = "Электроника", DurationSeconds = 301, ReleaseYear = 2001, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-7.mp3" },
                new Composition { Title = "Искала", ArtistId = zemfira.Id, AlbumId = forgiveMe.Id, Genre = "Рок", DurationSeconds = 221, ReleaseYear = 2000, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-8.mp3" },
                new Composition { Title = "Хочешь?", ArtistId = zemfira.Id, AlbumId = forgiveMe.Id, Genre = "Рок", DurationSeconds = 197, ReleaseYear = 2000, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-9.mp3" },
                new Composition { Title = "Звезда по имени Солнце", ArtistId = kino.Id, AlbumId = null, Genre = "Рок", DurationSeconds = 225, ReleaseYear = 1989, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-10.mp3" },
                new Composition { Title = "We Will Rock You", ArtistId = queen.Id, AlbumId = null, Genre = "Рок", DurationSeconds = 122, ReleaseYear = 1977, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-11.mp3" },
                new Composition { Title = "Get Lucky", ArtistId = daftPunk.Id, AlbumId = null, Genre = "Фанк", DurationSeconds = 248, ReleaseYear = 2013, AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-12.mp3" }
            };

            context.Compositions.AddRange(tracks);
            await context.SaveChangesAsync();

            var playlist = new Playlist
            {
                Name = "Избранное",
                Description = "Первый плейлист для проверки работы приложения.",
                OwnerUserId = adminId
            };

            context.Playlists.Add(playlist);
            await context.SaveChangesAsync();

            context.PlaylistCompositions.AddRange(
                new PlaylistComposition { PlaylistId = playlist.Id, CompositionId = tracks[0].Id, Position = 1 },
                new PlaylistComposition { PlaylistId = playlist.Id, CompositionId = tracks[3].Id, Position = 2 },
                new PlaylistComposition { PlaylistId = playlist.Id, CompositionId = tracks[11].Id, Position = 3 });

            await context.SaveChangesAsync();
        }

        private static async Task UpdateAlbumCoversAsync(ApplicationDbContext context)
        {
            var albums = await context.Albums.ToListAsync();

            foreach (var album in albums)
            {
                if (string.IsNullOrWhiteSpace(album.CoverUrl))
                {
                    continue;
                }

                if (album.CoverUrl.Contains("Kino_Gruppa_krovi"))
                {
                    album.CoverUrl = "/covers/kino-blood-type.svg";
                }
                else if (album.CoverUrl.Contains("Queen_A_Night_At_The_Opera"))
                {
                    album.CoverUrl = "/covers/queen-opera.svg";
                }
                else if (album.CoverUrl.Contains("Daft_Punk_Discovery"))
                {
                    album.CoverUrl = "/covers/daft-punk-discovery.svg";
                }
                else if (album.CoverUrl.Contains("Zemfira_PMML"))
                {
                    album.CoverUrl = "/covers/zemfira-love.svg";
                }
                else if (album.CoverUrl.Contains("brest-railib.by"))
                {
                    album.CoverUrl = "/covers/default-album.svg";
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
