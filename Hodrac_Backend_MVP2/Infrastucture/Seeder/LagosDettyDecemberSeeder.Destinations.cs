namespace Hodrac_Backend_MVP2.Infrastucture.Seeder
{
    // New Lagos places for the Detty December wishlists. Facts come from research on 1 December 2026;
    // the main sources are noted above each place. Coordinates are approximate (street or area level)
    // unless noted. AvgCost is a rough USD figure per person for a typical visit, at about ₦1,500 per US$.
    public static partial class LagosDettyDecemberSeeder
    {
        // Names checked against every other seeder; none collide.
        private const string SolName = "SOL Beach by BoxMall";
        private const string WaveName = "Wave Beach Lagos";
        private const string KymaName = "KYMA Beach Lagos";
        private const string PopName = "Pop Beach Club";
        private const string JaraName = "Jara Beach Resort";
        private const string LobsterName = "Lobster Beach Resort";
        private const string IlasheName = "Ilashe Beach";
        private const string TurakaName = "Túraká Rooftop, EbonyLife Place";
        private const string EkoName = "Eko Hotels & Suites";
        private const string FourPointsName = "Four Points by Sheraton Lagos";
        private const string ShoregateName = "Shoregate Hotels";
        private const string MisanName = "Misan Hotel Lekki";
        private const string LufasiName = "Lufasi Lodges";
        private const string YankeeName = "Yankee by Lustro";
        private const string ZazaName = "ZAZA Lagos";
        private const string BohoName = "Boho Lagos";
        private const string OctoName = "OCTO Lagos";
        private const string LibraryName = "The Library Lagos";
        private const string MakoName = "Mako Lagos";
        private const string VanitiName = "VANITI Lagos";
        private const string GuestListName = "The GuestList Lagos";
        private const string JaysName = "Jay's Diner";
        private const string SlowName = "SLoW Lagos";
        private const string WakameName = "Wakame Asian Kitchen & Grill";
        private const string YokoName = "Yoko Lagos";
        private const string MilaName = "Mila Kitchen & Cocktail Bar";
        private const string CilantroName = "Cilantro Lagos";
        private const string YellowChilliName = "Yellow Chilli Victoria Island";
        private const string FioraName = "Fiora Garden";
        private const string ShuName = "Shu Garden Chinese Restaurant";
        private const string AjojeName = "Ajoje";
        private const string BrunName = "BRÜN Cafe";
        private const string BydName = "BYD Café, Victoria Island";
        private const string IstanbulName = "Istanbul Cafe & Grill";
        private const string BrunchBarName = "The Brunch Bar Lagos";
        private const string AmaraName = "Amara By Delis";
        private const string CafeVerdeName = "Cafe Verde Lagos";
        private const string ArtCafeName = "Art Cafe Lagos";
        private const string BriskName = "Brisk Lagos";
        private const string CafeteriaName = "Cafeteria Nigeria";
        private const string MilkHoneyName = "Milk and Honey Lagos";
        private const string MamatchaName = "Mamatcha";
        private const string BffName = "BFF Lagos (Bar Food & Friends)";
        private const string TkoName = "TKO Lagos";
        private const string NokName = "NOK by Alara";
        private const string OfadaBoyName = "Ofada Boy";
        private const string IkokoName = "Ikökö Restaurant & Bar";
        private const string AmokeOgeName = "Amoke Oge";
        private const string AkankeName = "Àkànkè Àlàmàlà at Ibile Foods";
        private const string HakunaName = "Hakuna Matata Theme Park";
        private const string GoKartzName = "Go Kartz by Immersia";
        private const string UpbeatName = "Upbeat Recreation Centre";
        private const string ApapaParkName = "Apapa Amusement Park";
        private const string JRandleName = "J. Randle Centre for Yoruba Culture & History";
        private const string OrikiName = "ORÍKÌ Spa";

        private static readonly DestSpec[] Destinations =
        {
            // ═══ Beaches and beach clubs ═══

            // thelagosweekender.com/?p=10229 (Jul 2025: ₦5,000 entry); Wanderlog 2026 reviews (₦10,000 gate);
            // kupi.com (hours); boxmall.co. Successor to The Good Beach, demolished in 2024.
            new(SolName, 6.4300, 3.4900, 10m, "Car", 3,
                new[] { "beach_coast", "entertainment_nightlife" },
                new[] { "beach", "social", "group_friendly", "family_friendly", "best_evening", "budget_friendly" },
                new[] { "SOL Beach", "Sol Beach Lagos", "Sol Beach Elegushi", "Sol Beach Elegushi by Boxmall", "Sol Oniru", "SOL Beach Club", "Sol by BoxMall" }, "Exterior",
                Desc(
                    "SOL Beach by BoxMall is a beach club on Elegushi private beach in Ikate, Lekki Phase 1. It opened on the stretch where The Good Beach stood until it was pulled down in 2024. By day there are loungers, cabanas, an adults' pool, small shops, jet skis and kayaks, and a kids' area. In the evening a night market sets up and the lounge carries on late.\n\nWhat to Do: Spend a lazy afternoon on a lounger, then stay for sunset and the night market.",
                    "It's one of the cheaper ways to spend a day on the Lekki beaches, and it fills up on weekend afternoons with friends and families staying through to sunset. Google reviewers had rated it 4.3 from over 1,100 reviews by October 2026.",
                    "Address: Elegushi private beach, Gate 2, Ikate, Lekki Phase 1.\n\n" + RideHailing,
                    "Entry: A July 2025 guide gave ₦5,000 for adults, ₦3,000 for ages 7 to 17 and free for under-6s. Reviews from 2026 mention a ₦10,000 gate fee, so take enough for the higher figure.\n\nLoungers: Free, or about ₦2,000 with an umbrella. Cabanas and the pool cost extra.\n\nHours: Listed as Monday to Thursday 10am to 1am, and Friday to Sunday 10am to 3am.\n\nFood and Drink: You can't bring your own.",
                    "Sea: The Lagos surf is strong, with rip currents. Stay in your depth.\n\nPrices: Ask what the cabana or pool charge covers before you sit down.\n\n" + FestiveCrowds,
                    "Gate fee: ₦5,000-₦10,000 (about US$3-$7).\nCabana or pool: extra.\nFood and drinks: bought inside.\nRide-hailing both ways: about ₦8,000-₦25,000 in December.",
                    new[]
                    {
                        "Wave Beach Lagos: Another beach club on the same Elegushi stretch.",
                        "KYMA Beach Lagos: The upmarket option on Elegushi Royal Beach.",
                        "Mamatcha: Matcha and pizza in Lekki Phase 1 on the way back."
                    },
                    "Late afternoon to sunset. Weekends and holidays are busiest, and Boxing Day (26 December) is usually the busiest beach day of the year.",
                    "High at weekends (8/10).",
                    "Rating: 4/10. Soft sand and steps in places; ask staff about access to the pool and lounges.",
                    "Half a day.")),

            // wavebeachlagos.com (hours, booking); thelagosweekender.com/?p=10229 (Jul 2025 prices).
            new(WaveName, 6.4305, 3.4920, 15m, "Car", 3,
                new[] { "beach_coast", "entertainment_nightlife" },
                new[] { "beach", "nightlife", "music", "social", "group_friendly", "best_at_night" },
                new[] { "Wave Beach", "Wave Beach Club", "Wave Beach Club Lagos", "Wave Lagos", "Wave Beach Elegushi" }, "Exterior",
                Desc(
                    "Wave Beach Lagos is a party beach on Elegushi Private Beach Road in Ikate, Lekki Phase 1. Weekends bring DJs on the sand, raves, live music and karaoke, and there are themed nights such as Wild Wednesday and the Friday Rave. It also has a pool, cabanas and VIP packages, plus volleyball, archery, snooker and a playground for children in the daytime.\n\nWhat to Do: Come in the afternoon for the pool and the sand, or late for the DJ sets.",
                    "Wave is where people go for a beach party that runs past midnight. The weekend crowd is young and loud, and weekdays are calmer.",
                    "Address: Elegushi Private Beach Road, Ikate, Lekki Phase 1.\n\n" + RideHailing,
                    "Entry: About ₦10,000 at weekends in 2025, with lower or free entry on weekdays. Some guests reported an extra ₦2,000 gate fee.\n\nFood: Platters cost roughly ₦7,000-₦40,000 in 2025.\n\nHours: Monday to Thursday 11am to 4am, Friday to Sunday 11am to 6am.\n\nBooking: Reserve a table on wavebeachlagos.com, on WhatsApp (+234 912 598 4938) or at info@wavebeachlagos.com.",
                    "Sea: Don't swim after drinking, and keep out of the water at night.\n\nGetting Home: Book your ride before the party ends, as drivers get scarce late at night.\n\n" + ClubTables,
                    "Weekend entry: about ₦10,000-₦12,000.\nCabanas and VIP packages: extra.\nPlatters: ₦7,000-₦40,000 (2025).\nLate-night ride home: expect surge pricing.",
                    new[]
                    {
                        "SOL Beach by BoxMall: A calmer day beach next door.",
                        "KYMA Beach Lagos: For a quieter, dressier evening.",
                        "Jay's Diner: Late-night food in Ikoyi after the party."
                    },
                    "Weekend afternoons into the night.",
                    "High on weekend nights (9/10).",
                    "Rating: 4/10. Sand and steps; parts of the venue are on hard floors.",
                    "Half a day or a night.")),

            // kymabeachlagos.com (hours, booking); bellanaija.com/2025/10/kyma-beach-club (opening 2 Nov 2025).
            // No prices or minimum spends are published anywhere.
            new(KymaName, 6.4310, 3.4960, 80m, "Car", 3,
                new[] { "beach_coast", "food_experience", "entertainment_nightlife" },
                new[] { "beach", "premium", "couple_friendly", "music", "relaxing", "best_evening" },
                new[] { "KYMA Beach", "Kyma Beach Club", "Kyma Lagos", "KYMA Beach Club Lagos", "Kyma Elegushi", "LYA Restaurant" }, "Exterior",
                Desc(
                    "KYMA Beach Lagos is an upmarket beach club on Elegushi Royal Beach in Ikate, Lekki, which opened on 2 November 2025. It has private casitas, beach beds, an infinity splash pool and a wellness area with sunrise yoga and treatments. Its restaurant is called LYA, and resident DJs play every day.\n\nWhat to Do: Book a beach bed or casita for the afternoon, then stay for dinner at LYA and the sunset DJ set.",
                    "It's the dressier end of the Elegushi beach clubs. The site describes the evenings as 'dressed up', so pack something smarter than beachwear for after dark.",
                    "Address: Elegushi Royal Beach, Ikate, Lekki.\n\n" + RideHailing,
                    "Hours: Monday to Thursday 12pm to 2am, Friday to Sunday 10am to 5am.\n\nBooking: WhatsApp or call +234 906 202 8866, use the VIP and tables page on kymabeachlagos.com, email info@kymabeachlagos.com, or book through SevenRooms.\n\nPrices: KYMA doesn't publish prices or minimum spends, so ask when you book.",
                    "Prices: Get the casita or bed minimum spend in writing before you arrive.\n\n" + ClubTables,
                    "Casita or beach bed: minimum spend, quoted on request.\nDinner at LYA: not published; budget for a fine-dining bill.\nRide-hailing: surge pricing at night.",
                    new[]
                    {
                        "SOL Beach by BoxMall: The cheaper beach club along the same beach.",
                        "Wave Beach Lagos: For a louder party night.",
                        "The Brunch Bar Lagos: All-day brunch in Lekki Phase 1."
                    },
                    "Afternoon to late evening; weekends for the DJ sets.",
                    "Medium (6/10); higher at weekends.",
                    "Rating: 5/10. Ask about access to the casitas and the pool deck.",
                    "An afternoon and evening.")),

            // popbeachclub.com (stays from ₦100k; Tarkwa Bay standard room and bungalows ₦150k; booking);
            // trip.com listing (Mama Mukaila Jetty, Ilashe); giftcollins.com 2021 (boats; dated).
            new(PopName, 6.3950, 3.3380, 70m, "Boat", 3,
                new[] { "beach_coast" },
                new[] { "beach", "relaxing", "group_friendly", "couple_friendly", "hidden_gem" },
                new[] { "Popbeachclub", "Pop Beach", "Pop Beach Club Ilashe", "Pop Beach Club Tarkwa Bay", "Pop Beach Lagos", "The Ilashe Reset" }, "Exterior",
                Desc(
                    "Pop Beach Club (written Popbeachclub on its website) is a members' beach club with rooms, bungalows and chalets at two Lagos beaches you reach by boat: Ilashe and Tarkwa Bay. Members get daytime access all year, and anyone can book a stay. 'The Ilashe Reset' is a private stay for up to eight guests.\n\nWhat to Do: Book a night or two by the sea, away from the city traffic.",
                    "It's an easy way to spend a night on the islands without renting a whole beach house. The club sells its own merchandise too, such as 'Plastic Fantastic' shorts for ₦30,000-₦45,000.",
                    "Location: Ilashe (Mama Mukaila Jetty) and Tarkwa Bay, both reached by boat only.\n\nGetting There: Boats leave from jetties in Ikoyi, Victoria Island and Lekki. The club has said it doesn't run its own boats, so arrange one with the club's help when you book, and agree the price for both directions first.",
                    "Stays: From ₦100,000 a night (about US$67). A standard room at Tarkwa Bay or a Pop Bungalow is ₦150,000 (about US$100). Group bookings start at ₦1 million, and new sign-ups get ₦25,000 off a first booking.\n\nCheck-in and Out: 2pm and 12pm.\n\nBooking: popbeachclub.com, +234 803 300 6319 or Hello@popbeachclub.com. Membership fees aren't published.",
                    "Boats: Life jackets are compulsory, and boats don't run late at night, so plan to arrive before dark.\n\nSea: The ocean side has strong currents.",
                    "Room: from ₦100,000-₦150,000 a night.\nBoat both ways: extra, agreed with the boat operator.\nFood and drinks: on the island.",
                    new[]
                    {
                        "Ilashe Beach: Sunday parties and private beach houses along the same strip.",
                        "Tarkwa Bay Beach: The calmer, cheaper beach for a day trip.",
                        "Jay's Diner: Food in Ikoyi when you're back on the mainland side."
                    },
                    "Weekdays for quiet; Sundays are the liveliest day on Ilashe.",
                    "Low to medium (4/10).",
                    "Rating: 3/10. You board and leave small boats at jetties and walk on sand.",
                    "1-2 nights.")),

            // jarabeachresort.com (address, booking rules); nairametrics.com 2025-09-13 and 2026-05-23 (prices).
            new(JaraName, 6.4380, 3.8650, 100m, "Car", 1,
                new[] { "beach_coast" },
                new[] { "beach", "relaxing", "couple_friendly", "family_friendly", "premium" },
                new[] { "Jara Beach", "Jara Beach Resort Lagos", "Jara Resort", "Jara Eleko", "Jara Beach Ibeju-Lekki", "Jara day pass" }, "Exterior",
                Desc(
                    "Jara Beach Resort is a small all-inclusive resort on Museyo Beach at Eleko, Ibeju-Lekki, about an hour's drive east of Lekki Phase 1. It has 20 en-suite rooms, two pools, an outdoor gym, table tennis and a fire pit, and armed guards on duty around the clock. Meals and snacks are included in the price. It also sells day passes to pre-booked guests, about 100 a day, every day of the year.\n\nWhat to Do: Book a day pass for an afternoon by the pool and the sea, or stay overnight.",
                    "Lagosians use it for a quiet weekend or a day away from the city. Children are welcome, and there are child day passes.",
                    "Address: Museyo Beach, Eleko, Lotu Street, off Lekki Free Trade Zone Road, Ibeju-Lekki. Turn at Museyo Bus Stop.\n\nGetting There: By road only, about 1 hour from Lekki Phase 1 without traffic. A car with a driver is easier than ride-hailing for the trip back.",
                    "Day Pass (12pm-6pm): Weekdays ₦50,000 with alcohol or ₦40,000 without. Weekends ₦70,000 with alcohol or ₦50,000 without. Children ₦20,000 on weekdays and ₦35,000 at weekends.\n\nRooms: Priced per adult per night, all-inclusive: Garden ₦150,000, Ocean Deluxe ₦165,000, Family or Studio ₦185,000, Superior ₦205,000 and Loft ₦225,000. Add 7.5% VAT and 5% consumption tax. These figures come from Nairametrics (May 2026), and December rates weren't published.\n\nBooking: booking.jarabeachresort.com or bookings@jarabeachresort.com. The resort says bookings are not confirmed over WhatsApp or DMs. Call +234 703 513 7057 (Monday to Saturday, 9am to 5pm) or +234 707 101 0222 (24 hours).",
                    "Pre-Booking Only: Guests without a paid booking are turned away.\n\nSea: Swim only where staff say it's safe; the Atlantic here has strong currents.",
                    "Day pass: ₦40,000-₦70,000 (about US$27-$47).\nRoom: ₦150,000-₦225,000 per adult per night, plus 12.5% taxes.\nCar and driver for the day: about ₦120,000-₦300,000.",
                    new[]
                    {
                        "Lobster Beach Resort: Another beach resort a short walk along Museyo.",
                        "Lufasi Lodges: Dome tents by a nature park on the way back towards Lekki.",
                        "Lekki Conservation Centre: The canopy walk, on the same expressway."
                    },
                    "Any day; book weeks ahead for December weekends.",
                    "Low (3/10); numbers are capped.",
                    "Rating: 5/10. Ask about step-free rooms and the route to the beach.",
                    "A day, or 1-2 nights.")),

            // lobsterbeachresort.com (room rates, booking); sabiabuja.com Jul 2026 (activities, day passes; lower and
            // probably out of date, used only for the activity list).
            new(LobsterName, 6.4385, 3.8635, 120m, "Car", 1,
                new[] { "beach_coast", "food_experience" },
                new[] { "beach", "romantic", "couple_friendly", "relaxing", "premium" },
                new[] { "Lobster Beach", "Lobster Beach Resort Lagos", "Lobster Resort Ibeju-Lekki", "Lobster Beach Resort Museyo", "Lobster Beach Lofts" }, "Exterior",
                Desc(
                    "Lobster Beach Resort has beachfront lofts, a restaurant serving seafood, Nigerian and continental food, and a spa, at Museyo in the Eleko area of Ibeju-Lekki, near Jara. Guests can also book activities such as horse riding, wine tasting, sip-and-paint, pottery and a floating breakfast.\n\nWhat to Do: Book a loft for a couple's night by the sea, or come for the day and add a massage or a horse ride.",
                    "Couples like it for anniversaries and short breaks. The lofts face the sea.",
                    "Address: Plot 5, Museyo Road, Museyo Town, Ibeju-Lekki (Eleko area).\n\nGetting There: By road, about 45 minutes to an hour from Victoria Island without traffic.",
                    "Lofts (official site): a one-bed beachfront loft for a couple is ₦350,000 a night, a single loft about ₦300,000, and a two-bed beachfront loft ₦550,000.\n\nDay Passes and Activities: A July 2026 blog listed day passes at ₦15,000-₦35,000 and a couples' massage at ₦130,000, but its room prices were lower than the official ones, so confirm everything when you book.\n\nBooking: lobsterbeachresort.com, +234 708 150 4797 or contact@lobsterbeachresort.com.",
                    "Prices: Get December rates in writing; the published figures may not apply over the holidays.\n\nSea: Swim only where staff say it's safe.",
                    "Loft for two: ₦350,000-₦550,000 a night.\nActivities and spa: extra.\nCar and driver: about ₦120,000-₦300,000 a day.",
                    new[]
                    {
                        "Jara Beach Resort: The all-inclusive next door.",
                        "Lufasi Lodges: Glamping by a nature park on the Lekki-Epe Expressway.",
                        "Lekki Conservation Centre: The canopy walk on the drive back."
                    },
                    "Weekdays are quieter; book December weekends well ahead.",
                    "Low (3/10).",
                    "Rating: 4/10. Ask about steps up to the lofts.",
                    "1-2 nights, or a day.")),

            // nigeriawide.com/listing/sunday-at-ilashe (Dec 2025 tiers); nairametrics.com 2025-09-13 and 2026-05-23
            // (beach houses); lacreambeachlagos.com and boatnaijalagos.com (2026 charters); thelagosweekender.com/?p=7361.
            new(IlasheName, 6.3960, 3.3330, 70m, "Boat", 2,
                new[] { "beach_coast", "entertainment_nightlife" },
                new[] { "beach", "social", "group_friendly", "music", "premium" },
                new[] { "Ilashe", "Ilashe Lagos", "Sunday at Ilashe", "SAI", "Ilashe beach party", "Ilashe beach house", "Sencillo Lagos", "La Manga Beach Villa", "Havara Beach House", "Aqualina Ilashe" }, "Landscape",
                Desc(
                    "Ilashe is a strip of beach between the Atlantic and the Lagos Lagoon, west of Tarkwa Bay and close to Ibeshe and Snake Island. You can only get there by boat. Most of it is private beach houses, which groups hire for the day or the night, and on Sundays it's the setting for the 'Sunday at Ilashe' parties.\n\nWhat to Do: Go to a Sunday at Ilashe party, or split a beach house with friends for a day.",
                    "Sunday is Ilashe's big day. Sunday at Ilashe is a Lagos party brand started by Lawal Hardcore and Michael Sonariwo, and it has run Detty December editions before.",
                    "Getting There: Boats take about 25-45 minutes from jetties in Ikoyi, Victoria Island and Lekki Phase 1; party boats have left from Falomo Bridge in Ikoyi. Most beach houses don't include the boat, and a private charter cost ₦600,000-₦950,000 for a group boat in 2026.",
                    "Sunday at Ilashe: A December 2025 listing had Early Bird tickets at ₦70,000 and Standard at ₦100,000, each with the return boat, a jeep from the jetty, food, two cocktails and merchandise, plus a VIP table of eight for ₦2.8 million and a 5% service fee. December 2026 dates and prices weren't out on 1 December, so check the organiser's own page.\n\nBeach Houses: In 2025-2026 Sencillo charged ₦2.25-₦2.5 million for a day (boats included), Havara from ₦1.26 million for a weekday, and La Manga ₦600,000 for a couple's day or ₦150,000 per person in a group. Sencillo's peak rates for 15 December to 7 January hadn't been set.",
                    "Boats: Life jackets are compulsory and boats don't run late at night. Agree the return time before you leave.\n\nSea: The ocean side has strong currents; swim only where locals do.\n\n" + ScamWarning,
                    "Sunday at Ilashe ticket: ₦70,000-₦100,000 in 2025 (boat included).\nPrivate boat charter: ₦600,000-₦950,000 per boat.\nBeach house: ₦600,000 to ₦2.5 million or more a day.",
                    new[]
                    {
                        "Pop Beach Club: Rooms and bungalows on Ilashe and Tarkwa Bay.",
                        "Tarkwa Bay Beach: The cheaper, calmer beach nearer the harbour.",
                        "Kayak In Lagos: Kayaking on the lagoon from Victoria Island."
                    },
                    "Sundays for the parties; weekdays for a quiet beach house.",
                    "Medium to high on Sundays (7/10).",
                    "Rating: 2/10. Small boats, jetties and soft sand.",
                    "A full day.")),

            // turakalagos.com (hours, booking); eatdrinklagos.com Dec 2022 review (prices, dated); ebonylifeplace.com.
            new(TurakaName, 6.4268, 3.4262, 30m, "Car", 1,
                new[] { "food_experience", "viewpoint_scenic_spot" },
                new[] { "best_evening", "couple_friendly", "photography", "music", "social" },
                new[] { "Turaka", "Túraká", "Turaka Lagos", "Turaka Rooftop", "Turaka EbonyLife", "EbonyLife Place rooftop", "Turaka Live" }, "Interior",
                Desc(
                    "Túraká is a glass-walled rooftop restaurant and bar on the top floor of EbonyLife Place in Victoria Island, with views over the Atlantic, Eko Atlantic and the Victoria Island skyline. The menu is Nigerian fusion, and the house cocktail is the 'Toll Gate'. A live band plays at Túraká Live every other Thursday. The White Orchid Hotel is in the same building.\n\nWhat to Do: Come for sunset drinks, then stay for dinner.",
                    "It's a popular sunset spot, and the view is the reason most people go.",
                    "Address: Top floor, EbonyLife Place, 1637 Adetokunbo Ademola Street, Victoria Island.\n\n" + RideHailing,
                    "Hours: Monday to Thursday and Sunday 11am to 11pm; Friday and Saturday 11am to 1am.\n\nBooking: Reisty (app.reisty.com/turaka/reservation) or 0906 800 0025. Walk-ins are welcome; book for groups of six or more.\n\nPrices: The latest prices we found date from late 2022 (mains ₦6,500-₦8,500 and cocktails about ₦6,500 then) and will be higher now. VAT and consumption tax are added.",
                    "Sunset Tables: Window tables go first, so book ahead in December.\n\nBill: Taxes are added to menu prices.",
                    "Dinner and a cocktail: budget roughly ₦30,000-₦60,000 per person (estimate; current menu not published).\nTaxes: added to the bill.",
                    new[]
                    {
                        "Terra Kulture: A play or musical a few minutes away.",
                        "Eko Hotels & Suites: Next door on Adetokunbo Ademola Street.",
                        "The Library Lagos: A dinner-and-show club on the same street."
                    },
                    "Just before sunset (around 6:30pm in December).",
                    "Medium (6/10); busy at weekends.",
                    "Rating: 6/10. Reached by lift.",
                    "2-3 hours.")),

            // ═══ Places to stay ═══

            // ekohotels.com; okaynews.com Jun 2025 (room rates); eurweb.com and riotimesonline.com (Flytime 2026 run).
            new(EkoName, 6.4262, 3.4290, 230m, "Car", 1,
                new[] { "food_experience", "entertainment_nightlife" },
                new[] { "premium", "family_friendly", "couple_friendly", "music", "tourist_hotspot" },
                new[] { "Eko Hotel", "Eko Hotel and Suites", "Eko Hotels and Suites", "Eko Convention Centre", "Eko Signature", "Eko Suites", "Eko Hotel Victoria Island" }, "Exterior",
                Desc(
                    "Eko Hotels & Suites is a large hotel complex on Adetokunbo Ademola Street in Victoria Island. It's spread across several buildings, Eko Hotel, Eko Gardens, Eko Suites, Eko Signature and Eko Tower II, and has restaurants including the penthouse Sky Restaurant, ATARODO, Lagoon Breeze, the Calabash Bar, Lagos Irish Pub and RED Chinese. The Eko Convention Centre on site hosts Flytime's December concerts, and the Hakuna Matata Theme Park is run by the hotel.\n\nWhat to Do: Stay here if you're going to the Flytime shows, so you can walk back to your room afterwards.",
                    "Over Detty December, Eko is the centre of the concert season. In 2026 Flytime runs House of R&B on 20 December, Rhythm Unplugged on 21 December, Flytime Fest from 22 to 24 December and Flytime Circle on Christmas Day at the convention centre.",
                    "Address: Plot 1415 Adetokunbo Ademola Street, Victoria Island.\n\nFrom the Airport: About 24 km. Allow 1-2 hours in December traffic and book a pickup in advance.",
                    "Rates (June 2025, with breakfast and the 10% service charge): Eko Garden Classic ₦310,000, Eko Garden Superior ₦345,000, Eko Suites Deluxe ₦430,000, Eko Signature Club Suite ₦635,000, and up to ₦2.5 million for the Presidential Suite. December 2026 rates weren't published, and festive dates sell out early.\n\nBooking: reservation@ekohotels.com or +234 909 277 2700.",
                    "Concert Nights: Traffic around the hotel is very heavy before and after Flytime shows.\n\n" + ScamWarning,
                    "Room: from ₦310,000 a night (2025), more in December.\nBreakfast if not included: about ₦30,000 per adult.\nHakuna Matata passes: extra.",
                    new[]
                    {
                        "Hakuna Matata Theme Park: The inflatable theme park run by the hotel.",
                        "Túraká Rooftop, EbonyLife Place: Sunset drinks a short drive away.",
                        "Terra Kulture: Plays and musicals in Victoria Island."
                    },
                    "Book months ahead for 20-25 December.",
                    "High in December (8/10).",
                    "Rating: 7/10. Lifts and accessible rooms; ask when booking.",
                    "A base for 2 nights or more.")),

            // marriott.com (LOSFP listing, via search); cvent.com; trip.com reviews (7.8/10, 2026). No published rate.
            new(FourPointsName, 6.4350, 3.4560, 90m, "Car", 1,
                new[] { "food_experience" },
                new[] { "premium", "couple_friendly", "family_friendly", "relaxing" },
                new[] { "Four Points Lagos", "Four Points by Sheraton", "Four Points Oniru", "Four Points Victoria Island", "Sheraton Four Points Lagos" }, "Exterior",
                Desc(
                    "Four Points by Sheraton Lagos is a Marriott hotel with 235 rooms and suites in the Oniru Chieftaincy Estate, between Victoria Island and Lekki. Cilantro Signature, an Indian restaurant from the Cilantro group, is inside the hotel. Self-parking is free, and breakfast isn't included in every rate.\n\nWhat to Do: Use it as a mid-point base between the Victoria Island venues and the Lekki beaches.",
                    "Its position at Oniru puts both Victoria Island and Lekki Phase 1 within a short ride outside rush hour.",
                    "Address: Plot 9/10, Block 2, Oniru Chieftaincy Estate, Victoria Island.\n\n" + RideHailing,
                    "Rates: We couldn't find a published 2026 rate. Check marriott.com; as a rough guide, budget US$150-$250 a night for a room in December.\n\nCheck-in and Out: 3pm and 12pm. No pets.",
                    "Breakfast: Check whether your rate includes it.\n\n" + FestiveCrowds,
                    "Room: roughly US$150-$250 a night (estimate, not a published rate).\nBreakfast: may be extra.",
                    new[]
                    {
                        "Cilantro Lagos: Cilantro Signature is in the hotel.",
                        "SOL Beach by BoxMall: The Elegushi beach clubs are a short ride east.",
                        "Kriss Kross Skating Rink: Roller skating at the Federal Palace Hotel."
                    },
                    "Any time; book early for late December.",
                    "Medium (5/10).",
                    "Rating: 7/10. Lifts and step-free public areas; ask about accessible rooms.",
                    "A base for 2 nights or more.")),

            // shoregatehotels.com; northstarmeetingsgroup.com (76 rooms, 4-star). No published rate.
            new(ShoregateName, 6.5815, 3.3570, 60m, "Car", 1,
                new[] { "food_experience" },
                new[] { "relaxing", "couple_friendly", "family_friendly" },
                new[] { "Shoregate Hotel", "Shoregate Hotels Ikeja", "Shoregate Hotel GRA", "Shoregate Lagos" }, "Exterior",
                Desc(
                    "Shoregate Hotels is a four-star hotel with 76 rooms on Joel Ogunnaike Street in GRA Ikeja, a few minutes from Lagos's domestic and international airports. It has an outdoor pool, a rooftop with city views, a gym and a 24-hour restaurant and bar, and breakfast and Wi-Fi are free.\n\nWhat to Do: Stay here if your plans are mostly on the mainland, or for an early flight.",
                    "Ikeja GRA has its own restaurant scene, with Ikökö, Fiora Garden, BRÜN Cafe and Shu Garden all within a short ride, so you don't have to cross to the Island every night.",
                    "Address: 29 Joel Ogunnaike Street, GRA Ikeja.\n\nGetting There: The hotel says it's 5-7 minutes from the airports. Victoria Island is 45 minutes to 2 hours away depending on traffic.",
                    "Rates: Not published. Ask reservations for December prices: +234 818 123 4568, WhatsApp +234 808 226 6325 or reservations@shoregatehotels.com.\n\nCheck-in and Out: 1pm and 12pm.\n\nAirport Shuttle: Listings disagree about whether there is one, so ask.",
                    "Distance: Island concerts and beaches mean long rides back in December traffic.",
                    "Room: ask for a quote (we estimate roughly US$100-$150 a night).\nIsland trips: budget for surge-priced rides.",
                    new[]
                    {
                        "Ikökö Restaurant & Bar: Nigerian dining and a speakeasy in Ikeja GRA.",
                        "Fiora Garden: A garden restaurant and lounge on Sasegbon Street.",
                        "Kalakuta Republic Museum: Fela's former home, also on the mainland."
                    },
                    "Any time.",
                    "Low to medium (4/10).",
                    "Rating: 6/10. Lift; ask about accessible rooms.",
                    "A base for 2 nights or more.")),

            // trip.com and Expedia listings (3 Grace Anjous Drive; 24 rooms; from about US$155). No official site;
            // Expedia also lists "MISAN HOTEL" separately, possibly a duplicate.
            new(MisanName, 6.4430, 3.4765, 78m, "Car", 2,
                new[] { "food_experience" },
                new[] { "budget_friendly", "relaxing", "couple_friendly" },
                new[] { "Misan Hotel", "MISAN HOTEL", "Misan Hotel Lekki Phase 1", "Misan Lekki" }, "Exterior",
                Desc(
                    "Misan Hotel is a three-star hotel with 24 rooms on Grace Anjous Drive in Lekki Phase 1. It has an outdoor pool and a restaurant, the rooms have kitchenettes, and breakfast and secure parking are free. Guests rated it between 8.1 and 9.5 on booking sites in 2025 and 2026.\n\nWhat to Do: Use it as an affordable Lekki base for the beach clubs and brunch spots.",
                    "The Brunch Bar Lagos is on the same street, and the Elegushi beach clubs are a short ride away.",
                    "Address: 3 Grace Anjous Drive, Lekki Phase 1.\n\n" + RideHailing,
                    "Rates: Booking sites showed an average of about US$155 a night. Book through a booking site; we found no official website.\n\nBreakfast: Free, 6:30am to 11am.",
                    "Listings: Booking sites show two separate Misan Hotel listings in Lekki. Check the address before you pay.\n\n" + ScamWarning,
                    "Room: about US$155 a night (booking-site average).\nRides to Victoria Island: surge pricing in December.",
                    new[]
                    {
                        "The Brunch Bar Lagos: All-day brunch on the same street.",
                        "Mamatcha: Matcha and pizza nearby on Fola Osibo Street.",
                        "Wave Beach Lagos: The Elegushi beach clubs are a short ride away."
                    },
                    "Any time.",
                    "Low (3/10).",
                    "Rating: 5/10. Ask about ground-floor rooms.",
                    "A base for 2 nights or more.")),

            // travelocity.com / wotif.com listing (6 dome units, from US$202, Oct 2026); lufasi.org (park hours).
            new(LufasiName, 6.4700, 3.6600, 101m, "Car", 1,
                new[] { "nature_outdoor" },
                new[] { "nature", "relaxing", "couple_friendly", "hidden_gem", "photography" },
                new[] { "Lufasi Lodge", "Lufasi Lodges Lekki", "Lufasi glamping", "Lufasi domes", "Lufasi Nature Park lodges" }, "Exterior",
                Desc(
                    "Lufasi Lodges has six air-conditioned dome tents off the Lekki-Epe Expressway, about a minute's walk from Lufasi Nature Park, a 20-hectare forest park. Breakfast and parking are free and there's a terrace. Listings disagree about whether there's a pool or spa.\n\nWhat to Do: Stay a night under a dome and walk the nature park in the morning.",
                    "It's the closest thing to glamping near the city, on the road out to the Ibeju-Lekki beaches. The nature park's own website doesn't mention the lodges, so treat them as a separate business.",
                    "Address: Lekki-Epe Expressway, next to Lufasi Nature Park (Majek 1st Gate, KM 41).\n\nGetting There: By car or ride-hailing; allow 45 minutes to 1.5 hours from Lekki Phase 1.",
                    "Rates: From about US$202 a night for two adults including taxes (booking site, October 2026).\n\nPark Hours: Monday to Saturday 9am to 6pm, Sunday 12pm to 6pm.\n\nBooking: Through booking sites only; we found no official site.",
                    "Mosquitoes: Bring repellent.\n\nFacilities: Confirm what's included before you book, since listings differ.",
                    "Dome for two: from about US$202 a night.\nPark entry: separate.\nTransport: car or ride-hailing each way.",
                    new[]
                    {
                        "Jara Beach Resort: Beach day passes further east.",
                        "Lobster Beach Resort: Beachfront lofts at Museyo.",
                        "Lekki Conservation Centre: The canopy walk on the way back into town."
                    },
                    "Any time; mornings in the park are coolest.",
                    "Low (2/10).",
                    "Rating: 3/10. Uneven paths around the tents.",
                    "1 night.")),

            // threads.com @instablog9ja post (~Mar 2026: ₦60,000-₦100,000 a night; booking); skiboh.com (Lustro Lagos).
            new(YankeeName, 6.5100, 3.3800, 27m, "Car", 2,
                new[] { "neighborhood_district" },
                new[] { "budget_friendly", "solo_friendly", "couple_friendly" },
                new[] { "Yankee", "Yankee Lustro", "Yankee by Lustro Yaba", "Lustro Lagos", "Lustro Yaba" }, "Interior",
                Desc(
                    "Yankee by Lustro is a short-stay studio apartment on Adebiyi Street, off University Road in Onike, Yaba. It belongs to the Lustro Lagos brand, which runs a hotel, restaurant and lounge nearby in Yaba and Akoka with a party night every Friday.\n\nWhat to Do: Stay here for a cheaper mainland base, close to the University of Lagos area, Mila Kitchen and BFF Lagos.",
                    "Yaba is the mainland's student and tech district. It costs less than the Island and has its own food and nightlife, though concerts and beaches on the Island are a long ride away.",
                    "Address: 6 Adebiyi Street, off University Road, Onike, Yaba.\n\n" + RideHailing,
                    "Rates: ₦60,000-₦100,000 a night (about US$40-$67), from a March 2026 post.\n\nBooking: Instagram DM to @yankee.by.lustro or WhatsApp 0703 262 8361.",
                    "Payment: Confirm the booking in writing before you pay, and avoid paying into personal accounts.\n\nDistance: Rides to the Island beaches and concerts take a long time in December.",
                    "Studio: ₦60,000-₦100,000 a night.\nRides to the Island: budget ₦15,000-₦30,000 each way at December peak times.",
                    new[]
                    {
                        "Mila Kitchen & Cocktail Bar: Dinner and gelato in Akoka.",
                        "BFF Lagos (Bar Food & Friends): Platters and karaoke at Jibowu.",
                        "Ofada Boy: Ofada rice in Surulere."
                    },
                    "Any time.",
                    "Low (2/10).",
                    "Rating: 4/10. Ask about stairs.",
                    "A base for 2 nights or more.")),

            // ═══ Nightlife ═══

            // zazalagos.com/contact-us (address, hours, booking); awelagos.com.ng (25+); note.com/africanist Jul 2026
            // (dinner-show entry); thesun.ng Nov 2025.
            new(ZazaName, 6.4330, 3.4300, 40m, "Car", 2,
                new[] { "entertainment_nightlife", "food_experience" },
                new[] { "nightlife", "best_at_night", "music", "social", "premium" },
                new[] { "Zaza", "Zaza Lagos", "ZAZA Victoria Island", "Zaza Restaurant Lagos", "Zaza Lounge" }, "Interior",
                Desc(
                    "ZAZA Lagos is a restaurant and lounge in Victoria Island where dinner comes with a theatrical show, and the room turns into a club later on. The decor is bright and arty, with plants, colour-changing lights and a multicoloured horse statue in the dining room.\n\nWhat to Do: Book the dinner show, then stay on for the DJ.",
                    "It's busy most nights with a young crowd, and it was on The Sun's list of top Lagos clubs for the 2025 festive season.",
                    "Address: 19 Agoro Odiyan Street, Victoria Island.\n\n" + RideHailing,
                    "Entry: Reservation only, and guests must be 25 or over. A July 2026 article put the dinner-show entry at ₦15,000-₦25,000 per person, or ₦30,000-₦50,000 and up with a bottle.\n\nHours: The official site says Tuesday to Sunday, 10pm till dawn.\n\nBooking: Instagram DM to @zazalagos, call +234 817 945 9734, or email info@zazalagos.com.",
                    "Age Limit: 25 and over; bring ID.\n\n" + ClubTables,
                    "Dinner-show entry: ₦15,000-₦25,000.\nWith a bottle: from ₦30,000-₦50,000.\nRide home: book it before you go in.",
                    new[]
                    {
                        "Boho Lagos: A speakeasy-style club on Akin Adesola Street.",
                        "OCTO Lagos: A speakeasy cocktail lounge on Musa Yar'Adua Street.",
                        "Jay's Diner: Late-night food in Ikoyi."
                    },
                    "From about 10pm.",
                    "High (8/10).",
                    "Rating: 4/10. Ask about steps when you book.",
                    "An evening.")),

            // boholagos.com; trippin.world (phone); thesun.ng Nov 2025; france24.com Dec 2025.
            new(BohoName, 6.4310, 3.4230, 30m, "Car", 2,
                new[] { "entertainment_nightlife" },
                new[] { "nightlife", "best_at_night", "music", "social", "group_friendly" },
                new[] { "Boho", "Boho Lagos Club", "Boho Nightclub", "Boho Victoria Island", "Boho Akin Adesola" }, "Interior",
                Desc(
                    "Boho Lagos is a nightclub on Akin Adesola Street in Victoria Island that bills itself as Nigeria's first speakeasy club. It mixes nightlife with fashion and art, with runway-style moments, and draws a young, creative crowd.\n\nWhat to Do: Go late; the room fills up after 1am.",
                    "It was one of the newest hotspots of Detty December 2025, and France 24 filmed at its door for a report on the season. Adekunle Gold is quoted on its listing.",
                    "Address: 14B Akin Adesola Street, Victoria Island.\n\n" + RideHailing,
                    "Hours: Not published; the best time is 1am to 3am.\n\nBooking: Through boholagos.com or +234 701 641 1488.",
                    ClubTables + "\n\nDoor: Dress up. Lagos clubs commonly turn away sportswear and slippers.",
                    "Entry and drinks: prices not published.\nTables: minimum spend quoted on request.",
                    new[]
                    {
                        "ZAZA Lagos: A dinner show before you go.",
                        "Cafeteria Nigeria: Brunch the next day on the same street.",
                        "Jay's Diner: Late-night food in Ikoyi."
                    },
                    "1am to 3am.",
                    "High (8/10).",
                    "Rating: 3/10. Expect stairs and tight spaces.",
                    "A night.")),

            // octolagos.com (hours, booking); businessday.ng and guardian.ng (opening Apr 2026); oazis.app (Octo Friday).
            new(OctoName, 6.4292, 3.4282, 40m, "Car", 2,
                new[] { "entertainment_nightlife" },
                new[] { "nightlife", "best_at_night", "music", "couple_friendly", "premium" },
                new[] { "Octo", "Octo Lagos", "OCTO Victoria Island", "Octo speakeasy", "Octo Nomaada", "Octo Friday" }, "Interior",
                Desc(
                    "OCTO is a speakeasy cocktail lounge inside the Nómaada Lagos restaurant building on Musa Yar'Adua Street in Victoria Island. It opened in April 2026, run by Backyard Hospitality Group, the team behind Nómaada. Inside there are velvet booths and VIP lounges, and it offers bottle service.\n\nWhat to Do: Have cocktails after dinner, or go on a Friday for the 'Octo Friday' nights.",
                    "It's one of the newer places for a smarter night out, more cocktail bar than dance floor.",
                    "Address: 4b Musa Yar'Adua Street, Victoria Island (inside Nómaada).\n\n" + RideHailing,
                    "Hours: 7pm to 3am, with reservations Tuesday to Sunday.\n\nBooking: The form on octolagos.com, reservations@octolagos.com or WhatsApp +234 909 822 2444.",
                    ClubTables,
                    "Cocktails and bottles: prices not published.\nVIP lounges: minimum spend on request.",
                    new[]
                    {
                        "SLoW Lagos: Dinner two doors down on Musa Yar'Adua Street.",
                        "Cilantro Lagos: Indian food on the same street.",
                        "ZAZA Lagos: A dinner show nearby."
                    },
                    "From about 9pm; Fridays are busiest.",
                    "Medium to high (7/10).",
                    "Rating: 4/10. Ask about access when you book.",
                    "An evening.")),

            // thelibrarylagos.com (booking via search snippet); zikoko.com May 2025; sabiabuja.com (hours);
            // dineazi.com (₦40,000-₦60,000; prices conflict between sources).
            new(LibraryName, 6.4275, 3.4250, 45m, "Car", 2,
                new[] { "entertainment_nightlife", "food_experience" },
                new[] { "nightlife", "best_at_night", "music", "couple_friendly", "premium" },
                new[] { "The Library", "Library Lagos", "The Library Victoria Island", "The Library dinner show", "Library club Lagos" }, "Interior",
                Desc(
                    "The Library Lagos is a dinner-and-show club on Adetokunbo Ademola Street in Victoria Island, decorated like an old library, with book-lined walls and dark wood. Live performers put on choreographed shows during dinner, and an afterparty follows. The menu has sushi, steaks cooked over an open fire, tomahawk and a sharing platter.\n\nWhat to Do: Book dinner and the show, and stay for the afterparty.",
                    "It draws an older, corporate crowd compared with the younger clubs nearby.",
                    "Address: 82 Adetokunbo Ademola Street, Victoria Island (one listing says No. 80).\n\n" + RideHailing,
                    "Hours: Wednesday to Sunday, 8pm to 3am; closed Monday and Tuesday.\n\nPrices: Sources disagree. One listing gives ₦40,000-₦60,000 per person and another says the lounge starts from ₦100,000.\n\nBooking: thelibrarylagos.com, +234 903 943 0832 or reservations@thelibrarylagos.com.",
                    ClubTables,
                    "Dinner and show: roughly ₦40,000-₦100,000 per person (sources differ).\nDrinks: extra.",
                    new[]
                    {
                        "Túraká Rooftop, EbonyLife Place: Sunset drinks before dinner.",
                        "Eko Hotels & Suites: On the same street.",
                        "VANITI Lagos: A late club on Adeola Odeku Street."
                    },
                    "From 8pm; the show runs during dinner.",
                    "Medium to high (7/10).",
                    "Rating: 4/10. Ask about access when you book.",
                    "An evening.")),

            // wanderlog.com (reviews, approximate hours); theplazzaaguide.com (membership; unverified fee).
            new(MakoName, 6.4490, 3.4240, 50m, "Car", 1,
                new[] { "entertainment_nightlife", "food_experience" },
                new[] { "nightlife", "music", "social", "premium", "best_evening" },
                new[] { "Mako", "Mako Ikoyi", "Mako Lagos Club", "Mako Ademola Street" }, "Exterior",
                Desc(
                    "Mako is a waterside lounge and restaurant on Ademola Street in Ikoyi, looking across the lagoon to Victoria Island. It has outdoor seating and a resident DJ who plays house music. Reviewers often name its pizza as the best in town and mention the Salami Picante.\n\nWhat to Do: Start the night here with pizza and drinks by the water before heading on.",
                    "Many people use it as the first stop of the night. Reviews describe it as members-only with the gate often locked, so ask about entry before you go.",
                    "Address: 36 Ademola Street, Ikoyi.\n\n" + RideHailing,
                    "Entry: Reviews describe Mako as membership-based. Ask whether non-members can book in December.\n\nHours (approximate): Wednesday from midday to about 1am; Thursday to Sunday from midday until 3am or 4am; closed Monday and Tuesday.\n\nPrices: Not published; reviewers call them premium.",
                    "Entry: You may not get in without a member or a booking.\n\nTraffic: A December 2025 review warned of heavy traffic outside on busy nights.",
                    "Food and drinks: premium prices, not published.\nMembership: not published.",
                    new[]
                    {
                        "Jay's Diner: Late-night food in Falomo, Ikoyi.",
                        "Brisk Lagos: Brunch the next day in Falomo.",
                        "Milk and Honey Lagos: Pastries on Macpherson Avenue."
                    },
                    "Evening, from sunset.",
                    "Medium (6/10).",
                    "Rating: 5/10. Mostly outdoor seating; ask about access.",
                    "An evening.")),

            // sabiabuja.com (address, phone); nairametrics.com 2025-08-04 (sealed by LASTMA); thisdaylive.com 2026-04-20
            // (drink-quality statement, so operating); thesun.ng Nov 2025.
            new(VanitiName, 6.4300, 3.4190, 45m, "Car", 2,
                new[] { "entertainment_nightlife" },
                new[] { "nightlife", "best_at_night", "music", "social", "premium" },
                new[] { "Vaniti", "Vaniti Lagos", "Vaniti Club House", "VANITI Victoria Island", "Vaniti Adeola Odeku" }, "Interior",
                Desc(
                    "VANITI Lagos is a nightclub on Adeola Odeku Street in Victoria Island, opened in September 2023 by Uyi Ogbebor of HWP Group, who also runs Hustle & Bustle and Moscow Underground. During the festive months it books celebrity performances almost every other night, and Patoranking, Duncan Mighty and Mr P played its third-anniversary show.\n\nWhat to Do: Check its Instagram for who's performing, and book a table for that night.",
                    "It's one of the big-name clubs of the Lagos festive season, known for live performances more than DJ nights.",
                    "Address: 17 Adeola Odeku Street, Victoria Island.\n\n" + RideHailing,
                    "Prices: Not officially published. A 2026 guide gave ₦10,000-₦50,000 and called entry pricey; tables cost far more.\n\nHours: Not published; the best time is 1am to 4am.\n\nBooking: +234 916 490 9000 or Instagram @vanitilagos.",
                    "Check It's Open: The Lagos traffic authority sealed the club in August 2025 over illegal parking. It appears to have reopened, but we found no formal notice, so confirm before you go.\n\n" + ClubTables,
                    "Entry and drinks: roughly ₦10,000-₦50,000.\nTables: minimum spend on request.",
                    new[]
                    {
                        "The Library Lagos: A dinner show earlier in the evening.",
                        "Boho Lagos: Another late club nearby.",
                        "Jay's Diner: Late-night food in Ikoyi."
                    },
                    "1am to 4am.",
                    "High (9/10) on show nights.",
                    "Rating: 3/10. Crowded and dark late at night.",
                    "A night.")),

            // dineazi.com/restaurant/the-guestlist (hours); vanguardngr.com Dec 2025; sabiabuja.com (Mr Panther).
            new(GuestListName, 6.4250, 3.4270, 40m, "Car", 2,
                new[] { "entertainment_nightlife" },
                new[] { "nightlife", "best_at_night", "music", "social" },
                new[] { "Guestlist", "Guestlist Lagos", "The GuestList", "The Guest List Lagos", "Guestlist Mr Panther" }, "Interior",
                Desc(
                    "The GuestList is an unmarked, invite-only after-hours club upstairs from the Mr Panther restaurant, in the building that houses The Avenue Suites hotel on Tiamiyu Savage Street, Victoria Island. It opened in December 2025, with a red-lit room and dancers. It's open from 1am to 6am.\n\nWhat to Do: Have dinner and a party downstairs at Mr Panther, then go up after 1am if you're on the list.",
                    "During Detty December 2025, Vanguard reported crowds moving up from Mr Panther to The GuestList at about 2am. It's a separate business from 'The Guestlist Party' event brand.",
                    "Address: 1390 Tiamiyu Savage Street, Victoria Island, upstairs from Mr Panther.\n\n" + RideHailing,
                    "Entry: By invitation or guest list; we found no public booking method. Mr Panther downstairs (@mr.pantherlagos) serves dinner from 8pm to 11pm and holds a party from 11:30pm to 4am, closed Mondays.\n\nHours: 1am to 6am.",
                    "Entry: Without an invitation you may not get in.\n\nGetting Home: Arrange a ride before 6am closing; drivers are scarce at dawn.",
                    "Prices: not published.\nMr Panther dinner: extra.",
                    new[]
                    {
                        "Terra Kulture: A show earlier in the evening on the same street.",
                        "ZAZA Lagos: A dinner show nearby.",
                        "Jay's Diner: Breakfast-time food in Ikoyi."
                    },
                    "After 1am.",
                    "High (8/10).",
                    "Rating: 3/10. Upstairs room.",
                    "A late night.")),

            // foodieinlagos.com/jays-diner-review (2022 prices and hours); pulse.ng Oct 2025.
            new(JaysName, 6.4480, 3.4300, 15m, "Car", 2,
                new[] { "food_experience" },
                new[] { "food_focused", "best_at_night", "local_favorite", "group_friendly", "budget_friendly" },
                new[] { "Jays Diner", "Jay's Diner Lagos", "Jay's Diner Ikoyi", "Jays Diner Falomo", "Jay's Diner Falomo" }, "Interior",
                Desc(
                    "Jay's Diner is a late-night American-style diner at Falomo Square in Ikoyi, serving wings, burgers, hot dogs, pasta, sandwiches and breakfast plates. The creamy asun pasta is the dish people ask for late at night.\n\nWhat to Do: Eat here after the club, before you head home.",
                    "Pulse listed it in October 2025 among Lagos's late-night food spots, as a quieter choice away from the club crowds.",
                    "Address: Falomo Square (Falomo Shopping Centre), Ikoyi.\n\n" + RideHailing,
                    "Hours: A 2022 review gave 6pm to 5am daily, and some guides say it's open 24 hours. Check before you go.\n\nPrices: The latest prices we found are from 2022 (pasta ₦4,500, eight wings ₦4,000) and are higher now.\n\nOrdering: Walk in, or order on delivery apps.",
                    "Hours: They may have changed since 2022; call or check delivery apps first.",
                    "A meal: budget roughly ₦10,000-₦25,000 per person (estimate).",
                    new[]
                    {
                        "Mako Lagos: A waterside lounge nearby in Ikoyi.",
                        "Brisk Lagos: Brunch in Falomo Square Mall.",
                        "VANITI Lagos: A late club in Victoria Island."
                    },
                    "After midnight.",
                    "Medium (5/10).",
                    "Rating: 5/10. Shopping-centre access.",
                    "An hour.")),

            // ═══ Restaurants and dinner ═══

            // slowlagos.com (address, hours, booking, 21+ bar); eatdrinklagos.com (older review; dishes).
            new(SlowName, 6.4290, 3.4285, 25m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "romantic", "couple_friendly", "photography", "best_evening" },
                new[] { "SLoW", "Slow", "Slow Lagos", "Slow Restaurant Lagos", "SLoW at Temple Muse", "Slow Victoria Island" }, "Interior",
                Desc(
                    "SLoW is a tropical brasserie at Temple Muse on Musa Yar'Adua Street, Victoria Island. Its menu draws on Latin American, Central American and West African cooking, and many of the herbs and vegetables come from a hydroponic farm on site. The room is full of plants. Dishes people order include charred seabream, lamb chops, brisket tacos and the 'SLoW chicken', and the cocktail list leans on gin and tonics.\n\nWhat to Do: Book a long dinner, or come for a weekend lunch.",
                    "It's a favourite for date nights and birthday dinners, and a 2026 guide put the bill at roughly ₦15,000-₦30,000 per person.",
                    "Address: 2 Musa Yar'Adua Street, Victoria Island (at Temple Muse).\n\n" + RideHailing,
                    "Hours: Monday to Friday 8am to midnight; Saturday and Sunday 10am to midnight.\n\nBooking: Walk-ins are welcome, but book ahead. Call or WhatsApp +234 901 666 6660 from 10am. Set menus are available for groups.\n\nAge: Bar seating is for over-21s.",
                    "December: Book weekend dinners well ahead.",
                    "Dinner: roughly ₦15,000-₦30,000 per person (2026 guide), more with cocktails.",
                    new[]
                    {
                        "OCTO Lagos: Cocktails after dinner, a few doors along.",
                        "Cilantro Lagos: Indian food on the same street.",
                        "Terra Kulture: A show a short ride away."
                    },
                    "Dinner from about 7pm.",
                    "Medium (6/10).",
                    "Rating: 6/10. Ground-level dining room.",
                    "2 hours.")),

            // legit.ng 2025-07-16 (menu prices, hours, booking); marriott.com dining page.
            new(WakameName, 6.5795, 3.3575, 50m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "romantic", "couple_friendly", "premium" },
                new[] { "Wakame", "Wakame Lagos", "Wakame Ikeja", "Wakame Marriott", "Wakame Asian Kitchen & Lounge", "Wakame Asian Kitchen and Grill" }, "Interior",
                Desc(
                    "Wakame Asian Kitchen & Grill is a pan-Asian restaurant on the first floor of the Lagos Marriott Hotel in Ikeja GRA, serving Chinese, Japanese, Thai and North Indian food. It opened in December 2021. Chef Bishnu's biryani is the dish it's known for, along with sushi, dim sum and a flamed lobster with ata rodo sauce.\n\nWhat to Do: Book a dinner for two on the mainland.",
                    "It's one of the smarter restaurants on the mainland. There's no branch in Victoria Island, so plan it for a night you're staying in Ikeja.",
                    "Address: First floor, Lagos Marriott Hotel Ikeja, 122 Joel Ogunnaike Street, GRA Ikeja.\n\n" + RideHailing,
                    "Prices (July 2025): Biryani ₦24,000-₦33,000, butter chicken ₦21,000, flamed lobster ₦52,000, Angus sirloin ₦46,000, most cocktails ₦15,500 and beer ₦7,000. Dinner for two with drinks is likely to be ₦100,000 or more.\n\nHours: Wednesday to Sunday, lunch 12pm-4pm and dinner 6pm-10:30pm.\n\nBooking: Eat2Eat, +234 707 469 3295 or LOSLG.Wakame@marriott.com.",
                    "Closed: Monday and Tuesday.",
                    "Dinner for two with drinks: about ₦100,000+.",
                    new[]
                    {
                        "Shoregate Hotels: A place to stay nearby in GRA Ikeja.",
                        "Ikökö Restaurant & Bar: A Nigerian restaurant and speakeasy close by.",
                        "Yoko Lagos: West African fine dining on the same street."
                    },
                    "Dinner, Wednesday to Sunday.",
                    "Medium (5/10).",
                    "Rating: 7/10. Hotel lifts.",
                    "2 hours.")),

            // yokolagos.com and yokolagos.com/menu.html (address, hours, booking). The address is the one Yellow Chilli
            // lists for its Ikeja branch, so Yoko may have replaced it.
            new(YokoName, 6.5810, 3.3580, 35m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "couple_friendly", "best_evening", "local_favorite" },
                new[] { "Yoko", "Yoko Lagos", "Yoko Ikeja", "Yoko restaurant", "Yoko GRA" }, "Interior",
                Desc(
                    "Yoko Lagos is a restaurant on Joel Ogunnaike Street, Ikeja GRA, that serves West African street food as fine dining. The menu sections have names such as 'Suya, King of the Streets', 'Dey Your Lane' for small plates and 'Enter Main Road' for mains, and shisha is served.\n\nWhat to Do: Book a mainland dinner and order across the suya and small-plates sections.",
                    "Reviews are mixed: one visitor liked the upscale lounge feel but found the music loud.",
                    "Address: 35 Joel Ogunnaike Street, Ikeja GRA.\n\n" + RideHailing,
                    "Hours: Daily, 1pm to midnight.\n\nBooking: The form on yokolagos.com (lunch 12pm-2:30pm, dinner 6pm-9pm), +234 803 410 6728 or info@yokolagos.com.\n\nPrices: Not published online; VAT is added.",
                    "Noise: It can be loud later in the evening; ask for a quieter table.",
                    "Dinner: prices not published; budget roughly ₦30,000-₦60,000 per person (estimate).",
                    new[]
                    {
                        "Wakame Asian Kitchen & Grill: Pan-Asian food at the Marriott on the same street.",
                        "Shoregate Hotels: A place to stay nearby.",
                        "Fiora Garden: Drinks in a garden lounge after dinner."
                    },
                    "Dinner.",
                    "Medium (5/10).",
                    "Rating: 5/10. Ask about access.",
                    "2 hours.")),

            // tiktok.com @ladyleenliving review (~mid-2026: address, prices, hours); ynaija.com 2026-11-04.
            new(MilaName, 6.5180, 3.3880, 30m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "couple_friendly", "photography", "hidden_gem" },
                new[] { "Mila Kitchen", "Mila Lagos", "Mila Kitchen Lagos", "Mila Akoka", "Mila Yaba", "Mila Kitchen and Cocktail Bar" }, "Interior",
                Desc(
                    "Mila Kitchen & Cocktail Bar is a new upmarket restaurant in Akoka, Yaba, on the mainland. It serves brunch and dinner, has a cocktail list and an in-house gelato bar, and the room has a modern look with soft lighting.\n\nWhat to Do: Come for dinner and finish with gelato.",
                    "YNaija included it in its November 2026 list of new Lagos restaurants. It gives mainland diners an upscale option without crossing to the Island.",
                    "Address: 38 St Finbarr's College Road, Akoka, Yaba (from a 2026 visitor review).\n\n" + RideHailing,
                    "Prices (2026 review): Prawn tempura ₦11,500, ram espetada with herbed rice ₦26,000, coconut rice ₦18,000, brownie ₦12,500, cocktails ₦11,000-₦13,000. The reviewer spent about ₦40,000 a head. There's no minimum spend.\n\nHours: 12pm to 9pm (from the same review).\n\nPhotos: Digital cameras carry a fee, and photos are only allowed at your own table.",
                    "Address: Confirm it with the restaurant (Instagram @milalagos_ng) before you set off; some online listings give a wrong Island address.",
                    "Dinner: about ₦40,000 per person.\nCamera fee: extra if you bring a digital camera.",
                    new[]
                    {
                        "Yankee by Lustro: A budget studio stay nearby in Yaba.",
                        "BFF Lagos (Bar Food & Friends): Platters and karaoke at Jibowu.",
                        "Ofada Boy: Ofada rice in Surulere."
                    },
                    "Lunch or early dinner.",
                    "Low to medium (4/10).",
                    "Rating: 5/10. Ask about access.",
                    "2 hours.")),

            // cilantrorestaurants.com (branches, hours, booking, December promos); legit.ng Aug 2025; eatdrinklagos.com 2023;
            // restaurantguru (Cilantro Signature ₦30,000-₦40,000).
            new(CilantroName, 6.4295, 3.4290, 25m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "family_friendly", "group_friendly", "couple_friendly" },
                new[] { "Cilantro", "Cilantro Restaurant", "Cilantro Victoria Island", "Cilantro Ikeja", "Cilantro Signature", "Cilantro Musa Yar'Adua" }, "Interior",
                Desc(
                    "Cilantro is a Lagos restaurant group serving mainly Indian food, with some Chinese and continental dishes. The branches include Victoria Island (7 Musa Yar'Adua Street, opened in 2021, with outdoor seating), Ikeja (26 Isaac John Street, opened in 2023) and Cilantro Signature inside Four Points by Sheraton in Oniru. Butter chicken, garlic naan, lamb biryani, Goan fish curry and Schezwan fried rice are among the dishes people order.\n\nWhat to Do: Book a relaxed dinner; it suits families and groups.",
                    "The Ikeja branch is a little cheaper than Victoria Island and is often recommended for its chicken biryani.",
                    "Address: 7 Musa Yar'Adua Street, Victoria Island; 26 Isaac John Street, GRA Ikeja; Cilantro Signature at Four Points by Sheraton, Oniru.\n\n" + RideHailing,
                    "Prices: Dishes range from about ₦2,000 to ₦85,000 (2025), and Cilantro Signature averages roughly ₦30,000-₦40,000 per person. A 5% service charge and taxes are added.\n\nHours: 11am to 11:30pm daily.\n\nBooking: cilantrorestaurants.com/reservations or +234 908 100 0100.\n\nDecember: The brand listed 'Naan & Suya Tuesdays' at Victoria Island for December 2026.",
                    "Bill: Service charge and taxes are added.",
                    "Dinner: roughly ₦20,000-₦40,000 per person.\nService charge: 5% plus taxes.",
                    new[]
                    {
                        "SLoW Lagos: On the same street in Victoria Island.",
                        "OCTO Lagos: Cocktails nearby.",
                        "Four Points by Sheraton Lagos: Home of Cilantro Signature."
                    },
                    "Lunch or dinner.",
                    "Medium (5/10).",
                    "Rating: 6/10. Varies by branch.",
                    "1.5-2 hours.")),

            // yellowchilling.com/about.html (branches, hours, booking); legit.ng Aug 2025 (₦3,800-₦20,000 per dish);
            // en.wikipedia.org/wiki/Yellow_Chilli_Restaurant.
            new(YellowChilliName, 6.4275, 3.4235, 15m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "local_favorite", "family_friendly", "group_friendly" },
                new[] { "Yellow Chilli", "The Yellow Chilli", "Yellow Chilli Lagos", "Yellow Chilli Restaurant & Bar", "Yellow Chilli VI", "Yellow Chilli Oju Olobun" }, "Interior",
                Desc(
                    "Yellow Chilli is a Nigerian and continental restaurant founded by the chef Fregz. The Victoria Island branch is on two floors, with a lounge and a private dining room. Jollof Fiesta, seafood okra, pounded yam and the soups are what people order.\n\nWhat to Do: Book a family dinner of Nigerian classics.",
                    "It's a long-running place to take visitors for Nigerian food in a sit-down restaurant, and prices are moderate for Victoria Island.",
                    "Address: 27 Oju-Olobun Close, off Bishop Oluwole Street, Victoria Island.\n\n" + RideHailing,
                    "Prices: About ₦3,800-₦20,000 per dish (2025).\n\nHours: 10am to 10pm.\n\nBooking: 0814 113 0890 or 0813 393 4758.\n\nIkeja Branch: Yellow Chilli also lists a branch at 35 Joel Ogunnaike Street, Ikeja, but Yoko Lagos now gives the same address, so call before going there.",
                    "Ikeja: Don't rely on the Ikeja address without calling.",
                    "Dinner: about ₦10,000-₦30,000 per person.",
                    new[]
                    {
                        "Terra Kulture: A show nearby after dinner.",
                        "ORÍKÌ Spa: A massage on Oju Olobun Street.",
                        "Kriss Kross Skating Rink: Roller skating for the children nearby."
                    },
                    "Lunch or dinner.",
                    "Medium (5/10).",
                    "Rating: 5/10. Two floors; ask about the ground floor.",
                    "1.5 hours.")),

            // fioragarden.com (address, hours, phone; a block of injected text on the site was ignored);
            // instagram.com/fiora.garden; dinesurf.com. Often misspelt "Flora Garden".
            new(FioraName, 6.5800, 3.3550, 25m, "Car", 2,
                new[] { "food_experience", "entertainment_nightlife" },
                new[] { "best_evening", "couple_friendly", "social", "photography" },
                new[] { "Flora Garden", "Fiora Garden Lagos", "Fiora Garden Ikeja", "Fiora Garden GRA", "Fiora lounge", "Vault Club GRA" }, "Exterior",
                Desc(
                    "Fiora Garden is an open-air garden restaurant and hookah lounge on Sasegbon Street in Ikeja GRA, inside the Vault Club compound. The menu is continental, with dishes such as beef samosas, seafood rolls, fish burgers, pesto chicken and caramel cheesecake, and cocktails. It doesn't serve brunch.\n\nWhat to Do: Come for an evening dinner and drinks under the lights.",
                    "It's often written as 'Flora Garden' online, but the name is Fiora. BRÜN Cafe is in the same compound, so you can do brunch and an evening here in one day.",
                    "Address: 9 Sasegbon Street, Ikeja GRA (Vault Club GRA).\n\n" + RideHailing,
                    "Hours: Daily, 1pm to 1am.\n\nBooking: Phone or WhatsApp +234 903 000 4080, or Reisty.\n\nPrices: Not published; one listing estimated ₦25,000-₦35,000 per person, which we couldn't confirm.",
                    "Weather: It's mostly outdoors; December is dry, but take a light layer for late evenings.",
                    "Dinner and drinks: roughly ₦25,000-₦35,000 per person (unconfirmed).\nHookah: extra.",
                    new[]
                    {
                        "BRÜN Cafe: Coffee and pastries in the same compound.",
                        "Shu Garden Chinese Restaurant: Sichuan food nearby.",
                        "Ikökö Restaurant & Bar: Nigerian dining and a speakeasy close by."
                    },
                    "Evening.",
                    "Medium (5/10).",
                    "Rating: 5/10. Garden paths.",
                    "2-3 hours.")),

            // wanderlog.com (hours, reviews); mynextable.com (₦15,000-₦25,000); tripadvisor.com.
            new(ShuName, 6.5790, 3.3510, 15m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "family_friendly", "group_friendly", "relaxing" },
                new[] { "Shu Garden", "Shu Gardens", "Shu Garden Ikeja", "Shu Garden Restaurant", "Shu Garden Chinese", "蜀香园" }, "Exterior",
                Desc(
                    "Shu Garden is a Sichuan Chinese restaurant in Ikeja GRA with indoor and outdoor seating beside a pool. The menu has dumplings, noodles, hot and sour soup and tiger prawns, and reviewers mention complimentary popcorn and fruit.\n\nWhat to Do: Bring the family or a group for a long Chinese lunch by the pool.",
                    "It's popular with families on the mainland. It's a Chinese restaurant with a garden, not a garden café.",
                    "Address: 5B Ladoke Akintola Road, GRA Ikeja (the best-reviewed branch).\n\n" + RideHailing,
                    "Prices: About ₦15,000-₦25,000 per person. A 17.5% tax is added to food.\n\nHours: 10am to 10pm daily.\n\nBooking: +234 901 836 6666.",
                    "Bill: Tax is added on top of menu prices.\n\nBranches: Other branches are listed in Ikeja and Victoria Island; confirm which one you're booking.",
                    "Meal: ₦15,000-₦25,000 per person, plus 17.5% tax.",
                    new[]
                    {
                        "Fiora Garden: A garden lounge nearby for the evening.",
                        "BRÜN Cafe: Coffee and cake on Sasegbon Street.",
                        "Shoregate Hotels: A place to stay in GRA Ikeja."
                    },
                    "Lunch or early dinner.",
                    "Medium (5/10).",
                    "Rating: 5/10. Poolside paths.",
                    "1.5-2 hours.")),

            // ═══ Brunch and cafés ═══

            // instagram.com/ajojelagos; onijekuje.com guide (Dec 2025: ₦100,000, 50% deposit); dineazi.com; italawa.com.ng;
            // eatdrinklagos.com interview (Feb 2025). Website sub-pages returned 404 on 1 Dec 2026; address conflicts.
            new(AjojeName, 6.4430, 3.4700, 67m, "Car", 2,
                new[] { "food_experience" },
                new[] { "food_focused", "social", "hidden_gem", "solo_friendly" },
                new[] { "ájỌjẹ", "Ajoje Lagos", "Ajoje Social Brunch", "Ajoje supper club", "Kewa's Kitchen" }, "Interior",
                Desc(
                    "Ajoje is a private-dining concept by chef Feyikewa (Kewa) Animashaun. Guests eat family-style at a shared table of up to about 14 people, and the Afro-fusion menu changes. It runs a monthly 'Social Brunch' and a 'Social Dinner', and you can book a seat on your own or hire it for a group. The name is Yoruba and roughly means 'eating together'.\n\nWhat to Do: Book a seat at a Social Brunch and meet the rest of the table.",
                    "It isn't a walk-in brunch spot. Guests talk over shared dishes with question cards on the table, which makes it a good place to go alone.",
                    "Address: Shared with guests when they book. Listings disagree (Lekki Phase 1 or Lagos Island).\n\n" + RideHailing,
                    "Booking: Reservations only, through WhatsApp (+234 812 809 7391). Singles tickets are released monthly, and a 50% payment is due when your seat is confirmed.\n\nBrunch: Arrive 12:30pm-1pm; brunch starts at 1pm, and there's one reservation a day.\n\nPrices: Sources range from ₦40,000 to ₦100,000 per person. A December 2025 guide said ₦100,000.",
                    "December Dates: We couldn't find dates for December 2026; its website booking pages were down on 1 December, and it posts less often than before. Message before planning around it.",
                    "Seat: ₦40,000-₦100,000 per person (sources differ).\nDeposit: 50% on confirmation.",
                    new[]
                    {
                        "Mamatcha: Matcha in Lekki Phase 1.",
                        "The Brunch Bar Lagos: Walk-in brunch in Lekki Phase 1.",
                        "Nike Art Gallery: Art in Lekki after a long lunch."
                    },
                    "Brunch from 1pm on its dates.",
                    "Low (2/10); about 14 seats.",
                    "Rating: unknown. Ask when you book.",
                    "3 hours.")),

            // instagram.com/brun.lagos (hours, phone); ynaija.com 2026-11-04; threads.com visitor post (₦10,000-₦15,000).
            new(BrunName, 6.5801, 3.3549, 8m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "family_friendly", "relaxing", "photography" },
                new[] { "Brun Cafe", "Brun Café", "BRÜN", "Brun Lagos", "BRUN Cafe Ikeja", "Brun Sasegbon" }, "Interior",
                Desc(
                    "BRÜN Cafe is a coffee and bakery shop on Sasegbon Street in Ikeja GRA that opened in about November 2026. It sells pastries, gelato and coffee, has a full brunch menu and a play corner for children.\n\nWhat to Do: Have a slow breakfast and pastries, and bring the children.",
                    "YNaija listed it among the new Lagos restaurants to try in November 2026. It shares a compound with Fiora Garden.",
                    "Address: 9 Sasegbon Street, Ikeja GRA.\n\n" + RideHailing,
                    "Hours: Daily, 8am to 9pm.\n\nPrices: A visitor budgeted ₦10,000-₦15,000 per person; another review mentioned a hot chocolate at ₦6,500 and a butter croissant at ₦6,000, plus 7.5% VAT.\n\nContact: 0707 000 0046 or Instagram @brun.lagos.",
                    "New Opening: Opening months can mean changing hours and menus; check Instagram first.\n\nName: It isn't the same business as Browns Cafe & Restaurant further along the street.",
                    "Breakfast and coffee: about ₦10,000-₦15,000 per person.\nVAT: 7.5% added.",
                    new[]
                    {
                        "Fiora Garden: The garden lounge in the same compound.",
                        "Shu Garden Chinese Restaurant: Lunch nearby.",
                        "Shoregate Hotels: A place to stay in GRA Ikeja."
                    },
                    "Morning.",
                    "Medium (5/10).",
                    "Rating: 6/10. Ground-floor café.",
                    "1-1.5 hours.")),

            // x.com @lagosonabudget post (snippet; ₦7,000-₦15,000); ryzer.substack.com (Aug 2026); thisdaylive.com Nov 2025.
            new(BydName, 6.4315, 3.4232, 7m, "Car", 1,
                new[] { "food_experience" },
                new[] { "budget_friendly", "photography", "quirky", "good_short_visit" },
                new[] { "BYD Cafe", "BYD Café Lagos", "BYD showroom cafe", "BYD Lagos Showroom Cafe", "Atelier BYD" }, "Interior",
                Desc(
                    "BYD Café is a small café corner inside the BYD electric-car showroom on Akin Adesola Street, Victoria Island. It has a coffee machine, a few pastries and a photo set-up. The showroom also runs 'Atelier BYD', a monthly creative showcase that started in November 2025.\n\nWhat to Do: Stop for a coffee and a photo between other plans in Victoria Island.",
                    "It's a quick stop, not a place for a long brunch; one 2026 post called it a cramped corner.",
                    "Address: BYD showroom, Akin Adesola Street, Victoria Island.\n\n" + RideHailing,
                    "Prices: About ₦7,000-₦15,000 per visit (2026 social post).\n\nHours: Reportedly Monday to Saturday, 10am to 5pm; unconfirmed.",
                    "Hours: Unconfirmed; check before you make a special trip.",
                    "Coffee and pastry: about ₦7,000-₦15,000.",
                    new[]
                    {
                        "Cafeteria Nigeria: A full brunch on the same street.",
                        "Boho Lagos: A club on Akin Adesola Street for later.",
                        "Amara By Delis: Pastries and smoothies on Karimu Kotun Street."
                    },
                    "Late morning on a weekday.",
                    "Low (3/10).",
                    "Rating: 6/10. Showroom floor.",
                    "30 minutes.")),

            // instagram.com/istanbulcafegrill.ng; mynextable.com (address, partial hours).
            new(IstanbulName, 6.4450, 3.4680, 20m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "group_friendly", "family_friendly" },
                new[] { "Istanbul Cafe", "Istanbul Café", "Istanbul Cafe and Grill", "Istanbul Cafe Lekki", "Istanbul Cafe & Grill Lekki" }, "Interior",
                Desc(
                    "Istanbul Cafe & Grill is a Turkish café and grill on Onikepo Akande Street in Lekki Phase 1, which calls itself a 'Turkish lifestyle destination café'.\n\nWhat to Do: Come for a Turkish breakfast or a grill lunch with friends.",
                    "Don't mix it up with Istanbul Street Grill at Eagle Mall, also in Lekki Phase 1, which is a different business.",
                    "Address: 21 Onikepo Akande Street, Lekki Phase 1.\n\n" + RideHailing,
                    "Hours: Listed as Monday 9am-10pm and Tuesday 8am-10pm; check other days.\n\nMenu and Booking: Through lnk.bio/istanbulcafegrill, or call 0916 651 4000.\n\nPrices: Not published; one listing describes it as expensive.",
                    "Prices: Ask for the menu before you order.",
                    "Meal: prices not published; budget roughly ₦20,000-₦40,000 per person (estimate).",
                    new[]
                    {
                        "Cafe Verde Lagos: Matcha nearby.",
                        "Mamatcha: Another matcha café in Lekki Phase 1.",
                        "Lekki Arts & Crafts Market: Shopping in Lekki."
                    },
                    "Breakfast or lunch.",
                    "Low to medium (4/10).",
                    "Rating: 5/10. Ask about access.",
                    "1.5 hours.")),

            // threads.com/@brunchbarlagos (hours, phone); dineazi.com; mynextable.com (₦25,000-₦35,000).
            new(BrunchBarName, 6.4432, 3.4762, 20m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "social", "group_friendly", "photography" },
                new[] { "The Brunch Bar", "Brunch Bar Lagos", "Brunch Bar Lekki", "Brunch Bar Grace Anjous", "brunchbarlagos" }, "Interior",
                Desc(
                    "The Brunch Bar Lagos serves breakfast and brunch all day in a bright room on Grace Anjous Drive, Lekki Phase 1. Its own posts promote the oxtail rigatoni, a cold-foam matcha and flavoured milks.\n\nWhat to Do: Come for a late brunch with friends; it's served all day.",
                    "Its all-day menu suits people who wake up late after a night out. Its Threads bio also gives an address in Victoria Island (181b Moshood Olugbani), which could be a second branch or a move.",
                    "Address: 33 Grace Anjous Drive, Lekki Phase 1.\n\n" + RideHailing,
                    "Hours: Monday to Thursday 8am-10pm; Friday to Sunday 8am-11:30pm.\n\nPrices: About ₦25,000-₦35,000 per person.\n\nBooking: RSVP on 0904 067 6038.",
                    "Address: Confirm which branch you're booking.",
                    "Brunch: about ₦25,000-₦35,000 per person.",
                    new[]
                    {
                        "Misan Hotel Lekki: A hotel on the same street.",
                        "Mamatcha: Matcha nearby on Fola Osibo Street.",
                        "KYMA Beach Lagos: An afternoon at the beach club after brunch."
                    },
                    "Late morning, any day.",
                    "Medium (6/10) at weekends.",
                    "Rating: 5/10. Ask about access.",
                    "1.5 hours.")),

            // foodieinlagos.com/amara-by-delis-review (2026-03-31: prices, bill); instagram.com/amara_bydelis.
            new(AmaraName, 6.4300, 3.4220, 33m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "photography", "premium", "relaxing" },
                new[] { "Amara by Delis", "Amara Lagos", "Amara Delis", "Amara Victoria Island", "Amara café" }, "Interior",
                Desc(
                    "Amara By Delis is a pâtisserie and coffee café on Karimu Kotun Street, Victoria Island, with a soft, premium look. It serves coffee, pastries, smoothies, juices, açaí bowls and salads.\n\nWhat to Do: Have a slow coffee and pastry, or a smoothie bowl, before a day in Victoria Island.",
                    "A March 2026 review praised the room and questioned the prices: two people paid about ₦98,000 including tax.",
                    "Address: 1 Karimu Kotun Street, Victoria Island.\n\n" + RideHailing,
                    "Prices (March 2026): Coffee ₦6,500-₦12,500, tropical açaí bowl ₦30,000, mango avocado salad ₦28,500, smoothies ₦12,000-₦15,000 and bottled water ₦2,000.\n\nMenu: Linked from its Instagram, @amara_bydelis.\n\nHours: Not published.",
                    "Bill: It adds up quickly; check prices on the menu first.",
                    "Coffee and a bowl or salad: about ₦35,000-₦50,000 per person.",
                    new[]
                    {
                        "Cafeteria Nigeria: Brunch nearby on Akin Adesola Street.",
                        "BYD Café, Victoria Island: A quick coffee stop on Akin Adesola Street.",
                        "Kayak In Lagos: Kayaking from Victoria Island."
                    },
                    "Morning.",
                    "Medium (5/10).",
                    "Rating: 5/10. Ask about access.",
                    "1 hour.")),

            // instagram.com/cafeverdeng (address, hours); zappie.ai ordering page; jobberman.com listing.
            new(CafeVerdeName, 6.4440, 3.4660, 10m, "Car", 1,
                new[] { "food_experience" },
                new[] { "photography", "relaxing", "solo_friendly", "budget_friendly" },
                new[] { "Cafe Verde", "Café Verde", "Cafe Verde Lekki", "Cafe Verde NG", "cafeverdeng" }, "Interior",
                Desc(
                    "Cafe Verde is a new matcha and coffee café in Lekki Phase 1, described in one guide as an 'aesthetic' café.\n\nWhat to Do: Stop for a matcha in the morning or a coffee break in the afternoon.",
                    "It's one of several matcha cafés that have opened in Lekki, and it's a good spot for photos and a quiet hour.",
                    "Address: Block 111, Plot 1A, Adebisi Ogunniyi Crescent, Lekki Phase 1.\n\n" + RideHailing,
                    "Hours: Monday to Saturday 8am-8pm, Sunday 10am-6pm (another listing says 5pm on Sundays).\n\nOrdering: Online through order.zappie.ai/cafeverde.\n\nPrices: Not published.",
                    "Sundays: It may close at 5pm.",
                    "Matcha or coffee: prices not published; budget roughly ₦8,000-₦15,000 (estimate).",
                    new[]
                    {
                        "Istanbul Cafe & Grill: Turkish food nearby.",
                        "Mamatcha: Another matcha café in Lekki Phase 1.",
                        "Nike Art Gallery: Art in Lekki."
                    },
                    "Morning.",
                    "Low (4/10).",
                    "Rating: 5/10. Ask about access.",
                    "45 minutes.")),

            // sabiabuja.com/art-cafe-lagos (Oct 2024 prices, hours, phone); guardian.ng review; trip.com (Jul 2026).
            new(ArtCafeName, 6.4300, 3.4305, 20m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "art", "relaxing", "couple_friendly" },
                new[] { "Art Cafe", "Art Café", "Art Cafe Lagos VI", "Art Cafe Victoria Island", "Art Café Akin Olugbade" }, "Interior",
                Desc(
                    "Art Cafe is a French-inspired café and bistro on Akin Olugbade Street, Victoria Island, with a patio and art on the walls. It serves breakfast, brunch, lunch and dinner, from the American Brunch and English breakfast to crêpes, fettuccine Alfredo and an English Breakfast Pizza. There's free Wi-Fi.\n\nWhat to Do: Sit on the patio for a long brunch.",
                    "The Guardian's review compared it to a slice of Paris in Lagos. It was still trading in July 2026.",
                    "Address: 282 Akin Olugbade Street, off Idowu Martins, Victoria Island.\n\n" + RideHailing,
                    "Prices (October 2024; likely higher now): American Brunch ₦23,000, English breakfast ₦21,500, Nigeria Breakfast ₦18,000, pancakes ₦11,000, scrambled eggs with smoked salmon ₦26,500.\n\nHours: About 9am or 10am to 11pm daily.\n\nBooking: 0811 888 8887.",
                    "Lekki Branch: An older guide mentions a branch in Palms Mall, Lekki; we couldn't confirm it's open.",
                    "Brunch: about ₦20,000-₦35,000 per person (2024 prices, now higher).",
                    new[]
                    {
                        "NOK by Alara: Lunch on the same street.",
                        "ZAZA Lagos: A dinner show in Victoria Island later.",
                        "Kayak In Lagos: Kayaking on the lagoon."
                    },
                    "Late morning.",
                    "Medium (5/10).",
                    "Rating: 5/10. Patio and ground-floor seating.",
                    "1.5 hours.")),

            // brisklagos.com; instagram.com/brisklagos (latest post 2026-09-29); wanderlog.com; eatdrinklagos.com Dec 2023.
            new(BriskName, 6.4478, 3.4302, 12m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "social", "budget_friendly", "group_friendly" },
                new[] { "Brisk", "Brisk Brunch & Bar", "Brisk Ikoyi", "Brisk Falomo", "Bella by Brisk" }, "Interior",
                Desc(
                    "Brisk is a brunch spot and bar in Falomo Square Mall, Ikoyi. Reviewers name the French toast, pancakes, eggs Benedict and Alfredo pasta, and it runs 'Bella by Brisk', a build-your-own pasta night, on Tuesdays. There's plenty of parking because it's in a mall.\n\nWhat to Do: Come for a casual brunch, or the Tuesday pasta night.",
                    "It's one of the cheaper brunch spots in Ikoyi; one listing gave a minimum spend of ₦15,000-₦18,000.",
                    "Address: Falomo Square Mall, 1 Alfred Rewane Road, Ikoyi.\n\n" + RideHailing,
                    "Hours: 10am to 11pm daily.\n\nPrices: Listings give ₦10,000-₦20,000 per person, with a minimum spend of about ₦15,000-₦18,000.\n\nContact: +234 916 888 8022.",
                    "Check It's Open: Its Instagram hadn't posted since late September 2026 when we checked, so call before you go.",
                    "Brunch: about ₦15,000-₦25,000 per person.",
                    new[]
                    {
                        "Jay's Diner: Also at Falomo Square.",
                        "Mako Lagos: A waterside lounge in Ikoyi for the evening.",
                        "Milk and Honey Lagos: Pastries on Macpherson Avenue."
                    },
                    "Late morning.",
                    "Medium (5/10).",
                    "Rating: 6/10. Mall access.",
                    "1.5 hours.")),

            // reviewit.ng 2025-09-19 (address, dishes); eatdrinklagos.com 2020 (old address and prices);
            // businessday.ng; instagram.com/cafeteria_ng.
            new(CafeteriaName, 6.4312, 3.4229, 20m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "social", "group_friendly" },
                new[] { "Cafeteria", "Cafeteria Lagos", "Cafeteria VI", "Cafeteria Akin Adesola", "cafeteria_ng" }, "Interior",
                Desc(
                    "Cafeteria Nigeria is an American-style brunch café on Akin Adesola Street, Victoria Island, which calls itself the 'home of the best American brunch'. Brunch is served all day: steak Benedict, a crispy chicken burger, strawberry and banana pancakes and chicken and waffles, plus bubble teas and chai.\n\nWhat to Do: Order chicken and waffles and a bubble tea.",
                    "It has been a Victoria Island brunch favourite since at least 2020, when it was at No. 29 on the same street.",
                    "Address: 16 Akin Adesola Street, Victoria Island.\n\n" + RideHailing,
                    "Prices: We couldn't find current prices; 2020 figures (chicken and waffles ₦5,000) are well out of date.\n\nHours: Not reliably published.\n\nDelivery: Available.",
                    "Parking: Tight on the street.\n\nAddress: Older guides give No. 29; it's now listed at No. 16.",
                    "Brunch: prices not published; budget roughly ₦15,000-₦30,000 per person (estimate).",
                    new[]
                    {
                        "Boho Lagos: The club on the same street, for later.",
                        "BYD Café, Victoria Island: A coffee stop on Akin Adesola Street.",
                        "Amara By Delis: Pastries on Karimu Kotun Street."
                    },
                    "Late morning.",
                    "Medium (6/10) at weekends.",
                    "Rating: 5/10. Ask about access.",
                    "1-1.5 hours.")),

            // milkandhoneylagos.com (branches, hours, contact); onijekuje.com (Dec 2025: about ₦15,000 per person);
            // app.dinesurf.com (Ikoyi menu).
            new(MilkHoneyName, 6.4470, 3.4725, 10m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "family_friendly", "local_favorite", "budget_friendly" },
                new[] { "Milk and Honey", "Milk And Honey Lagos", "Milk & Honey Lagos", "Milk and Honey Lekki", "Milk and Honey Ikoyi", "Milk and Honey by Livvy's Twist" }, "Interior",
                Desc(
                    "Milk and Honey is a café and bakery started by Chef Livvy of Livvy's Twist Cake Co., with branches in Lekki Phase 1 and Ikoyi. Its line is 'From Scratch with Love', and it sells coffee, pastries, sandwiches and milkshakes such as Lotus Biscoff and caramel. The Ikoyi menu has apple pie, banana bread, puff-puff, chicken pie and matcha.\n\nWhat to Do: Pick up pastries and a milkshake, or sit down for a light breakfast.",
                    "It's an easy, affordable stop, and guides put a visit at about ₦15,000 per person.",
                    "Address: 47 Admiralty Road, Lekki Phase 1 (opposite Daytona Supermarket); 1 Macpherson Avenue, Ikoyi.\n\n" + RideHailing,
                    "Hours: Lekki Monday to Saturday 7am-8pm, Sunday 9am-7pm; Ikoyi Monday to Saturday 8am-8pm, Sunday 9am-8pm.\n\nOrdering: Online through order.zappie.ai/milkandhoney, +234 818 000 1004 or info@milkandhoneylagos.com.",
                    "Sundays: Expect a wait at brunch time.",
                    "Pastries, coffee and a shake: about ₦15,000 per person.",
                    new[]
                    {
                        "Upbeat Recreation Centre: Trampolines and go-karts on Admiralty Road.",
                        "Mamatcha: Matcha nearby in Lekki Phase 1.",
                        "Brisk Lagos: Brunch in Ikoyi."
                    },
                    "Morning.",
                    "Medium (5/10).",
                    "Rating: 6/10. Ground-floor café.",
                    "45 minutes.")),

            // foodieinlagos.com (2026-04-11: prices); sabiabuja.com (2026-04-20: hours, sandwiches, salads).
            new(MamatchaName, 6.4420, 3.4700, 15m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "photography", "solo_friendly", "relaxing" },
                new[] { "MaMatcha", "Mamatcha Cafe", "Mamatcha Lekki", "Mamatcha Lagos", "mamatcha.cafe" }, "Interior",
                Desc(
                    "Mamatcha is a matcha café on Fola Osibo Street in Lekki Phase 1, with a minimal, metallic interior, a high counter and power sockets. As well as matcha drinks, including the white-chocolate 'Mama's Milk Matcha', it serves pizzas, sandwiches, salads, tacos and noodles.\n\nWhat to Do: Order a matcha and the Crowd Favourite Pizza or the sticky garlic chicken noodles.",
                    "People work from here on laptops in the week, so there's a ₦20,000 minimum spend if you bring one.",
                    "Address: 30 Fola Osibo Street, Lekki Phase 1.\n\n" + RideHailing,
                    "Prices (April 2026): Matcha ₦10,500-₦12,500, pastries ₦8,000-₦10,500, Crowd Favourite Pizza ₦17,000, sticky garlic chicken noodles ₦18,900, sandwiches ₦18,500-₦35,000, salads ₦24,750-₦33,750.\n\nHours: Monday to Saturday 7am-8pm, Sunday 10am-5pm.\n\nBooking: Walk-in; groups of six or more can call 0810 275 2652.",
                    "Laptops: ₦20,000 minimum spend.",
                    "Matcha and a main: about ₦28,000-₦31,000.",
                    new[]
                    {
                        "Cafe Verde Lagos: Another matcha café nearby.",
                        "Ajoje: A private brunch if you've booked a seat.",
                        "SOL Beach by BoxMall: A beach afternoon after lunch."
                    },
                    "Morning or lunch.",
                    "Medium (5/10).",
                    "Rating: 5/10. High counter seating; ask for a table.",
                    "1 hour.")),

            // wanderlog.com (hours, phone, reviews); flavorqueste.com (Oct 2025 menu prices); bfflagos.com (HTTP 500 on 1 Dec 2026).
            new(BffName, 6.5160, 3.3720, 17m, "Car", 2,
                new[] { "food_experience", "entertainment_nightlife" },
                new[] { "food_focused", "group_friendly", "social", "music", "budget_friendly" },
                new[] { "BFF Lagos", "BFF", "Bar Food & Friends", "Bar Food and Friends", "BFF Jibowu", "BFF Yaba" }, "Interior",
                Desc(
                    "BFF Lagos ('Bar Food & Friends') is a restaurant, lounge and small events space on Jibowu Street, on the Yaba side of the mainland. The BFF Platter has two portions of jollof rice with peppered chicken, gizzard, fries and sausages, and there are burgers and milkshakes. Some nights have live music, karaoke or unlimited-cocktail deals.\n\nWhat to Do: Share a platter with friends on a karaoke night.",
                    "It's an affordable night out with friends on the mainland, away from Island prices.",
                    "Address: 4 Jibowu Street, Jibowu, Yaba.\n\n" + RideHailing,
                    "Prices (October 2025): BFF Platter ₦17,500, a bigger platter ₦30,000, double beef burger and fries ₦10,000.\n\nHours: Sunday to Thursday 10am-11pm, Friday 11am-11:30pm, Saturday 10am-11pm.\n\nContact: +234 903 002 4425.",
                    "Website: It was down when we checked, so use the phone number to confirm events.",
                    "Platter to share: ₦17,500-₦30,000.\nDrinks: extra.",
                    new[]
                    {
                        "Yankee by Lustro: A budget studio stay in Yaba.",
                        "Mila Kitchen & Cocktail Bar: Dinner in Akoka.",
                        "Ofada Boy: Ofada rice in Surulere."
                    },
                    "Evening.",
                    "Medium (5/10).",
                    "Rating: 5/10. Ask about access.",
                    "2 hours.")),

            // eatdrinklagos.com 2026-04-14 review; viewlagos.ng; tkolagos.com (hours via search snippet).
            new(TkoName, 6.4400, 3.4750, 15m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "social", "music", "group_friendly" },
                new[] { "TKO", "TKO Lagos Lekki", "TKO Bistro", "Eats by TKO", "TKO Babatunde Kuboye" }, "Interior",
                Desc(
                    "TKO Lagos is a breakfast-led bistro on Babatunde Kuboye Street, Lekki Phase 1, with an event space, a shisha bar and karaoke from about 6pm. A 2026 review liked the club sandwich, garlic bread, chicken mushroom Alfredo and cocktails such as Beach Fraga and Berry Twists, but not the wings or the suya wrap.\n\nWhat to Do: Come for breakfast, or for karaoke and cocktails in the evening.",
                    "It's a café and bistro, not a nightclub. It calls its breakfast the best in Lagos.",
                    "Address: 20 (or 20B) Babatunde Kuboye Street, Lekki Phase 1.\n\n" + RideHailing,
                    "Hours: 7am to 10pm daily.\n\nPrices: Not published.\n\nInstagram: @tko.lagos.",
                    "Orders: Stick to the dishes reviewers rate highly.",
                    "Breakfast or dinner: prices not published; budget roughly ₦15,000-₦30,000 per person (estimate).",
                    new[]
                    {
                        "The Brunch Bar Lagos: Another brunch spot in Lekki Phase 1.",
                        "Upbeat Recreation Centre: Trampolines and go-karts nearby.",
                        "Wave Beach Lagos: A beach party in Ikate."
                    },
                    "Breakfast, or karaoke from 6pm.",
                    "Medium (5/10).",
                    "Rating: 5/10. Ask about access.",
                    "1-2 hours.")),

            // ═══ Nigerian food ═══

            // nokbyalara.com (address, hours, booking); nairametrics.com 2026-04-18 (average spend, snippet);
            // foodieinlagos.com (2023 amala price); pulse.ng.
            new(NokName, 6.4302, 3.4300, 30m, "Car", 1,
                new[] { "food_experience" },
                new[] { "food_focused", "local_favorite", "couple_friendly", "premium" },
                new[] { "NOK", "Nok by Alara", "NOK Lagos", "NOK restaurant", "Alara Lagos", "Amala at NOK" }, "Interior",
                Desc(
                    "NOK by Alara is an upscale contemporary African restaurant on Akin Olugbade Street, Victoria Island, next to the Alara concept store. It has indoor and garden seating and separate brunch and grill menus, and its amala dish is the one people talk about.\n\nWhat to Do: Book lunch and order the amala.",
                    "Opinions on the amala are split: reviewers on Wanderlog recommend it, while a Pulse writer said it didn't live up to the hype. It's one of Lagos's more expensive Nigerian restaurants.",
                    "Address: 12A Akin Olugbade Street, Victoria Island.\n\n" + RideHailing,
                    "Hours: Tuesday to Sunday, 12pm-4pm and 6pm-10pm (10:30pm on Friday and Saturday). Closed Monday.\n\nPrices: An April 2026 report put the average spend at ₦30,000-₦49,000 per person. The amala was ₦9,500 in 2023; the 2026 price isn't published.\n\nBooking: reservations@nokbyalara.com or 0908 561 4815.",
                    "Closed: Mondays.",
                    "Meal: about ₦30,000-₦49,000 per person.",
                    new[]
                    {
                        "Art Cafe Lagos: Brunch on the same street.",
                        "Nike Art Gallery: Art in Lekki after lunch.",
                        "Kayak In Lagos: Kayaking from Victoria Island."
                    },
                    "Lunch.",
                    "Medium (6/10).",
                    "Rating: 6/10. Ground-floor dining.",
                    "1.5-2 hours.")),

            // ofadaboy.ng (address); instagram.com/ofadaboy (posting 1 Dec 2026); foodieinlagos.com Dec 2023; eatdrinklagos.com.
            new(OfadaBoyName, 6.4990, 3.3560, 8m, "Car", 2,
                new[] { "food_experience" },
                new[] { "food_focused", "local_favorite", "budget_friendly", "family_friendly" },
                new[] { "Ofada Boy Lagos", "Ofada Boy Surulere", "OfadaBoy", "Ofada Boy Mba Street" }, "Interior",
                Desc(
                    "Ofada Boy is a Nigerian restaurant on Mba Street, Surulere, that specialises in ofada rice with ayamase (designer stew). The menu also has 'village mixed ofada', seafood ofada, pounded yam and native soups, and asun in the evenings.\n\nWhat to Do: Order ofada rice and ayamase, and come in the evening if you want asun.",
                    "It's a mainland favourite for proper ofada at fair prices.",
                    "Address: 1 Mba Street, Surulere.\n\n" + RideHailing,
                    "Prices: Current prices aren't published; a December 2023 bill came to about ₦7,200 including VAT, and prices have risen since.\n\nHours: About 10:30am-9pm on weekdays and 11am-9pm at weekends (2023).\n\nOrdering: Walk in, or order delivery.",
                    "Leisure Mall: One guide lists a branch at Leisure Mall; the official site lists only Mba Street.",
                    "Meal: budget roughly ₦8,000-₦15,000 per person (estimate).",
                    new[]
                    {
                        "Go Kartz by Immersia: Go-karting at Leisure Mall, Surulere.",
                        "Amoke Oge: Amala at its Surulere branch.",
                        "National Museum Lagos: History at Onikan."
                    },
                    "Lunch; evenings for asun.",
                    "Medium (5/10).",
                    "Rating: 5/10. Ask about access.",
                    "1 hour.")),

            // instagram.com/ikokolagos (hours, phone); sabiabuja.com/ikoko-restaurant-lagos (Jul 2025: address, prices).
            new(IkokoName, 6.5772, 3.3532, 30m, "Car", 1,
                new[] { "food_experience", "entertainment_nightlife" },
                new[] { "food_focused", "local_favorite", "couple_friendly", "photography" },
                new[] { "Ikoko", "Ikoko Lagos", "Ikoko Restaurant", "Ikoko Restaurant & Bar", "Ikökö", "Ori Bar", "Ikoko Ikeja" }, "Interior",
                Desc(
                    "Ikökö is a Nigerian restaurant and bar on Isaac John Street in Ikeja GRA, designed by the interior designer Sara Jaafar. It seats about 90 to 100 people, has a cocktail bar and outdoor seating, and hides a speakeasy called Ori Bar. The Ikökö Jollof Pot is the dish it's known for.\n\nWhat to Do: Order the Jollof Pot for dinner, then go through to Ori Bar for a drink.",
                    "It's one of the best-looking Nigerian restaurants on the mainland.",
                    "Address: 23B Isaac John Street, GRA Ikeja.\n\n" + RideHailing,
                    "Prices (July 2025): Ikökö Jollof Pot ₦28,000, harvest salad ₦18,000, chocolate ice cream ₦5,000, minted lemonade ₦6,500.\n\nHours: Its Instagram says 8am till late; a 2025 article said 12pm to midnight.\n\nBooking: 0915 436 6666.",
                    "Ori Bar: Adults only.",
                    "Dinner with a drink: roughly ₦35,000-₦50,000 per person (estimate from 2025 prices).",
                    new[]
                    {
                        "Shoregate Hotels: A place to stay nearby.",
                        "Fiora Garden: A garden lounge on Sasegbon Street.",
                        "Shu Garden Chinese Restaurant: Sichuan food nearby."
                    },
                    "Dinner.",
                    "Medium (6/10).",
                    "Rating: 5/10. Ask about access.",
                    "2 hours.")),

            // instagram.com/amokefoodsng1 (branches; posting 1 Dec 2026); foodieinlagos.com (Feb 2024 prices, Ikoyi branch).
            new(AmokeOgeName, 6.4480, 3.4110, 3m, "Car", 2,
                new[] { "food_experience" },
                new[] { "food_focused", "local_favorite", "budget_friendly" },
                new[] { "Amoke Oge Amala", "Amoke Oge Amala Joint", "Amala Oge", "Amoke Oge Obalende", "Amoke Oge Surulere", "Amoke Oge Bawala" }, "Interior",
                Desc(
                    "Amoke Oge is a well-known amala buka with branches in Onipanu, Surulere, Obalende and Bawala. You queue, choose your amala with gbegiri and ewedu, and add meat, fish or ponmo.\n\nWhat to Do: Join the queue for amala, gbegiri and ewedu with goat meat.",
                    "It's the real thing at buka prices. In 2024 a reviewer found the Bawala branch large but hot and chaotic, and the Ikoyi (Obalende) branch neater.",
                    "Address: The Ikoyi/Obalende branch is at Moshalashi Street, Ikoyi; other branches are in Onipanu, Surulere and Bawala.\n\n" + RideHailing,
                    "Prices (February 2024; higher now): Amala ₦300 a wrap, goat meat ₦1,000, fish ₦700 and ponmo ₦100. A full plate came to about ₦2,100.\n\nHours: Open Tuesday to Sunday.",
                    "Queues: Lunchtime can be very busy.\n\nCash or Transfer: Ask how to pay before you order.",
                    "Plate: budget roughly ₦3,000-₦6,000 (estimate; 2024 prices have risen).",
                    new[]
                    {
                        "Freedom Park Lagos: Music and art on Lagos Island.",
                        "J. Randle Centre for Yoruba Culture & History: Yoruba history at Onikan.",
                        "National Museum Lagos: Next to J. Randle Centre at Onikan."
                    },
                    "Lunch, Tuesday to Sunday.",
                    "High at lunchtime (8/10).",
                    "Rating: 3/10. Busy, tight spaces.",
                    "45 minutes.")),

            // foodieinlagos.com/ibile-foods-lagos-amala-review (May 2025: price, 24/7, phone); instagram.com/akankealamala.
            new(AkankeName, 6.4470, 3.4740, 5m, "Car", 2,
                new[] { "food_experience" },
                new[] { "food_focused", "local_favorite", "budget_friendly", "best_at_night" },
                new[] { "Akanke", "Akanke Alamala", "Àkànkè Àlàmàlà", "Ibile Foods", "Ibile Foods & Lounge", "Akanke Lekki" }, "Exterior",
                Desc(
                    "Àkànkè Àlàmàlà is the outdoor amala area of Ibile Foods & Lounge on Admiralty Way, Lekki Phase 1. It serves amala with gbegiri, ewedu and assorted meat. Ibile Foods was reported to be open around the clock in 2025.\n\nWhat to Do: Have amala in Lekki without crossing to the mainland, even late at night.",
                    "It brings the buka-style amala experience to Lekki Phase 1.",
                    "Address: Admiralty Way, Lekki Phase 1 (at Ibile Foods & Lounge).\n\n" + RideHailing,
                    "Prices (May 2025): Amala Special, with gbegiri, ewedu and assorted meat, ₦6,000.\n\nHours: Ibile Foods was open 24 hours in 2025; the Àkànkè area's hours weren't published.\n\nContact: +234 811 710 4668, Instagram @akankealamala or @ibilefoodsandlounge.",
                    "Check It's Open: In May 2025 the Àkànkè area wasn't yet ready for diners. Call before you go.",
                    "Amala Special: about ₦6,000 (2025).",
                    new[]
                    {
                        "Upbeat Recreation Centre: Trampolines and go-karts on Admiralty Road.",
                        "Milk and Honey Lagos: Pastries on Admiralty Road.",
                        "Wave Beach Lagos: A beach party in Ikate."
                    },
                    "Lunch or late night.",
                    "Medium (5/10).",
                    "Rating: 4/10. Outdoor seating.",
                    "45 minutes.")),

            // ═══ Fun days ═══

            // hakunamatatabyekohotels.com/entry-fees (₦50,000 flat, tickets at the venue, hours); ekohotels.com (closed
            // Mon-Tue, conflicting); bellanaija.com Dec 2022; atqnews.com Lagos December 2026 calendar (Obi's House).
            new(HakunaName, 6.4200, 3.4300, 35m, "Car", 1,
                new[] { "activity_experience" },
                new[] { "family_friendly", "group_friendly", "adventurous", "social" },
                new[] { "Hakuna Matata", "Hakuna Matata Lagos", "Hakuna Matata Theme Park by Eko Hotels", "Hakuna Matata Eko Atlantic", "Hakuna Matata inflatable park", "Obi's House" }, "Exterior",
                Desc(
                    "Hakuna Matata Theme Park is an inflatable theme park at Eko Atlantic City, off Ahmadu Bello Way, run by Eko Hotels & Suites. It bills itself as West Africa's largest inflatable theme park, with a wet zone and a dry zone, and it opened on 22 December 2022. It was first announced for a 24-month run and was still open in 2026.\n\nWhat to Do: Spend a few hours bouncing, sliding and splashing with children or friends. On Monday nights in December, Obi's House holds its DJ party here.",
                    "Adults pay the same as children, so groups of grown-ups come too. In December 2026 the Lagos State calendar lists Obi's House at the park on 7, 14, 21 and 28 December.",
                    "Address: Eko Atlantic City, Ahmadu Bello Way, Victoria Island.\n\n" + RideHailing,
                    "Entry: ₦50,000 per person, the same for children and adults; babies who can't walk go free. Tickets are sold only at the venue.\n\nHours: The park's site says 10am to 9pm every day, but Eko Hotels' site says it's closed on Mondays and Tuesdays, so check before you go.\n\nWhat to Bring: Swimwear and a change of clothes for the wet zone.",
                    "Opening Days: Check them before you travel.\n\nSun: Most of the park is outdoors; bring sunscreen and water.",
                    "Entry: ₦50,000 per person.\nFood and drinks: bought inside.",
                    new[]
                    {
                        "Eko Hotels & Suites: The hotel that runs the park.",
                        "Kriss Kross Skating Rink: Roller skating at the Federal Palace Hotel.",
                        "Yellow Chilli Victoria Island: A family dinner of Nigerian food."
                    },
                    "Mornings are cooler and quieter; weekends and the Christmas holidays are busiest.",
                    "High in the holidays (8/10).",
                    "Rating: 3/10. Inflatables need climbing; there is level ground for watching.",
                    "3-4 hours.")),

            // instagram.com/gokartzbyimmersia and /immersiang; aixrbootcamp.com/courses/go-karting; guardian.ng go-karting guide.
            new(GoKartzName, 6.4930, 3.3570, 15m, "Car", 2,
                new[] { "activity_experience" },
                new[] { "adventurous", "group_friendly", "family_friendly", "social" },
                new[] { "Go Kartz", "Immersia go-karting", "Go Kartz Immersia", "Immersia Lagos", "Immersia VR", "Go-karting Leisure Mall Surulere" }, "Exterior",
                Desc(
                    "Go Kartz by Immersia is the electric go-karting arm of Immersia, a Lagos virtual-reality company, based at Leisure Mall in Surulere. It runs go-kart races, rentals and events, and mixes real racing with VR. In 2026 it also ran a karting bootcamp for 10- to 17-year-olds.\n\nWhat to Do: Book a race for your group, and try the VR games while you're there.",
                    "It's a good group activity on the mainland, and Ofada Boy is close by for lunch afterwards.",
                    "Address: Leisure Mall, Adeniran Ogunsanya Street, Surulere.\n\n" + RideHailing,
                    "Booking: By WhatsApp, through the link on Instagram @gokartzbyimmersia.\n\nPrices and Hours: Not published; ask when you book.",
                    "Booking: Confirm a session time before you travel; it doesn't publish walk-in hours.",
                    "Race: price on request.\nVR games: extra.",
                    new[]
                    {
                        "Ofada Boy: Ofada rice in Surulere.",
                        "Amoke Oge: Amala at its Surulere branch.",
                        "Upbeat Recreation Centre: Go-karts in Lekki if you're on the Island."
                    },
                    "Afternoon.",
                    "Low to medium (4/10).",
                    "Rating: 4/10. Ask about access.",
                    "1-2 hours.")),

            // upbeatcentre.com (address, hours); travelingng.com Oct 2026 (go-kart ₦6,000); thisdaylive.com (2017 opening).
            new(UpbeatName, 6.4460, 3.4720, 15m, "Car", 1,
                new[] { "activity_experience" },
                new[] { "family_friendly", "group_friendly", "adventurous", "budget_friendly" },
                new[] { "Upbeat Centre", "Upbeat Lagos", "Upbeat Lekki", "Upbeat trampoline park", "Upbeat go-kart", "Upbeat Recreation Centre Lekki" }, "Interior",
                Desc(
                    "Upbeat Recreation Centre opened in Lekki Phase 1 in 2017 as West Africa's first trampoline park. It now also has a go-kart track, VR, games, a kids' club, sports and fitness.\n\nWhat to Do: Book trampolines for the children and a go-kart race for everyone.",
                    "It's a dependable indoor option for families, and a cheap way to try go-karting.",
                    "Address: 11 Admiralty Road, off the Lekki-Epe Expressway, Lekki Phase 1.\n\n" + RideHailing,
                    "Go-Karts: ₦6,000 per 10-minute race, helmet and gear included (October 2026).\n\nTrampolines: The 2026 price wasn't published.\n\nHours: 12pm to 9pm daily; it may open earlier over the festive period.\n\nTickets: 'Get Ticket' on upbeatcentre.com or the Upbeat app; book ahead at weekends. Phone 0818 884 4991.",
                    "Weekends: Busy; buy tickets in advance.",
                    "Go-kart race: ₦6,000.\nTrampolines: extra.",
                    new[]
                    {
                        "Milk and Honey Lagos: Pastries on the same road.",
                        "Àkànkè Àlàmàlà at Ibile Foods: Amala on Admiralty Way.",
                        "Lekki Conservation Centre: The canopy walk along the expressway."
                    },
                    "Weekday afternoons are quietest.",
                    "High at weekends (7/10).",
                    "Rating: 5/10. Indoor centre; ask about access.",
                    "2-3 hours.")),

            // connectciti.com listing (address, hours, phone); discoverlagos.ng Jan 2025 (₦500 gate, snippet);
            // en.wikipedia.org/wiki/Apapa_Amusement_Park (no gate fee).
            new(ApapaParkName, 6.4450, 3.3640, 3m, "Car", 2,
                new[] { "activity_experience" },
                new[] { "family_friendly", "budget_friendly", "local_favorite" },
                new[] { "Apapa Amusement", "Apapa Fun Park", "Apapa Amusement Park Lagos", "Apapa park Randle Road" }, "Exterior",
                Desc(
                    "Apapa Amusement Park is a public outdoor amusement park on Randle Road in Apapa, with rides you pay for one by one. It's one of the cheapest family days out in Lagos.\n\nWhat to Do: Bring the children for a few rides and a picnic.",
                    "Local families use it as a low-cost alternative to the newer Island parks.",
                    "Address: 34 Randle Road, Apapa Quays.\n\nGetting There: Port traffic around Apapa can cause long delays, so go early and avoid weekday rush hours. " + RideHailing,
                    "Entry: A January 2025 guide said ₦500 per person at the gate, with rides extra; other sources say there's no gate fee.\n\nHours: Monday to Saturday 9am-6pm, Sunday 10am-8pm.\n\nContact: +234 809 996 0077.",
                    "Traffic: Apapa's port traffic is unpredictable.\n\nRides: Check that each ride looks well kept before children get on.",
                    "Gate: about ₦500 or free.\nRides: paid individually.",
                    new[]
                    {
                        "Ofada Boy: Ofada rice in Surulere.",
                        "National Museum Lagos: History at Onikan.",
                        "Freedom Park Lagos: Music and art on Lagos Island."
                    },
                    "Morning.",
                    "Medium (5/10).",
                    "Rating: 4/10. Outdoor paths.",
                    "2-3 hours.")),

            // ═══ Culture and wellness ═══

            // jrandlecentre.com (tickets ₦5,000, under-10s free, hours, events); atqnews.com Lagos December 2026 calendar.
            new(JRandleName, 6.4430, 3.4040, 4m, "Car", 1,
                new[] { "cultural_site", "museum_gallery" },
                new[] { "cultural", "history", "educational", "family_friendly", "music", "architecture" },
                new[] { "J. Randle Centre", "J Randle Centre", "John Randle Centre", "John Randle Centre for Yoruba Culture and History", "J Randle Onikan", "Àríyá Village" }, "Exterior",
                Desc(
                    "The J. Randle Centre for Yoruba Culture & History is a museum of Yoruba culture and history at the Onikan roundabout on Lagos Island, and in December it's also a concert and festival venue.\n\nWhat to Do: Visit the museum by day, and check the December programme for an evening event.",
                    "December 2026 at the centre includes the Aso-Oke Festival (4-5 December), 'Lagos feat. Paris' with Adekunle Gold and Tayc (11 December), African Fashion Week (12-13 December), SPINALL's Èkó Groove (20 December) and Àríyá Village, a holiday event from 23 December to 3 January.",
                    "Address: Onikan Roundabout, Lagos Island.\n\n" + RideHailing,
                    "Tickets: Adults ₦5,000; children under 10 free. Online tickets were sold out on 1 December, so buy at the venue.\n\nHours: Wednesday to Monday, 10am to 6pm; closed Tuesday.\n\nEvents: Event tickets are separate; check jrandlecentre.com/events.",
                    "Closed: Tuesdays.\n\nEvent Nights: Onikan traffic is heavy before big shows.",
                    "Museum entry: ₦5,000 (under-10s free).\nEvents: separate tickets.",
                    new[]
                    {
                        "National Museum Lagos: Next door at Onikan.",
                        "Freedom Park Lagos: A short ride away on Lagos Island.",
                        "Amoke Oge: Amala at its Obalende branch."
                    },
                    "Daytime for the museum; evenings for events.",
                    "Medium (5/10); high on event nights.",
                    "Rating: 7/10. Modern building.",
                    "2 hours, or an evening.")),

            // orikigroup.com and /pages/treatments (couples' packages, contact); sites.google.com and connectciti.com
            // (branches; not official); bellanaija.com 2018 (old price).
            new(OrikiName, 6.4276, 3.4236, 60m, "Car", 1,
                new[] { "activity_experience" },
                new[] { "relaxing", "romantic", "couple_friendly", "premium" },
                new[] { "Oriki Spa", "Oriki", "ORIKI", "Oriki Spa Lagos", "Oriki Group", "Oriki Spa Victoria Island", "Oriki Spa Lekki" }, "Interior",
                Desc(
                    "ORÍKÌ is a Lagos day-spa brand that calls itself 'Africa's No 1 Spa'. It offers massages (Classic Swedish, the Balinese-style ORÍKÌ Blend, sea stones, deep tissue, prenatal and four-hand), facials, hammam, body treatments and nails, and sells its own products. Its couples' packages include 'Soul to Soul Couples Massage', 'Euphoria for Two Spa Retreat', 'Just the Two of Us' and 'Spa Date for Two'.\n\nWhat to Do: Book a couples' massage for a slow day between parties.",
                    "A massage day is a popular reset in the middle of Detty December.",
                    "Branches (from listings, not the official site): Victoria Island (Lagos Continental Hotel, The Oriental Hotel, and Oju Olobun Street), Lekki Phase 1 (Admiralty Road), Ikate (The Bloc, Kusenla Road) and Ogba (Acme Road).\n\n" + RideHailing,
                    "Booking: Online through ORÍKÌ's Zenoti booking page, contact@orikigroup.com or +234 807 771 9360.\n\nPrices: Massage and couples' prices weren't published online when we checked; ask when you book.",
                    "December: Book well ahead; weekend slots fill quickly.",
                    "Massage: prices on request; budget roughly ₦60,000-₦150,000 per person (estimate).",
                    new[]
                    {
                        "Yellow Chilli Victoria Island: Lunch near the Oju Olobun branch.",
                        "SLoW Lagos: Dinner after the spa.",
                        "Terra Kulture: A show in the evening."
                    },
                    "Weekday mornings are easiest to book.",
                    "Low (3/10).",
                    "Rating: 6/10. Varies by branch.",
                    "2-3 hours.")),
        };
    }
}
