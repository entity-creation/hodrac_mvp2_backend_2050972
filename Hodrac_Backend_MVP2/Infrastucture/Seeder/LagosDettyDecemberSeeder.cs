using System.Text.Encodings.Web;
using System.Text.Json;
using Hodrac_Backend_MVP2.Data;
using Hodrac_Backend_MVP2.DTOs.DescriptionDtos;
using Hodrac_Backend_MVP2.Infrastructure.Seeder; // ToTitleCase extension
using Hodrac_Backend_MVP2.Models;
using Hodrac_Backend_MVP2.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hodrac_Backend_MVP2.Infrastucture.Seeder
{
    /// <summary>
    /// Detty December in Lagos (December 2026): about 55 new Lagos places, 18 template wishlists and
    /// the confirmed December events. The data is split across three files:
    /// <list type="bullet">
    ///   <item>this file: spec records, reference rows, events and the seeding code;</item>
    ///   <item><c>LagosDettyDecemberSeeder.Destinations.cs</c>: the new places;</item>
    ///   <item><c>LagosDettyDecemberSeeder.Wishlists.cs</c>: 8 themed wishlists and 10 mixed itineraries.</item>
    /// </list>
    ///
    /// Fully idempotent: countries, cities, destinations and wishlists are looked up by natural key and
    /// created only when missing; events are looked up by slug. Existing rows are never changed, so
    /// admin edits survive re-runs.
    ///
    /// Places already on Hodrac (Piccadilly Suites Barbecue &amp; Grill, Terra Kulture, Tarkwa Bay Beach,
    /// Lekki Conservation Centre and others) are referenced by name and never recreated. When one is
    /// missing from the database (for example on a fresh local database), the itinerary item is still
    /// created without an image or link, a warning is logged, and a later run adds the link once the
    /// place exists.
    ///
    /// Reference rows (Nigeria, NGN, Africa/Lagos, English, Yoruba, the Lagos city) use exactly the
    /// same natural keys as AfricaPocSeeder and DestinationsSeeder, so existing rows are reused.
    ///
    /// Places from the founder's list that were left out after research (1 December 2026): Koko Beach
    /// Club (only a planned Hilton resort on Ilashe), Grand Hyatt Lagos (no such hotel; Hyatt Regency
    /// Lagos Ikeja has not opened), Lulu Beach Club (only an unreliable blog), Ileiyan BuPods (not
    /// found), Scape Lagos (not found), FOMO (unverifiable), Afefeyeye and Providah Fun City (no
    /// recent sign of trading). Pottery at Trib3 could not be confirmed, so the pottery date points
    /// to Ablesworth Pottery or Clay of Lagos as an unlinked item. Lagos Transport Fest (a trade
    /// conference), the QIB play (no December show) and the Cubana carnival (unconfirmed) are not used.
    ///
    /// Costs are rough USD per person at about ₦1,500 per US$. Stays are per person sharing a double.
    /// Research notes with sources for every price are summarised in the comments above each place.
    /// </summary>
    public static partial class LagosDettyDecemberSeeder
    {
        private static string BlobBase => SeedImages.BaseUrl;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            // Stored in jsonb, never rendered as raw HTML — keep accents/apostrophes readable.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // ═══════════════════════════════════════════════════════════════════════
        //  Spec records
        // ═══════════════════════════════════════════════════════════════════════

        private sealed record LanguageSpec(string Name, string Code, (string Phrase, string Local)[] Phrases);

        private sealed record CurrencySpec(string Code, string Name, string Symbol, decimal RateToUsd);

        private sealed record CountrySpec(
            string Name, string Slug, string Continent, string Flag, string Visa, string Plugs,
            string DrivingSide, decimal TaxRate, string[] LanguageNames, string CurrencyCode, string TimeZone);

        private sealed record CitySpec(string Name, string CountryName, double Lat, double Lng, string Description);

        private sealed record DestSpec(
            string Name, double Lat, double Lng, decimal AvgCost, string AccessibilityType, int Safety,
            string[] Categories, string[] Tags, string[] Alternates, string ShotContext, DescriptionJsonDto Desc);

        /// <param name="DestinationName">A new place in <see cref="Destinations"/>, or the exact name of a place already on Hodrac.</param>
        private sealed record ItemSpec(
            string Time, string Title, string Description, decimal Cost, string Badge,
            string? DestinationName = null, bool Optional = false);

        private sealed record DaySpec(int Number, string Title, ItemSpec[] Items);

        /// <param name="HeroSlug">Hero image is <c>{HeroSlug}_hero.jpg</c>.</param>
        private sealed record WishlistSpec(
            string HeroSlug, string Name, string Description, string ShortStory,
            string PeopleType, string[] Inclusions, string Keywords, string[] Vibes,
            string Accommodation, string Transit, string Activities, string Persona, DaySpec[] Days)
        {
            /// <summary>Sum of the default (non-optional) item costs, rounded up to the next US$10.</summary>
            public decimal BasePricePerPerson =>
                Math.Ceiling(Days.SelectMany(d => d.Items).Where(i => !i.Optional).Sum(i => i.Cost) / 10m) * 10m;

            /// <summary>About 20% of the base price, rounded up to the next US$5.</summary>
            public decimal Deposit => Math.Ceiling(BasePricePerPerson * 0.2m / 5m) * 5m;

            public IEnumerable<string> DestinationNames =>
                Days.SelectMany(d => d.Items).Select(i => i.DestinationName).OfType<string>().Distinct();
        }

        /// <param name="DestinationName">Venue on Hodrac (new or existing); linked when found.</param>
        /// <param name="VenueName">Free-text venue when there is no destination, or the fallback if it isn't found.</param>
        private sealed record EventSpec(
            string Name, DateTime StartsAt, DateTime? EndsAt, string? DestinationName,
            string? VenueName, string? VenueAddress, string Organiser,
            long? PriceMinKobo, long? PriceMaxKobo, string? PriceNote,
            string? InstagramHandle, string? TicketUrl, string? WebsiteUrl, string Description);

        private static DescriptionJsonDto Desc(
            string overview, string localPerspective, string directions, string whatToKnow,
            string thingsToBeWaryOf, string hiddenCost, string[] nearby, string bestTime,
            string crowd, string accessibility, string duration) => new()
            {
                Overview = overview,
                LocalPerspective = localPerspective,
                Directions = directions,
                WhatToKnow = whatToKnow,
                ThingsToBeWaryOf = thingsToBeWaryOf,
                HiddenCost = hiddenCost,
                NearbyComplements = nearby.ToList(),
                BestTimeToVisit = bestTime,
                CrowdLevel = crowd,
                Accessibility = accessibility,
                IdealDuration = duration
            };

        // ═══════════════════════════════════════════════════════════════════════
        //  Reference data (same natural keys as AfricaPocSeeder / DestinationsSeeder)
        // ═══════════════════════════════════════════════════════════════════════

        private const string Nigeria = "Nigeria";
        private const string English = "English";
        private const string Yoruba = "Yoruba";
        private const string Lagos = "Lagos";
        private const string Region = "lagos"; // destination image prefix, same as the other Lagos places

        private static readonly string[] LagosLangs = { English, Yoruba };

        private static readonly LanguageSpec[] Languages =
        {
            new(English, "en", Array.Empty<(string, string)>()),
            new(Yoruba, "yo", new[] { ("Thank you", "Ẹ ṣé"), ("How much?", "Ẹ̀lò ni?") }),
        };

        private static readonly CurrencySpec[] Currencies =
        {
            new("NGN", "Nigerian Naira", "₦", 1500m),
        };

        private static readonly CountrySpec[] Countries =
        {
            new(Nigeria, "nigeria", "Africa", "🇳🇬",
                "Visa required for most nationalities (e-visa / visa on arrival approval via the Nigeria Immigration Service); check official requirements before travel.",
                "Type D/G", "Right", 0.075m, LagosLangs, "NGN", "Africa/Lagos"),
        };

        private static readonly CitySpec[] Cities =
        {
            new(Lagos, Nigeria, 6.5244, 3.3792,
                "Nigeria's commercial capital and one of Africa's largest cities — a high-energy sprawl of islands and lagoons famous for its music, art, food and nightlife."),
        };

        // ═══════════════════════════════════════════════════════════════════════
        //  Places already on Hodrac (never recreated; looked up by name)
        // ═══════════════════════════════════════════════════════════════════════

        private const string PiccadillyName = "Piccadilly Suites Barbecue & Grill";
        private const string TerraKultureName = "Terra Kulture";
        private const string TarkwaBayName = "Tarkwa Bay Beach";
        private const string LekkiConservationName = "Lekki Conservation Centre";
        private const string NikeGalleryName = "Nike Art Gallery";
        private const string FreedomParkName = "Freedom Park Lagos";
        private const string LekkiMarketName = "Lekki Arts & Crafts Market";
        private const string KalakutaName = "Kalakuta Republic Museum";
        private const string NationalMuseumName = "National Museum Lagos";
        private const string KrissKrossName = "Kriss Kross Skating Rink";
        private const string SealTeamName = "Seal Team Paintball";
        private const string RufusBeeName = "Rufus & Bee";
        private const string KayakName = "Kayak In Lagos";
        private const string AvistaName = "Avista Beach Resort";
        private const string OmuName = "Omu Resort";
        private const string FarmCityName = "Farm City Lekki";
        private const string IllusionZoneName = "Illusion Zone"; // production has branch-specific names; matched by prefix

        // ═══════════════════════════════════════════════════════════════════════
        //  Shared text
        // ═══════════════════════════════════════════════════════════════════════

        private const string RideHailing =
            "Getting There: Use Bolt, inDrive or LagRide. Uber stopped operating in Nigeria in September 2026. In late December fares can surge to two or three times the usual price and fewer drivers are on the road, so book early and allow extra time.";

        private const string ClubTables =
            "Tables: Clubs don't publish minimum spends. They quote them per night by Instagram DM or WhatsApp, and December nights cost more. Pay deposits only to the venue's official account and keep the receipt.";

        private const string ScamWarning =
            "Scams: In November 2026 the Lagos State Consumer Protection Agency warned about fake tickets, hotel bookings and short-lets. Buy tickets only from the organiser's own links, don't pay into personal accounts, and get a written confirmation.";

        private const string FestiveCrowds =
            "December Crowds: Expect the busiest weeks of the year from about 18 December to early January, with heavy traffic around concert venues from 24 to 27 December.";

        // WAT is UTC+1 with no daylight saving. Written inline (not a static field) because the Events array in
        // another partial file may be initialised before this file's static fields.
        private static DateTime WatToUtc(int year, int month, int day, int hour, int minute = 0)
            => new DateTimeOffset(year, month, day, hour, minute, 0, TimeSpan.FromHours(1)).UtcDateTime;

        // ═══════════════════════════════════════════════════════════════════════
        //  Public API
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>Every blob filename this seeder references, for upload to blob storage.</summary>
        public static IReadOnlyList<string> ExpectedImageFiles =>
            Wishlists.Select(w => $"{w.HeroSlug}_hero.jpg")
                .Concat(Destinations.Select(DestinationImageFile))
                .Distinct()
                .ToList();

        /// <summary>Names of the template wishlists this seeder owns.</summary>
        public static IReadOnlyList<string> WishlistNames => Wishlists.Select(w => w.Name).ToList();

        /// <summary>Slugs of the events this seeder owns.</summary>
        public static IReadOnlyList<string> EventSlugs =>
            Events.Select(e => EventQueries.BaseSlug(e.Name, e.StartsAt)).ToList();

        /// <summary>Names of the destinations this seeder creates.</summary>
        public static IReadOnlyList<string> DestinationNames => Destinations.Select(d => d.Name).ToList();

        public static async Task SeedAsync(HodracDbContext db, CancellationToken ct = default, ILogger? logger = null)
        {
            Validate();

            var strategy = db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                var ownsTransaction = db.Database.CurrentTransaction == null;
                await using var tx = ownsTransaction ? await db.Database.BeginTransactionAsync(ct) : null;

                await SeedCoreAsync(db, logger, ct);

                if (tx != null) await tx.CommitAsync(ct);
            });
        }

        /// <summary>Catches spec mistakes (bad times, over-long fields, duplicate names) before touching the database.</summary>
        private static void Validate()
        {
            var problems = new List<string>();
            var allowedTimes = new HashSet<string> { "Morning", "Afternoon", "Evening" };

            if (Destinations.Select(d => d.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Destinations.Length)
                problems.Add("duplicate destination names");
            if (Wishlists.Select(w => w.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Wishlists.Length)
                problems.Add("duplicate wishlist names");
            if (Wishlists.Select(w => w.HeroSlug).Distinct(StringComparer.Ordinal).Count() != Wishlists.Length)
                problems.Add("duplicate wishlist hero slugs");
            if (EventSlugs.Distinct(StringComparer.Ordinal).Count() != Events.Length)
                problems.Add("duplicate event slugs");

            foreach (var d in Destinations.Where(d => d.Name.Length > 200))
                problems.Add($"destination name too long: {d.Name}");

            foreach (var w in Wishlists)
            {
                if (w.Name.Length > 200) problems.Add($"{w.Name}: name too long");
                if (w.PeopleType.Length > 100) problems.Add($"{w.Name}: people type too long");
                if (w.Persona.Length > 100) problems.Add($"{w.Name}: persona too long");
                for (var i = 0; i < w.Days.Length; i++)
                    if (w.Days[i].Number != i + 1) problems.Add($"{w.Name}: day numbers out of order");
                foreach (var day in w.Days)
                {
                    if (day.Title.Length > 200) problems.Add($"{w.Name} day {day.Number}: title too long");
                    foreach (var item in day.Items)
                    {
                        if (!allowedTimes.Contains(item.Time)) problems.Add($"{w.Name}: bad time '{item.Time}'");
                        if (item.Title.Length > 200) problems.Add($"{w.Name}: item title too long: {item.Title}");
                    }
                }
            }

            foreach (var e in Events)
            {
                if (e.Name.Length > Event.MaxNameLength) problems.Add($"event name too long: {e.Name}");
                if (e.PriceNote is { Length: > Event.MaxPriceNoteLength }) problems.Add($"{e.Name}: price note too long");
                if (e.VenueAddress is { Length: > Event.MaxVenueAddressLength }) problems.Add($"{e.Name}: venue address too long");
                if (e.EndsAt is { } end && end < e.StartsAt) problems.Add($"{e.Name}: ends before it starts");
            }

            if (problems.Count > 0)
                throw new InvalidOperationException("LagosDettyDecemberSeeder specs are invalid: " + string.Join("; ", problems));
        }

        // ═══════════════════════════════════════════════════════════════════════
        //  Implementation
        // ═══════════════════════════════════════════════════════════════════════

        private static async Task SeedCoreAsync(HodracDbContext db, ILogger? logger, CancellationToken ct)
        {
            var now = DateTimeOffset.UtcNow;

            // ─── Batch 1: languages, currencies, categories, tags, country ──────
            var langNames = Languages.Select(l => l.Name).ToList();
            var langByName = (await db.Languages.Where(l => langNames.Contains(l.LanguageName)).ToListAsync(ct))
                .GroupBy(l => l.LanguageName).ToDictionary(g => g.Key, g => g.First());
            foreach (var spec in Languages.Where(s => !langByName.ContainsKey(s.Name)))
            {
                var lang = new Language
                {
                    LanguageId = Guid.NewGuid(),
                    LanguageName = spec.Name,
                    LanguageCode = spec.Code,
                    HelpfulSurvivalPhrasesJson = JsonSerializer.Serialize(
                        spec.Phrases.Select(p => new { phrase = p.Phrase, local = p.Local }), JsonOpts),
                    RequiresCertifiedLocalGuide = false
                };
                db.Languages.Add(lang);
                langByName[spec.Name] = lang;
            }

            var currencyCodes = Currencies.Select(c => c.Code).ToList();
            var currencyByCode = (await db.Currencies.Where(c => currencyCodes.Contains(c.CurrencyCode)).ToListAsync(ct))
                .GroupBy(c => c.CurrencyCode).ToDictionary(g => g.Key, g => g.First());
            foreach (var spec in Currencies.Where(s => !currencyByCode.ContainsKey(s.Code)))
            {
                var cur = new Currency
                {
                    CurrencyId = Guid.NewGuid(),
                    CurrencyCode = spec.Code,
                    CurrencyName = spec.Name,
                    CurrencySymbol = spec.Symbol,
                    ExchangeRateToBase = spec.RateToUsd,
                    LastExchangeRateUpdate = now
                };
                db.Currencies.Add(cur);
                currencyByCode[spec.Code] = cur;
            }

            var categoryKeys = Destinations.SelectMany(d => d.Categories).Distinct().ToList();
            var categoryByKey = (await db.Categories.Where(c => categoryKeys.Contains(c.Key)).ToListAsync(ct))
                .GroupBy(c => c.Key).ToDictionary(g => g.Key, g => g.First());
            foreach (var key in categoryKeys.Where(k => !categoryByKey.ContainsKey(k)))
            {
                var cat = new Category
                {
                    CategoryId = Guid.NewGuid(),
                    Key = key,
                    CategoryName = key.Replace('_', ' ').ToTitleCase(),
                    CategoryDescription = "Auto-added category",
                    IconName = "tag",
                    ColorHex = "#888888"
                };
                db.Categories.Add(cat);
                categoryByKey[key] = cat;
            }

            var tagKeys = Destinations.SelectMany(d => d.Tags).Distinct().ToList();
            var tagByKey = (await db.Tags.Where(t => tagKeys.Contains(t.Key)).ToListAsync(ct))
                .GroupBy(t => t.Key).ToDictionary(g => g.Key, g => g.First());
            foreach (var key in tagKeys.Where(k => !tagByKey.ContainsKey(k)))
            {
                var tag = new Tag
                {
                    TagId = Guid.NewGuid(),
                    Key = key,
                    TagName = key.Replace('_', ' ').ToTitleCase(),
                    TargetPersonaType = "Explorer"
                };
                db.Tags.Add(tag);
                tagByKey[key] = tag;
            }

            var countrySpec = Countries[0];
            var country = await db.Countries.FirstOrDefaultAsync(c => c.CountryName == countrySpec.Name, ct);
            if (country == null)
            {
                country = new Country
                {
                    CountryId = Guid.NewGuid(),
                    CountryName = countrySpec.Name,
                    Continent = countrySpec.Continent,
                    CountryFlagEmoji = countrySpec.Flag,
                    GlobalHeroImage = BlobBase + $"{countrySpec.Slug}_hero.jpg",
                    VisaRequirementsSummary = countrySpec.Visa,
                    PowerPlugType = countrySpec.Plugs,
                    DrivingSide = countrySpec.DrivingSide,
                    EstimatedDailyTaxRate = countrySpec.TaxRate
                };
                db.Countries.Add(country);
            }
            await db.SaveChangesAsync(ct);

            var countryId = country.CountryId;
            var existingCountryLangs = (await db.CountryLanguages.Where(cl => cl.CountryId == countryId)
                    .Select(cl => cl.LanguageId).ToListAsync(ct)).ToHashSet();
            foreach (var langName in countrySpec.LanguageNames)
            {
                var langId = langByName[langName].LanguageId;
                if (existingCountryLangs.Add(langId))
                    db.CountryLanguages.Add(new CountryLanguage { CountryId = countryId, LanguageId = langId });
            }

            // ─── Batch 2: the Lagos city ─────────────────────────────────────────
            var citySpec = Cities[0];
            var city = await db.Cities.FirstOrDefaultAsync(c => c.CityName == citySpec.Name && c.CountryId == countryId, ct);
            if (city == null)
            {
                city = new City
                {
                    CityId = Guid.NewGuid(),
                    CityName = citySpec.Name,
                    CountryId = countryId,
                    Latitude = citySpec.Lat,
                    Longitude = citySpec.Lng,
                    CityDescription = citySpec.Description
                };
                db.Cities.Add(city);
            }
            await db.SaveChangesAsync(ct);
            var cityId = city.CityId;

            // ─── Batch 3: new destinations ───────────────────────────────────────
            var destByName = new Dictionary<string, Destination>(StringComparer.OrdinalIgnoreCase);
            foreach (var spec in Destinations)
            {
                var dest = await db.Destinations
                    .FirstOrDefaultAsync(d => d.DestinationName == spec.Name && d.CountryId == countryId, ct);
                if (dest == null)
                {
                    var search = DestinationSearchFields.Derive(spec.Name);
                    dest = new Destination
                    {
                        DestinationId = Guid.NewGuid(),
                        DestinationName = spec.Name,
                        CleanNormalizedSearchName = search.CleanNormalizedSearchName,
                        MetaphoneCode = search.MetaphoneCode,
                        DoubleMetaphonePrimary = search.DoubleMetaphonePrimary,
                        DoubleMetaphoneSecondary = search.DoubleMetaphoneSecondary,
                        CommonAlternateSpellingsJson = JsonSerializer.Serialize(spec.Alternates, JsonOpts),
                        DescriptionJson = JsonSerializer.Serialize(spec.Desc, JsonOpts),
                        AverageCostPerDay = spec.AvgCost,
                        LuxuryRating = DeriveLuxury(spec.AvgCost, spec.Tags),
                        AccessibilityType = DestinationReferenceData.NormalizeAccessibility(spec.AccessibilityType) ?? spec.AccessibilityType,
                        FamilyFriendlyScore = FamilyScore(spec.Tags),
                        AdventurePaceScore = AdventureScore(spec.Tags),
                        AestheticTrendScore = AestheticTrendScore(spec.Tags),
                        PsychographicVibeTagsJson = JsonSerializer.Serialize(spec.Tags, JsonOpts),
                        Latitude = spec.Lat,
                        Longitude = spec.Lng,
                        SearchHitCount = 0,
                        TimeZone = DestinationReferenceData.NormalizeTimeZone(countrySpec.TimeZone) ?? countrySpec.TimeZone,
                        SafetyLevel = spec.Safety,
                        CountryId = countryId
                    };
                    db.Destinations.Add(dest);
                }
                destByName[spec.Name] = dest;
            }
            await db.SaveChangesAsync(ct);

            // ─── Batch 4: destination junctions + images (add only if missing) ──
            var destIds = destByName.Values.Select(d => d.DestinationId).ToList();
            var existingCities = (await db.DestinationCities.Where(x => destIds.Contains(x.DestinationId))
                .Select(x => new { x.DestinationId, x.CityId }).ToListAsync(ct))
                .Select(x => (x.DestinationId, x.CityId)).ToHashSet();
            var existingLangs = (await db.DestinationLanguages.Where(x => destIds.Contains(x.DestinationId))
                .Select(x => new { x.DestinationId, x.LanguageId }).ToListAsync(ct))
                .Select(x => (x.DestinationId, x.LanguageId)).ToHashSet();
            var existingCurrencies = (await db.DestinationCurrencies.Where(x => destIds.Contains(x.DestinationId))
                .Select(x => new { x.DestinationId, x.CurrencyId }).ToListAsync(ct))
                .Select(x => (x.DestinationId, x.CurrencyId)).ToHashSet();
            var existingCats = (await db.DestinationCategories.Where(x => destIds.Contains(x.DestinationId))
                .Select(x => new { x.DestinationId, x.CategoryId }).ToListAsync(ct))
                .Select(x => (x.DestinationId, x.CategoryId)).ToHashSet();
            var existingTags = (await db.DestinationTags.Where(x => destIds.Contains(x.DestinationId))
                .Select(x => new { x.DestinationId, x.TagId }).ToListAsync(ct))
                .Select(x => (x.DestinationId, x.TagId)).ToHashSet();
            var existingImages = (await db.DestinationImages.Where(x => destIds.Contains(x.DestinationId))
                .Select(x => new { x.DestinationId, x.ImageUrl }).ToListAsync(ct))
                .Select(x => (x.DestinationId, x.ImageUrl)).ToHashSet();

            var currencyId = currencyByCode[countrySpec.CurrencyCode].CurrencyId;
            foreach (var spec in Destinations)
            {
                var id = destByName[spec.Name].DestinationId;

                if (existingCities.Add((id, cityId)))
                    db.DestinationCities.Add(new DestinationCity { DestinationId = id, CityId = cityId });

                foreach (var langName in LagosLangs)
                {
                    var langId = langByName[langName].LanguageId;
                    if (existingLangs.Add((id, langId)))
                        db.DestinationLanguages.Add(new DestinationLanguage { DestinationId = id, LanguageId = langId });
                }

                if (existingCurrencies.Add((id, currencyId)))
                    db.DestinationCurrencies.Add(new DestinationCurrency { DestinationId = id, CurrencyId = currencyId });

                foreach (var catKey in spec.Categories)
                {
                    var catId = categoryByKey[catKey].CategoryId;
                    if (existingCats.Add((id, catId)))
                        db.DestinationCategories.Add(new DestinationCategory { DestinationId = id, CategoryId = catId });
                }

                foreach (var tagKey in spec.Tags)
                {
                    var tagId = tagByKey[tagKey].TagId;
                    if (existingTags.Add((id, tagId)))
                        db.DestinationTags.Add(new DestinationTag { DestinationId = id, TagId = tagId });
                }

                var imageUrl = DestinationImageUrl(spec);
                if (existingImages.Add((id, imageUrl)))
                {
                    db.DestinationImages.Add(new DestinationImage
                    {
                        DestinationImageId = Guid.NewGuid(),
                        DestinationId = id,
                        ImageUrl = imageUrl,
                        ThumbnailUrl = imageUrl,
                        Caption = $"Hero image of {spec.Name}",
                        DisplayOrder = 1,
                        ImageType = "Hero",
                        ShotContext = spec.ShotContext,
                        IsAiGenerated = false
                    });
                }
            }
            await db.SaveChangesAsync(ct);

            // ─── Batch 5: resolve places already on Hodrac ──────────────────────
            var newNames = Destinations.Select(d => d.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var externalRefs = Wishlists.SelectMany(w => w.DestinationNames)
                .Concat(Events.Select(e => e.DestinationName).OfType<string>())
                .Where(n => !newNames.Contains(n))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var external = await ResolveExistingAsync(db, countryId, externalRefs, logger, ct);

            Guid? DestinationIdFor(string name) =>
                destByName.TryGetValue(name, out var d) ? d.DestinationId
                : external.TryGetValue(name, out var e) ? e.Id
                : null;

            var specByName = Destinations.ToDictionary(d => d.Name, StringComparer.OrdinalIgnoreCase);
            string ImageFor(string? name) =>
                name == null ? ""
                : specByName.TryGetValue(name, out var s) ? DestinationImageUrl(s)
                : external.TryGetValue(name, out var e) ? e.ImageUrl
                : "";

            // ─── Batch 6: wishlists, days, items, destination links ─────────────
            foreach (var spec in Wishlists)
            {
                var wishlist = await db.Wishlists
                    .FirstOrDefaultAsync(w => w.IsTemplate && w.WishlistName == spec.Name, ct);

                if (wishlist == null)
                {
                    var basePrice = spec.BasePricePerPerson;
                    wishlist = new Wishlist
                    {
                        WishlistId = Guid.NewGuid(),
                        WishlistName = spec.Name,
                        WishlistDescription = spec.Description,
                        ShortStory = spec.ShortStory,
                        TotalDays = spec.Days.Length,
                        PeopleType = spec.PeopleType,
                        WishlistHeroImage = BlobBase + $"{spec.HeroSlug}_hero.jpg",
                        GlobalInclusionsJson = JsonSerializer.Serialize(spec.Inclusions, JsonOpts),
                        RawContentKeywords = spec.Keywords,
                        PsychologicalVibeTagsJson = JsonSerializer.Serialize(spec.Vibes, JsonOpts),
                        DefaultTravelersCount = 2,
                        BasePricePerPerson = basePrice,
                        CalculatedTotalCost = basePrice * 2,
                        DepositAmountRequired = spec.Deposit,
                        AccommodationInclusions = spec.Accommodation,
                        TransitInclusions = spec.Transit,
                        ActivityInclusions = spec.Activities,
                        IsTemplate = true,
                        IsFeatured = false,
                        PrimaryPersonaTarget = spec.Persona,
                        CreatedAt = now,
                        OwnerUserId = null,
                        ForkedFromId = null
                    };
                    db.Wishlists.Add(wishlist);

                    foreach (var daySpec in spec.Days)
                    {
                        var day = new ItineraryDay
                        {
                            ItineraryDayId = Guid.NewGuid(),
                            DayNumber = daySpec.Number,
                            DayTitle = daySpec.Title,
                            MorningCityId = cityId,
                            AfternoonCityId = cityId,
                            EveningCityId = cityId,
                            TransitFromPreviousDayRouteId = null,
                            WishlistId = wishlist.WishlistId
                        };
                        db.ItineraryDays.Add(day);

                        var order = 1;
                        foreach (var item in daySpec.Items)
                        {
                            db.ItineraryItems.Add(new ItineraryItem
                            {
                                ItineraryItemId = Guid.NewGuid(),
                                ItineraryDayId = day.ItineraryDayId,
                                ItemTitle = item.Title,
                                ItemDescription = item.Description,
                                ItemOrderIndex = order++,
                                TimeOfDay = item.Time,
                                ImageUrl = ImageFor(item.DestinationName),
                                SocialProofBadge = item.Badge,
                                IndividualCostModifier = item.Cost,
                                IsOptionalActivity = item.Optional,
                                IsSelectedByDefault = !item.Optional
                            });
                        }
                    }
                    logger?.LogInformation("Seeding wishlist {Name}.", spec.Name);
                }

                // Links to every place the itinerary uses (add only if missing; also for existing wishlists,
                // so places added to Hodrac later get linked on the next run).
                var wishlistId = wishlist.WishlistId;
                var linked = (await db.WishlistDestinations.Where(wd => wd.WishlistId == wishlistId)
                    .Select(wd => wd.DestinationId).ToListAsync(ct)).ToHashSet();
                foreach (var name in spec.DestinationNames)
                {
                    if (DestinationIdFor(name) is { } destId && linked.Add(destId))
                        db.WishlistDestinations.Add(new WishlistDestination { WishlistId = wishlistId, DestinationId = destId });
                }

                await db.SaveChangesAsync(ct);
            }

            // ─── Batch 7: events ─────────────────────────────────────────────────
            await SeedEventsAsync(db, cityId, DestinationIdFor, logger, ct);
        }

        private sealed record ExistingPlace(Guid Id, string Name, string ImageUrl);

        /// <summary>
        /// Finds places already on Hodrac by exact name (case-insensitive), falling back to the first name that
        /// starts with the reference (for places with branch suffixes, such as "Illusion Zone").
        /// </summary>
        private static async Task<Dictionary<string, ExistingPlace>> ResolveExistingAsync(
            HodracDbContext db, Guid countryId, List<string> refs, ILogger? logger, CancellationToken ct)
        {
            var result = new Dictionary<string, ExistingPlace>(StringComparer.OrdinalIgnoreCase);
            if (refs.Count == 0) return result;

            var candidates = await db.Destinations.Where(d => d.CountryId == countryId)
                .OrderBy(d => d.DestinationName)
                .Select(d => new { d.DestinationId, d.DestinationName })
                .ToListAsync(ct);

            foreach (var name in refs)
            {
                var match = candidates.FirstOrDefault(c => string.Equals(c.DestinationName, name, StringComparison.OrdinalIgnoreCase))
                    ?? candidates.FirstOrDefault(c => c.DestinationName.StartsWith(name, StringComparison.OrdinalIgnoreCase));
                if (match == null)
                {
                    logger?.LogWarning("Place '{Name}' is not on Hodrac yet: its itinerary items are seeded without an image or link.", name);
                    continue;
                }
                result[name] = new ExistingPlace(match.DestinationId, match.DestinationName, "");
            }

            var ids = result.Values.Select(p => p.Id).Distinct().ToList();
            var images = (await db.DestinationImages.Where(i => ids.Contains(i.DestinationId))
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => new { i.DestinationId, i.ImageUrl })
                    .ToListAsync(ct))
                .GroupBy(i => i.DestinationId)
                .ToDictionary(g => g.Key, g => g.First().ImageUrl);

            foreach (var key in result.Keys.ToList())
            {
                var place = result[key];
                if (images.TryGetValue(place.Id, out var url)) result[key] = place with { ImageUrl = url };
            }
            return result;
        }

        private static async Task SeedEventsAsync(
            HodracDbContext db, Guid cityId, Func<string, Guid?> destinationIdFor, ILogger? logger, CancellationToken ct)
        {
            var slugs = EventSlugs.ToList();
            var existing = await db.Events.Where(e => slugs.Contains(e.Slug)).ToListAsync(ct);
            var existingBySlug = existing.ToDictionary(e => e.Slug, StringComparer.Ordinal);
            var now = DateTime.UtcNow;

            foreach (var spec in Events)
            {
                var slug = EventQueries.BaseSlug(spec.Name, spec.StartsAt);
                var destId = spec.DestinationName is { } dn ? destinationIdFor(dn) : null;

                if (existingBySlug.TryGetValue(slug, out var ev))
                {
                    // Only an event still in the fallback state (seeded before its venue existed) is linked now.
                    if (destId is not null && ev.DestinationId == null && spec.DestinationName is not null
                        && ev.VenueName == spec.DestinationName)
                    {
                        ev.DestinationId = destId;
                        ev.VenueName = null;
                        ev.UpdatedAt = now;
                        logger?.LogInformation("Linked existing event {Slug} to {Venue}.", slug, spec.DestinationName);
                    }
                    continue;
                }

                db.Events.Add(new Event
                {
                    Id = Guid.NewGuid(),
                    Name = spec.Name,
                    Slug = slug,
                    Description = spec.Description,
                    Organiser = spec.Organiser,
                    StartsAt = spec.StartsAt,
                    EndsAt = spec.EndsAt,
                    TimeZone = Event.DefaultTimeZone,
                    DestinationId = destId,
                    VenueName = destId is not null ? null : spec.VenueName ?? spec.DestinationName,
                    VenueAddress = spec.VenueAddress,
                    CityId = cityId,
                    TicketUrl = spec.TicketUrl,
                    PriceMinKobo = spec.PriceMinKobo,
                    PriceMaxKobo = spec.PriceMaxKobo,
                    Currency = Event.DefaultCurrency,
                    PriceNote = spec.PriceNote,
                    InstagramHandle = spec.InstagramHandle,
                    WebsiteUrl = spec.WebsiteUrl,
                    IsPublished = true,
                    CreatedAt = now,
                    UpdatedAt = now,
                });
                logger?.LogInformation("Seeding event {Slug}.", slug);
            }

            await db.SaveChangesAsync(ct);
        }

        // ═══════════════════════════════════════════════════════════════════════
        //  Helpers
        // ═══════════════════════════════════════════════════════════════════════

        private static string DestinationImageFile(DestSpec spec) =>
            $"{Region}_{DestinationSearchFields.Normalize(spec.Name).Replace(' ', '-')}.jpg";

        private static string DestinationImageUrl(DestSpec spec) => BlobBase + DestinationImageFile(spec);

        // Same scoring rules as the other trip seeders.
        private static int DeriveLuxury(decimal avgCost, IEnumerable<string> tagKeys)
        {
            var hasPremium = tagKeys.Contains("premium");
            if (hasPremium || avgCost > 200) return 5;
            if (avgCost > 100) return 4;
            if (avgCost > 40) return 3;
            if (avgCost > 10) return 2;
            return 1;
        }

        private static int FamilyScore(IEnumerable<string> tagKeys)
        {
            var k = tagKeys.ToHashSet();
            int s = 1;
            if (k.Contains("family_friendly")) s += 2;
            if (k.Contains("walkable")) s += 1;
            if (k.Contains("educational")) s += 1;
            if (k.Contains("adventurous")) s -= 1;
            if (k.Contains("nightlife")) s -= 1;
            return Math.Clamp(s, 1, 5);
        }

        private static int AdventureScore(IEnumerable<string> tagKeys)
        {
            var k = tagKeys.ToHashSet();
            int s = 1;
            if (k.Contains("adventurous")) s += 2;
            if (k.Contains("nature")) s += 1;
            if (k.Contains("hidden_gem")) s += 1;
            if (k.Contains("relaxing")) s -= 1;
            if (k.Contains("tourist_hotspot")) s -= 1;
            return Math.Clamp(s, 1, 5);
        }

        private static int AestheticTrendScore(IEnumerable<string> tagKeys)
        {
            var k = tagKeys.ToHashSet();
            if (k.Contains("photography") || k.Contains("architecture")) return 4;
            return 2;
        }
    }
}
