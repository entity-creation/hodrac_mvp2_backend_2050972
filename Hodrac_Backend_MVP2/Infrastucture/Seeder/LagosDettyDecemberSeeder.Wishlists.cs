namespace Hodrac_Backend_MVP2.Infrastucture.Seeder
{
    // The 18 Detty December wishlists and the December events.
    // ItineraryItem.TimeOfDay is a controlled value (Morning/Afternoon/Evening), so clock times and dates go in titles.
    // Costs are rough USD per person at about ₦1,500 per US$; stays are per person sharing a double for the whole trip.
    // A wishlist's base price is the sum of its default (non-optional) items; see WishlistSpec.BasePricePerPerson.
    // Event costs with no published price are estimates and say so in the item text.
    public static partial class LagosDettyDecemberSeeder
    {
        private enum Tier { Budget, Mid, Luxury }

        private const string PriceNote =
            "Prices are rough US$ estimates per person for two people sharing, at about ₦1,500 per US$, and don't include flights to Lagos. Many venues hadn't published December 2026 prices when we checked on 1 December, so confirm before you pay.";

        private const string GettingAround =
            "Getting around: Use Bolt, inDrive or LagRide; Uber stopped operating in Nigeria in September 2026. Late-December fares can be two or three times the usual price and fewer drivers work, so allow double the normal travel time and book your ride home before a show ends.";

        private const string TicketAdvice =
            "Tickets: Buy only from the organiser's own links (Detty December Fest sells on DOT TIX, and Flytime has used Cene). The Lagos State Consumer Protection Agency warned in November 2026 about fake tickets, hotel bookings and short-lets.";

        private static ItemSpec[] With(ItemSpec[] first, params ItemSpec[] rest) => first.Concat(rest).ToArray();

        /// <summary>The default stay for the tier (or <paramref name="defaultName"/>), then the alternatives as optional items.</summary>
        private static ItemSpec[] Stays(Tier tier, int nights, string? defaultName = null)
        {
            var n = nights == 1 ? "1 night" : $"{nights} nights";
            var all = new (string Name, string Title, string Text, decimal PerNight, string Badge)[]
            {
                (YankeeName, "Yankee by Lustro, Yaba (Budget)", "A studio apartment in Yaba on the mainland, ₦60,000-₦100,000 a night in March 2026. It's the cheapest base here, but rides to the Island beaches and concerts are long in December traffic. Book by Instagram DM or WhatsApp and get a written confirmation before you pay.", 27m, "Budget Stay"),
                (MisanName, "Misan Hotel, Lekki Phase 1", "A three-star hotel with a pool on Grace Anjous Drive, about US$155 a night with breakfast on booking sites. Book through a booking site and check the address, because there are two Misan listings.", 78m, "Mid-Range Stay"),
                (FourPointsName, "Four Points by Sheraton, Oniru", "Between Victoria Island and Lekki, with Cilantro Signature in the building. We couldn't find a published December rate, so this assumes roughly US$180 a night for a room; check marriott.com.", 90m, "Mid-Range Stay"),
                (ShoregateName, "Shoregate Hotels, GRA Ikeja", "A four-star hotel near the airport, best if most of your plans are on the mainland. Rates aren't published, so this is an estimate; ask reservations for a December quote.", 60m, "Mainland Stay"),
                (EkoName, "Eko Hotels & Suites, Victoria Island", "Walk to the Flytime concerts at the Eko Convention Centre. Eko Garden rooms started at ₦310,000 a night with breakfast in 2025; December costs more and sells out early.", 120m, "Luxury Stay"),
                (LobsterName, "Lobster Beach Resort, Ibeju-Lekki", "A beachfront loft at Museyo, ₦350,000 a night for a couple on the resort's website. About an hour from Victoria Island.", 117m, "Beach Stay"),
                (JaraName, "Jara Beach Resort, Ibeju-Lekki", "All-inclusive rooms at Museyo from ₦150,000 per adult a night, plus 12.5% taxes. Book only through the resort's booking site or email.", 113m, "Beach Stay"),
                (PopName, "Pop Beach Club, Tarkwa Bay or Ilashe", "Rooms and bungalows by the sea from ₦100,000-₦150,000 a night, reached by boat. Boats don't run late, so arrive before dark.", 50m, "Island Stay"),
            };

            string[] tierNames = tier switch
            {
                Tier.Budget => new[] { YankeeName, MisanName },
                Tier.Mid => new[] { MisanName, FourPointsName, ShoregateName },
                _ => new[] { EkoName, LobsterName, JaraName, PopName },
            };
            var first = defaultName ?? tierNames[0];
            var order = new[] { first }.Concat(tierNames.Where(x => x != first));

            return order.Select(name =>
            {
                var s = all.First(a => a.Name == name);
                var isDefault = name == first;
                return new ItemSpec("Morning",
                    isDefault ? $"Check In: {s.Title}, {n}" : $"Or: {s.Title}",
                    s.Text, s.PerNight * nights, isDefault ? "Your Base" : s.Badge, s.Name, !isDefault);
            }).ToArray();
        }

        private static ItemSpec Rides(Tier tier, int days) => tier switch
        {
            Tier.Budget => new ItemSpec("Morning", "Getting Around: Bolt, inDrive, LagRide and Boats",
                $"About US$10 a day for {days} days. Share rides, use the LAGFERRY boats or shared boats where you can, and expect December surges. Uber no longer operates in Nigeria.", 10m * days, "Transport"),
            Tier.Mid => new ItemSpec("Morning", "Getting Around: Bolt, inDrive or LagRide",
                $"About US$20 a day for {days} days, allowing for December surge pricing. Book your ride home before each show ends; Uber no longer operates in Nigeria.", 20m * days, "Transport"),
            _ => new ItemSpec("Morning", "Getting Around: Car with a Driver",
                $"A car with a driver costs about ₦120,000-₦300,000 a day in December, roughly US$70 a day each when two share, for {days} days. It saves waiting for surge-priced rides after concerts.", 70m * days, "Transport"),
        };

        private static readonly WishlistSpec[] Wishlists =
        {
            // ═══════════════════════════════════════════════════════════════════
            //  Themed wishlists
            // ═══════════════════════════════════════════════════════════════════

            new("lagos-detty-beach-clubs", "Detty December Lagos: Beach Clubs & Sunset Parties",
                "Three days on the Lagos beaches over Detty December. Day 1 is the Elegushi beach clubs in Ikate: SOL Beach by BoxMall in the afternoon and dinner at LYA inside KYMA Beach Lagos at sunset, with Wave Beach Lagos if you want to party late. Day 2 takes a boat to Ilashe for a beach house shared with friends, or the Sunday at Ilashe party if you're there on a Sunday. Day 3 drives east to Museyo for a day pass at Jara Beach Resort, then back to Victoria Island for sunset drinks and dinner at Túraká, on the top floor of EbonyLife Place. Tarkwa Bay, Avista Beach Resort and Omu Resort are there as cheaper or quieter swaps.\n\nWhere to stay: Misan Hotel in Lekki Phase 1 is the base, with Four Points by Sheraton and Shoregate as alternatives, or a night by the sea at Pop Beach Club.\n\nOn the water: Boats to Ilashe take 25-45 minutes, life jackets are compulsory and boats don't run late, so plan to be back before dark. The Lagos surf has strong currents, so swim only where staff or locals say it's safe. Boxing Day (26 December) is the busiest beach day of the year.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Elegushi beach clubs, a boat to Ilashe and a day pass at Jara, with sunsets at KYMA and Túraká: three beach days for Detty December.",
                "Friends & Couples",
                new[] { "2 Nights at Misan Hotel (shared)", "SOL Beach Entry", "Ilashe Beach House Day (group share)", "Jara Day Pass", "Dinners at LYA and Túraká", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, beach clubs, Elegushi, Ikate, SOL Beach, BoxMall, Wave Beach Lagos, KYMA Beach, LYA, Ilashe, Sunday at Ilashe, beach house, La Manga, Sencillo, Pop Beach Club, Tarkwa Bay, Jara Beach Resort, Lobster Beach Resort, Museyo, Ibeju-Lekki, Avista, Omu Resort, Túraká, Turaka, EbonyLife Place, sunset, Boxing Day, Misan Hotel, beach party",
                new[] { "Beach", "Party", "Sunset", "Friends" },
                "2 nights at Misan Hotel, Lekki Phase 1 (shared double). Alternatives: Four Points by Sheraton, Shoregate Hotels, or a night at Pop Beach Club on Ilashe or Tarkwa Bay",
                "Bolt, inDrive or LagRide around Lagos, a shared boat to Ilashe and back, and a ride to Museyo and back. Flights to Lagos are not included.",
                "SOL Beach by BoxMall, sunset dinner at KYMA Beach Lagos, an Ilashe beach-house day, a Jara Beach Resort day pass and sunset at Túraká; optional Wave Beach party, Sunday at Ilashe, Tarkwa Bay, Lobster Beach Resort, Avista and Omu",
                "Beach Lover",
                new[]
                {
                    new DaySpec(1, "Elegushi Beach Clubs & a KYMA Sunset", With(Stays(Tier.Mid, 2),
                        Rides(Tier.Mid, 3),
                        new ItemSpec("Morning", "Brunch at The Brunch Bar Lagos", "Brunch is served all day on Grace Anjous Drive, on the same street as Misan Hotel. Budget about ₦25,000-₦35,000.", 20m, "Brunch", BrunchBarName),
                        new ItemSpec("Afternoon", "SOL Beach by BoxMall", "Loungers, cabanas and an adults' pool on Elegushi beach. The gate fee was ₦5,000-₦10,000 in 2025-2026, and cabanas cost extra. You can't bring your own food or drink.", 15m, "Beach Club", SolName),
                        new ItemSpec("Evening", "Sunset Dinner at LYA, KYMA Beach Lagos", "Book a table at LYA, the restaurant inside KYMA, for sunset (around 6:30pm) and the DJ set. Prices aren't published, so ask about the minimum spend when you book on +234 906 202 8866.", 60m, "Sunset", KymaName),
                        new ItemSpec("Evening", "Or: Party Late at Wave Beach Lagos", "Weekend DJs on the sand until 6am. Entry was about ₦10,000 at weekends in 2025.", 15m, "Party", WaveName, true))),
                    new DaySpec(2, "A Boat to Ilashe", new[]
                    {
                        new ItemSpec("Morning", "Boat to Ilashe from Ikoyi or Victoria Island", "Share a booked boat with your group (25-45 minutes). A private charter cost ₦600,000-₦950,000 per boat in 2026, so split it as widely as you can. Life jackets are compulsory.", 40m, "On the Water", IlasheName),
                        new ItemSpec("Afternoon", "Ilashe Beach House Day", "Groups book a beach house by the day; La Manga charged about ₦150,000 per person for a group day in 2026. Agree what's included and the return boat time before you go.", 100m, "Beach House", IlasheName),
                        new ItemSpec("Afternoon", "Or: Sunday at Ilashe Party", "On Sundays the Sunday at Ilashe party brand runs beach-house parties. December 2025 tickets were ₦70,000-₦100,000 with the boat and food included; check the organiser's page for 2026 dates.", 67m, "Sundays Only", IlasheName, true),
                        new ItemSpec("Afternoon", "Or: Tarkwa Bay Beach (Cheaper)", "Shared boats to Tarkwa Bay cost about ₦2,000-₦4,000 each way in 2026 guides, and the beach is calmer for swimming.", 10m, "Budget Swap", TarkwaBayName, true),
                        new ItemSpec("Evening", "Or: Stay the Night at Pop Beach Club", "Book a room on Ilashe or Tarkwa Bay (from ₦100,000 a night) and skip the boat back tonight.", 50m, "Island Stay", PopName, true),
                        new ItemSpec("Evening", "Dinner at SLoW Lagos", "Back on the mainland side before dark, then dinner at the tropical brasserie on Musa Yar'Adua Street. Book on +234 901 666 6660.", 25m, "Dinner", SlowName),
                    }),
                    new DaySpec(3, "Jara Day Pass & Túraká at Sunset", new[]
                    {
                        new ItemSpec("Morning", "Drive East to Museyo", "Leave by about 9am; it's roughly an hour from Lekki Phase 1 without traffic. A car with a driver makes the trip back easier.", 0m, "Road Trip"),
                        new ItemSpec("Afternoon", "Day Pass at Jara Beach Resort (12pm-6pm)", "Pools, the beach and food included. Day passes were ₦40,000-₦70,000 depending on the day and whether you want alcohol. Book in advance; guests without a booking are turned away.", 40m, "Beach Day", JaraName),
                        new ItemSpec("Afternoon", "Or: Lobster Beach Resort", "Next door at Museyo, with a restaurant, spa and activities such as horse riding.", 30m, "Optional", LobsterName, true),
                        new ItemSpec("Afternoon", "Or: Avista Beach Resort", "Another beach resort day out east, already on Hodrac.", 30m, "Optional", AvistaName, true),
                        new ItemSpec("Afternoon", "Or: Omu Resort", "A resort with animals and activities on the Lekki-Epe side.", 30m, "Optional", OmuName, true),
                        new ItemSpec("Evening", "Sunset at Túraká, EbonyLife Place", "Drinks and dinner on the rooftop in Victoria Island. Book a window table through Reisty or on 0906 800 0025.", 35m, "Sunset", TurakaName),
                    }),
                }),

            new("lagos-detty-nightlife", "Detty December Lagos: Nightlife Weekend",
                "Three nights out in Victoria Island and Ikoyi, with lazy afternoons in between. Friday starts with the dinner show at ZAZA and carries on at Boho, the speakeasy-style club on Akin Adesola Street, with late food at Jay's Diner. Saturday is brunch, an afternoon at Wave Beach Lagos, then dinner and a show at The Library and a late table at VANITI. Sunday is the Sunday at Ilashe party on the beach, then cocktails at OCTO. Optional nights include The GuestList (invite-only, 1am-6am), Mako by the lagoon, Obi's House on Mondays at Hakuna Matata (7, 14, 21 and 28 December), Pressure Haus with Niniola and Zinoleesky on 5 December, and the Mainland Block Party on New Year's Day.\n\nAt the door: ZAZA admits over-25s only. Most clubs want you dressed up, with no sportswear or slippers. " + ClubTables + "\n\nWhere to stay: Four Points by Sheraton in Oniru keeps the clubs close; Misan Hotel in Lekki and Shoregate in Ikeja cost less.\n\n" + GettingAround + "\n\n" + PriceNote,
                "A dinner show at ZAZA, Boho after midnight, The Library and VANITI, then Sunday at Ilashe: a Friday-to-Sunday Lagos night-out plan.",
                "Friends",
                new[] { "3 Nights at Four Points by Sheraton (shared)", "ZAZA Dinner-Show Entry", "The Library Dinner & Show", "Sunday at Ilashe Ticket", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, nightlife, clubs, Victoria Island, Ikoyi, ZAZA Lagos, Boho Lagos, speakeasy, The Library Lagos, dinner show, VANITI, Vaniti Club House, The GuestList, Mr Panther, Mako, OCTO Lagos, Nómaada, Wave Beach Lagos, Sunday at Ilashe, Jay's Diner, Obi's House, Hakuna Matata, Pressure Haus, Niniola, Zinoleesky, Edmark Food Court, Mainland Block Party, tables, Four Points by Sheraton",
                new[] { "Nightlife", "Party", "Music", "Friends" },
                "3 nights at Four Points by Sheraton Lagos, Oniru (shared double; rate estimated). Alternatives: Misan Hotel, Lekki Phase 1, or Shoregate Hotels, GRA Ikeja",
                "Bolt, inDrive or LagRide between venues, with surge pricing late at night, and the party boat to Ilashe (included in the Sunday at Ilashe ticket in 2025). Flights to Lagos are not included.",
                "ZAZA dinner show, Boho, The Library dinner and show, VANITI, Wave Beach Lagos, Sunday at Ilashe, OCTO cocktails and Jay's Diner; optional The GuestList, Mako, Obi's House, Pressure Haus and the Mainland Block Party",
                "Night Owl",
                new[]
                {
                    new DaySpec(1, "Friday · ZAZA, Boho & Jay's Diner", With(Stays(Tier.Mid, 3, FourPointsName),
                        Rides(Tier.Mid, 3),
                        new ItemSpec("Afternoon", "Late Lunch at Cilantro Lagos", "Indian food on Musa Yar'Adua Street. A 5% service charge and taxes are added.", 20m, "Lunch", CilantroName),
                        new ItemSpec("Evening", "10:00 PM · Dinner Show at ZAZA Lagos", "Reservation only and over-25s only. Dinner-show entry was about ₦15,000-₦25,000 in July 2026. Book by Instagram DM to @zazalagos or on +234 817 945 9734.", 35m, "Dinner Show", ZazaName),
                        new ItemSpec("Evening", "1:00 AM · Boho Lagos", "The room fills up between 1am and 3am. Book through boholagos.com.", 25m, "Club", BohoName),
                        new ItemSpec("Evening", "4:00 AM · Food at Jay's Diner", "Creamy asun pasta at Falomo Square before bed. Check it's open; hours have changed since 2022.", 12m, "Late Food", JaysName))),
                    new DaySpec(2, "Saturday · Wave Beach, The Library & VANITI", new[]
                    {
                        new ItemSpec("Afternoon", "Brunch at Cafeteria Nigeria", "Chicken and waffles and bubble tea on Akin Adesola Street, served all day.", 20m, "Brunch", CafeteriaName),
                        new ItemSpec("Afternoon", "Wave Beach Lagos", "DJs on the sand from the afternoon. Entry was about ₦10,000 at weekends in 2025.", 15m, "Beach Party", WaveName),
                        new ItemSpec("Evening", "Or: Sundowners at Mako, Ikoyi", "Pizza and house music by the lagoon. Reviews describe it as members-only, so ask about entry first.", 35m, "Members' Lounge", MakoName, true),
                        new ItemSpec("Evening", "8:30 PM · Dinner & Show at The Library Lagos", "Staged shows during dinner, then an afterparty. Sources give ₦40,000-₦100,000 per person. Book on +234 903 943 0832.", 55m, "Dinner Show", LibraryName),
                        new ItemSpec("Evening", "1:30 AM · VANITI Lagos", "Check its Instagram for the night's performer and book a table on +234 916 490 9000. Confirm it's open before you go.", 35m, "Club", VanitiName),
                        new ItemSpec("Evening", "Or: The GuestList (1am-6am, invite-only)", "Upstairs from Mr Panther on Tiamiyu Savage Street. Have dinner at Mr Panther and ask about the list.", 40m, "After-Hours", GuestListName, true),
                    }),
                    new DaySpec(3, "Sunday · Ilashe & OCTO", new[]
                    {
                        new ItemSpec("Afternoon", "Sunday at Ilashe", "The beach-house party on Ilashe. In December 2025, tickets of ₦70,000-₦100,000 included the return boat, food and two cocktails; check the organiser's page for 2026 dates.", 67m, "Sunday Party", IlasheName),
                        new ItemSpec("Evening", "Cocktails at OCTO Lagos", "A velvet speakeasy inside Nómaada on Musa Yar'Adua Street, open until 3am. Book on WhatsApp +234 909 822 2444.", 35m, "Cocktails", OctoName),
                        new ItemSpec("Evening", "Or: Monday · Obi's House at Hakuna Matata", "Staying an extra night? DJ Obi's Monday party is at Hakuna Matata on 7, 14, 21 and 28 December. The price wasn't published.", 25m, "Mondays", HakunaName, true),
                        new ItemSpec("Evening", "Or: Saturday 5 December · Pressure Haus, Ikeja", "Niniola and Zinoleesky at Edmark Food Court from 5pm. A blog listed tickets from ₦10,000; the organiser hadn't confirmed prices.", 8m, "5 December", null, true),
                        new ItemSpec("Evening", "Or: 1 January · Mainland Block Party", "'Mission 27k' in Ikeja, 8pm to 5am, with early-bird tickets from ₦7,500. The venue hadn't been announced.", 5m, "New Year's Day", null, true),
                    }),
                }),

            new("lagos-detty-brunch", "Detty December Lagos: Brunch & Café Crawl",
                "Two days of coffee, brunch and long lunches across Lagos. Day 1 is the Island: coffee at Amara By Delis, a patio brunch at Art Cafe in Victoria Island, matcha at Cafe Verde and Mamatcha in Lekki Phase 1, and karaoke and cocktails at TKO in the evening. Day 2 crosses to Ikeja GRA for breakfast at BRÜN Cafe, a Sichuan lunch by the pool at Shu Garden, and an evening in the Fiora Garden lounge. Swap in Cafeteria Nigeria, The Brunch Bar, Brisk in Ikoyi, Milk and Honey, Istanbul Cafe & Grill or BFF Lagos if you prefer, or book a seat at Ajoje's monthly Social Brunch, a shared table for about 14.\n\nGood to know: Many cafés post their hours on Instagram, so check before you go, especially Brisk, which hadn't posted since September. Mamatcha charges laptop users a ₦20,000 minimum spend.\n\nWhere to stay: One night at Misan Hotel in Lekki, or Shoregate in Ikeja if you'd rather start on the mainland.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Coffee in Victoria Island, matcha in Lekki and a slow day in Ikeja GRA: two days of Lagos brunch spots and cafés.",
                "Friends & Solo Travellers",
                new[] { "1 Night at Misan Hotel (shared)", "Brunch at Art Cafe", "Matcha at Cafe Verde and Mamatcha", "Lunch at Shu Garden", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, brunch, cafés, coffee, matcha, Amara By Delis, Art Cafe, Cafe Verde, Mamatcha, TKO Lagos, karaoke, BRÜN Cafe, Brun Cafe, Shu Garden, Fiora Garden, Flora Garden, Cafeteria Nigeria, The Brunch Bar, Brisk, Milk and Honey, Istanbul Cafe & Grill, BFF Lagos, BYD Café, Ajoje, Social Brunch, Victoria Island, Lekki Phase 1, Ikeja GRA",
                new[] { "Food", "Brunch", "Coffee", "Relaxed" },
                "1 night at Misan Hotel, Lekki Phase 1 (shared double). Alternatives: Four Points by Sheraton or Shoregate Hotels",
                "Bolt, inDrive or LagRide between cafés. Flights to Lagos are not included.",
                "Amara By Delis, Art Cafe, Cafe Verde, Mamatcha and TKO on the Island; BRÜN Cafe, Shu Garden and Fiora Garden in Ikeja GRA; optional Ajoje, Cafeteria Nigeria, The Brunch Bar, Brisk, Milk and Honey, Istanbul Cafe & Grill, BYD Café and BFF Lagos",
                "Food Explorer",
                new[]
                {
                    new DaySpec(1, "Victoria Island & Lekki Cafés", With(Stays(Tier.Mid, 1),
                        Rides(Tier.Mid, 2),
                        new ItemSpec("Morning", "Coffee at Amara By Delis", "A pâtisserie on Karimu Kotun Street. Coffee was ₦6,500-₦12,500 in March 2026, and smoothies ₦12,000-₦15,000.", 12m, "Coffee", AmaraName),
                        new ItemSpec("Morning", "Or: A Quick Coffee at BYD Café", "A small café corner in the BYD car showroom on Akin Adesola Street, about ₦7,000-₦15,000 a visit.", 7m, "Quick Stop", BydName, true),
                        new ItemSpec("Morning", "Brunch on the Patio at Art Cafe", "The American Brunch, crêpes or the English Breakfast Pizza on Akin Olugbade Street. Brunch plates were ₦18,000-₦26,500 in 2024.", 22m, "Brunch", ArtCafeName),
                        new ItemSpec("Morning", "Or: Chicken & Waffles at Cafeteria Nigeria", "American-style brunch served all day on Akin Adesola Street.", 20m, "Brunch", CafeteriaName, true),
                        new ItemSpec("Morning", "Or: Social Brunch at Ajoje (Book Ahead)", "A shared table for about 14 at chef Kewa Animashaun's private brunch, from 1pm on its dates. Seats cost ₦40,000-₦100,000 depending on the source, with 50% paid up front. Message on WhatsApp first.", 67m, "Book Ahead", AjojeName, true),
                        new ItemSpec("Afternoon", "Matcha at Cafe Verde", "A new matcha and coffee café on Adebisi Ogunniyi Crescent, Lekki Phase 1.", 8m, "Matcha", CafeVerdeName),
                        new ItemSpec("Afternoon", "Mamatcha: Matcha & the Crowd Favourite Pizza", "On Fola Osibo Street. Matcha was ₦10,500-₦12,500 and the pizza ₦17,000 in April 2026.", 20m, "Matcha", MamatchaName),
                        new ItemSpec("Afternoon", "Or: Turkish Breakfast at Istanbul Cafe & Grill", "A Turkish café and grill on Onikepo Akande Street. Ask for the menu first; prices aren't published.", 20m, "Optional", IstanbulName, true),
                        new ItemSpec("Evening", "Karaoke & Cocktails at TKO Lagos", "Karaoke starts at about 6pm at this breakfast bistro on Babatunde Kuboye Street. Reviewers liked the club sandwich and the Beach Fraga cocktail.", 20m, "Karaoke", TkoName))),
                    new DaySpec(2, "A Slow Day in Ikeja GRA", new[]
                    {
                        new ItemSpec("Morning", "Breakfast at BRÜN Cafe", "Pastries, coffee and gelato on Sasegbon Street, with a kids' corner. Budget ₦10,000-₦15,000.", 10m, "Breakfast", BrunName),
                        new ItemSpec("Morning", "Or: The Brunch Bar Lagos", "All-day brunch on Grace Anjous Drive if you'd rather stay in Lekki.", 20m, "Brunch", BrunchBarName, true),
                        new ItemSpec("Morning", "Or: Pastries at Milk and Honey", "Milkshakes and pastries in Lekki Phase 1 or Ikoyi, about ₦15,000 a head.", 10m, "Pastries", MilkHoneyName, true),
                        new ItemSpec("Morning", "Or: Brunch at Brisk, Ikoyi", "French toast and eggs Benedict at Falomo Square Mall. Call first; it hadn't posted since September.", 12m, "Optional", BriskName, true),
                        new ItemSpec("Afternoon", "Sichuan Lunch by the Pool at Shu Garden", "Dumplings, noodles and tiger prawns on Ladoke Akintola Road, about ₦15,000-₦25,000 plus 17.5% tax.", 15m, "Lunch", ShuName),
                        new ItemSpec("Evening", "Fiora Garden", "Dinner and drinks in a garden lounge on Sasegbon Street, open until 1am. Book on +234 903 000 4080.", 25m, "Evening", FioraName),
                        new ItemSpec("Evening", "Or: Platters at BFF Lagos, Jibowu", "The BFF Platter (₦17,500 in 2025) and karaoke nights on the mainland.", 15m, "Optional", BffName, true),
                    }),
                }),

            new("lagos-detty-naija-food", "Detty December Lagos: Naija Food Crawl",
                "Two days of Nigerian food, from buka amala to fine dining. Day 1 is the mainland: amala, gbegiri and ewedu at Amoke Oge, ofada rice and ayamase at Ofada Boy in Surulere, and the Jollof Pot at Ikökö in Ikeja GRA, with a drink in its speakeasy, Ori Bar. Day 2 is the Island: the Lekki Arts & Crafts Market, the much-discussed amala at NOK by Alara in Victoria Island, and grilled meat at Piccadilly Suites Barbecue & Grill, with Jay's Diner if you're out late. If you're in Lagos on Sunday 13 December, add the Amala & Palm Wine Festival at The Stables in Surulere.\n\nGood to know: Buka queues are longest at lunchtime. NOK is closed on Mondays. Àkànkè Àlàmàlà in Lekki is an option for amala late at night, but call first, as it wasn't open to diners in May 2025.\n\nWhere to stay: Shoregate Hotels in Ikeja for the mainland night; Misan Hotel or Four Points if you'd rather be on the Island.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Amala at Amoke Oge and NOK, ofada at Ofada Boy, the Jollof Pot at Ikökö and a grill night at Piccadilly: two days of Nigerian food in Lagos.",
                "Friends & Food Lovers",
                new[] { "1 Night at Shoregate Hotels (shared)", "Buka Lunch at Amoke Oge", "Ofada Boy", "Dinner at Ikökö", "Lunch at NOK by Alara", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, Nigerian food, Naija food, amala, gbegiri, ewedu, buka, Amoke Oge, ofada rice, ayamase, Ofada Boy, Surulere, Ikökö, Ikoko, Jollof Pot, Ori Bar, Ikeja GRA, NOK by Alara, Piccadilly Suites, barbecue, grill, suya, Jay's Diner, Àkànkè Àlàmàlà, Ibile Foods, Yellow Chilli, Amala & Palm Wine Festival, The Stables, Lekki Arts & Crafts Market, Shoregate Hotels",
                new[] { "Food", "Culture", "Local", "Friends" },
                "1 night at Shoregate Hotels, GRA Ikeja (shared double; rate estimated). Alternatives: Misan Hotel or Four Points by Sheraton",
                "Bolt, inDrive or LagRide between the mainland and the Island. Flights to Lagos are not included.",
                "Amoke Oge, Ofada Boy and Ikökö on the mainland; the Lekki Arts & Crafts Market, NOK by Alara and Piccadilly on the Island; optional Go Kartz by Immersia, Yellow Chilli, Àkànkè Àlàmàlà, Jay's Diner and the Amala & Palm Wine Festival",
                "Food Explorer",
                new[]
                {
                    new DaySpec(1, "Mainland Amala, Ofada & Jollof", With(Stays(Tier.Mid, 1, ShoregateName),
                        Rides(Tier.Mid, 2),
                        new ItemSpec("Morning", "Amala at Amoke Oge", "Queue for amala, gbegiri and ewedu with goat meat at the Surulere or Onipanu branch. A full plate was about ₦2,100 in 2024 and costs more now. Open Tuesday to Sunday.", 4m, "Buka", AmokeOgeName),
                        new ItemSpec("Afternoon", "Ofada Rice at Ofada Boy", "Ofada rice with ayamase on Mba Street, Surulere. Asun is served in the evenings.", 8m, "Local Favourite", OfadaBoyName),
                        new ItemSpec("Afternoon", "Or: Go-Karting at Go Kartz by Immersia", "Electric go-karts at Leisure Mall, Surulere, near Ofada Boy. Book by WhatsApp; prices aren't published.", 15m, "Optional", GoKartzName, true),
                        new ItemSpec("Evening", "The Jollof Pot at Ikökö, then Ori Bar", "Dinner on Isaac John Street, Ikeja GRA (the Jollof Pot was ₦28,000 in 2025), then a drink in the speakeasy. Book on 0915 436 6666.", 35m, "Dinner", IkokoName))),
                    new DaySpec(2, "Island Amala & a Grill Night", new[]
                    {
                        new ItemSpec("Morning", "Lekki Arts & Crafts Market", "Browse carvings, beads and adire before lunch, and bargain.", 10m, "Market", LekkiMarketName),
                        new ItemSpec("Afternoon", "Amala Lunch at NOK by Alara", "Judge the famous amala for yourself on Akin Olugbade Street. Average spend was ₦30,000-₦49,000 in 2026. Closed Monday.", 33m, "Lunch", NokName),
                        new ItemSpec("Afternoon", "Or: Sunday 13 December · Amala & Palm Wine Festival", "At The Stables, Surulere. Ticket prices hadn't been announced.", 15m, "13 December", null, true),
                        new ItemSpec("Afternoon", "Or: Yellow Chilli Victoria Island", "Jollof Fiesta and seafood okra, about ₦3,800-₦20,000 a dish in 2025.", 15m, "Optional", YellowChilliName, true),
                        new ItemSpec("Evening", "Grill Night at Piccadilly Suites Barbecue & Grill", "Grilled meat and fish for dinner.", 25m, "Grill Night", PiccadillyName),
                        new ItemSpec("Evening", "Or: Late Amala at Àkànkè Àlàmàlà", "The outdoor amala area of Ibile Foods on Admiralty Way, Lekki (Amala Special ₦6,000 in 2025). Call +234 811 710 4668 to check it's open.", 5m, "Late Night", AkankeName, true),
                        new ItemSpec("Evening", "Or: Creamy Asun Pasta at Jay's Diner", "Late-night food at Falomo Square, Ikoyi.", 12m, "Late Night", JaysName, true),
                    }),
                }),

            new("lagos-detty-date-nights", "Detty December Lagos: Date Nights & Fine Dining",
                "Two evenings for couples in the middle of the festive rush. Day 1 starts with a couples' massage at ORÍKÌ, then sunset on the Túraká rooftop, dinner at SLoW and cocktails at OCTO, two doors along on Musa Yar'Adua Street. Day 2 is slower: coffee at Amara By Delis, a late lunch with gelato at Mila Kitchen & Cocktail Bar in Yaba, and dinner at Wakame, the pan-Asian restaurant in the Lagos Marriott in Ikeja. Yoko Lagos is on the same Ikeja street, and Cilantro or a show at Terra Kulture work on the Island.\n\nBook ahead: Weekend dinners and spa slots fill fast in December. Wakame is closed on Mondays and Tuesdays. SLoW's bar seating is for over-21s.\n\nWhere to stay: Four Points by Sheraton in Oniru is the base; Eko Hotels & Suites or a loft at Lobster Beach Resort are the upgrades.\n\n" + GettingAround + "\n\n" + PriceNote,
                "A couples' massage, sunset at Túraká, dinner at SLoW and OCTO cocktails, then Mila and Wakame on the mainland: two date nights in Lagos.",
                "Couples",
                new[] { "2 Nights at Four Points by Sheraton (shared)", "Couples' Massage at ORÍKÌ", "Dinner at SLoW", "Dinner at Wakame", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, date night, couples, romantic, fine dining, ORÍKÌ Spa, Oriki, couples massage, Túraká, Turaka rooftop, sunset, SLoW, Slow Lagos, OCTO, speakeasy, cocktails, Amara By Delis, Mila Kitchen, gelato, Yaba, Wakame, Lagos Marriott Ikeja, Yoko Lagos, Cilantro, Terra Kulture, ITORO, Four Points by Sheraton, Eko Hotels, Lobster Beach Resort",
                new[] { "Romance", "Food", "Relaxed", "Couples" },
                "2 nights at Four Points by Sheraton Lagos, Oniru (shared double; rate estimated). Upgrades: Eko Hotels & Suites or Lobster Beach Resort",
                "Bolt, inDrive or LagRide, including a mainland trip to Yaba and Ikeja on Day 2. Flights to Lagos are not included.",
                "ORÍKÌ couples' massage, Túraká sunset, SLoW dinner, OCTO cocktails, Amara By Delis, Mila Kitchen & Cocktail Bar and Wakame; optional Yoko, Cilantro and a Terra Kulture show",
                "Romantic",
                new[]
                {
                    new DaySpec(1, "Spa, Sunset, SLoW & OCTO", With(Stays(Tier.Mid, 2, FourPointsName),
                        Rides(Tier.Mid, 2),
                        new ItemSpec("Afternoon", "Couples' Massage at ORÍKÌ Spa", "Book a package such as 'Soul to Soul Couples Massage' or 'Spa Date for Two'. Prices weren't published online, so this is an estimate; book through ORÍKÌ's online booking or +234 807 771 9360.", 80m, "Couples' Spa", OrikiName),
                        new ItemSpec("Evening", "6:00 PM · Sunset Drinks at Túraká", "Ask for a window table on the EbonyLife Place rooftop.", 20m, "Sunset", TurakaName),
                        new ItemSpec("Evening", "8:00 PM · Dinner at SLoW Lagos", "Charred seabream or lamb chops in the plant-filled dining room at Temple Muse. Book on +234 901 666 6660.", 30m, "Dinner", SlowName),
                        new ItemSpec("Evening", "10:30 PM · Cocktails at OCTO Lagos", "Velvet booths in the speakeasy two doors along, open until 3am.", 30m, "Cocktails", OctoName))),
                    new DaySpec(2, "Coffee, Mila & Wakame", new[]
                    {
                        new ItemSpec("Morning", "Coffee & Pastries at Amara By Delis", "A slow start on Karimu Kotun Street, Victoria Island.", 15m, "Coffee", AmaraName),
                        new ItemSpec("Afternoon", "Late Lunch & Gelato at Mila Kitchen & Cocktail Bar", "Prawn tempura, ram espetada and gelato in Akoka, Yaba; a reviewer spent about ₦40,000 a head. Confirm the address on Instagram (@milalagos_ng).", 30m, "Mainland Lunch", MilaName),
                        new ItemSpec("Evening", "Dinner at Wakame, Lagos Marriott Ikeja", "Chef Bishnu's biryani or the flamed lobster. Dinner for two with drinks is likely to be ₦100,000 or more. Open Wednesday to Sunday; book on +234 707 469 3295.", 50m, "Dinner", WakameName),
                        new ItemSpec("Evening", "Or: Yoko Lagos", "West African street food as fine dining on the same street in Ikeja GRA.", 35m, "Optional", YokoName, true),
                        new ItemSpec("Evening", "Or: Cilantro Lagos (Island)", "Indian food in Victoria Island if you'd rather not cross to the mainland.", 25m, "Optional", CilantroName, true),
                        new ItemSpec("Evening", "Or: A Show at Terra Kulture", "'I Wan Blow' runs on weekends until 13 December (₦25,000-₦50,000), and 'ITORO! The Musical' from 26 December (₦40,000-₦120,000 plus VAT).", 27m, "Theatre", TerraKultureName, true),
                    }),
                }),

            new("lagos-detty-fun-days", "Detty December Lagos: Fun Days for Groups & Families",
                "Two days of things to do for families and groups of friends. Day 1 is in Victoria Island: the inflatable Hakuna Matata Theme Park at Eko Atlantic, lunch at Yellow Chilli, roller skating at Kriss Kross and an evening at Rufus & Bee. Day 2 moves to Lekki for trampolines and a go-kart race at Upbeat Recreation Centre and the canopy walk at Lekki Conservation Centre. Illusion Zone, Farm City Lekki, Seal Team Paintball, Go Kartz by Immersia in Surulere and the low-cost Apapa Amusement Park are there as swaps.\n\nGood to know: Hakuna Matata costs ₦50,000 per person, adults and children alike, and tickets are sold only at the gate. Its own site says it's open daily from 10am to 9pm, but Eko Hotels says it's closed on Mondays and Tuesdays, so check first. Bring swimwear for the wet zone.\n\nWhere to stay: Four Points by Sheraton in Oniru sits between both days; Misan Hotel and Shoregate cost less.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Hakuna Matata, roller skating, trampolines, go-karts and the canopy walk: two fun days in Lagos for families and groups.",
                "Families & Groups",
                new[] { "1 Night at Four Points by Sheraton (shared)", "Hakuna Matata Entry", "Kriss Kross Skating", "Upbeat Trampolines & Go-Kart", "Lekki Conservation Centre", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, family, kids, groups, things to do, Hakuna Matata Theme Park, Eko Atlantic, inflatable park, Kriss Kross Skating Rink, roller skating, Rufus & Bee, Illusion Zone, Upbeat Recreation Centre, trampoline park, go-kart, Go Kartz by Immersia, Lekki Conservation Centre, canopy walk, Farm City Lekki, Seal Team Paintball, Apapa Amusement Park, Yellow Chilli, Milk and Honey, Four Points by Sheraton",
                new[] { "Family", "Fun", "Adventure", "Groups" },
                "1 night at Four Points by Sheraton Lagos, Oniru (shared double; rate estimated). Alternatives: Misan Hotel or Shoregate Hotels",
                "Bolt, inDrive or LagRide; a car with a driver is easier for a family. Flights to Lagos are not included.",
                "Hakuna Matata Theme Park, lunch at Yellow Chilli, Kriss Kross skating, Rufus & Bee, Upbeat trampolines and go-karts, and the Lekki Conservation Centre canopy walk; optional Illusion Zone, Farm City Lekki, Seal Team Paintball, Go Kartz by Immersia, Apapa Amusement Park and Milk and Honey",
                "Family Adventurer",
                new[]
                {
                    new DaySpec(1, "Hakuna Matata, Skating & Rufus & Bee", With(Stays(Tier.Mid, 1, FourPointsName),
                        Rides(Tier.Mid, 2),
                        new ItemSpec("Morning", "Hakuna Matata Theme Park", "Wet and dry inflatable zones at Eko Atlantic. ₦50,000 per person; babies who can't walk go free. Arrive at 10am, before the heat and the crowds.", 33m, "Must-Do", HakunaName),
                        new ItemSpec("Afternoon", "Lunch at Yellow Chilli", "Nigerian classics in Victoria Island, about ₦3,800-₦20,000 a dish in 2025.", 12m, "Family Lunch", YellowChilliName),
                        new ItemSpec("Afternoon", "Roller Skating at Kriss Kross", "Learn to skate at the rink at the Federal Palace Hotel.", 10m, "Skating", KrissKrossName),
                        new ItemSpec("Evening", "Games at Rufus & Bee", "Games and food in Victoria Island.", 15m, "Games", RufusBeeName),
                        new ItemSpec("Evening", "Or: Illusion Zone", "Optical-illusion rooms for photos, already on Hodrac.", 10m, "Optional", IllusionZoneName, true))),
                    new DaySpec(2, "Trampolines, Go-Karts & the Canopy Walk", new[]
                    {
                        new ItemSpec("Morning", "Canopy Walk at Lekki Conservation Centre", "Go early, before the heat, and look for monkeys from the boardwalks.", 10m, "Nature", LekkiConservationName),
                        new ItemSpec("Afternoon", "Trampolines & Go-Karts at Upbeat", "Go-kart races were ₦6,000 for 10 minutes in October 2026; trampoline prices weren't published. Buy tickets on the Upbeat app at weekends.", 12m, "Fun", UpbeatName),
                        new ItemSpec("Afternoon", "Treats at Milk and Honey", "Milkshakes and pastries on Admiralty Road, the same road as Upbeat.", 8m, "Treats", MilkHoneyName),
                        new ItemSpec("Afternoon", "Or: Farm City Lekki", "A farm day out for children, already on Hodrac.", 10m, "Optional", FarmCityName, true),
                        new ItemSpec("Afternoon", "Or: Seal Team Paintball (Groups)", "Paintball for older children and adults.", 20m, "Optional", SealTeamName, true),
                        new ItemSpec("Afternoon", "Or: Apapa Amusement Park (Budget)", "Rides paid one by one, with gate entry of ₦500 or free. Go early to beat the port traffic.", 5m, "Budget Swap", ApapaParkName, true),
                        new ItemSpec("Afternoon", "Or: Go Kartz by Immersia, Surulere", "Electric go-karts and VR at Leisure Mall. Book by WhatsApp.", 15m, "Optional", GoKartzName, true),
                    }),
                }),

            new("lagos-detty-culture", "Detty December Lagos: Culture, Shows & Slow Days",
                "Three slower days for culture, theatre and rest between the parties. Day 1 is Lagos Island: the J. Randle Centre for Yoruba Culture & History and the National Museum at Onikan, amala at Amoke Oge in Obalende, then live music and art at Freedom Park. Day 2 is Nike Art Gallery in Lekki, lunch at NOK by Alara, and a play at Terra Kulture. Day 3 starts with a massage at ORÍKÌ, then Fela's former home, the Kalakuta Republic Museum, and sunset on the Túraká rooftop.\n\nDecember at the J. Randle Centre: the Aso-Oke Festival (4-5 December), 'Lagos feat. Paris' with Adekunle Gold and Tayc (11 December), African Fashion Week (12-13 December), SPINALL's Èkó Groove (20 December) and Àríyá Village (23 December to 3 January). At Terra Kulture, 'I Wan Blow' runs on weekends until 13 December and 'ITORO! The Musical' opens on 26 December. Waje's 'The Unexpected Christmas' is at the National Arts Theatre on 20 December.\n\nGood to know: The J. Randle Centre is closed on Tuesdays and NOK on Mondays. Kalakuta is in Ikeja, on the mainland.\n\nWhere to stay: Four Points by Sheraton in Oniru; Misan Hotel and Shoregate cost less.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Yoruba history at the J. Randle Centre, Freedom Park, Nike Art Gallery, a play at Terra Kulture and Fela's Kalakuta: three slower culture days in Lagos.",
                "Culture Seekers & Couples",
                new[] { "2 Nights at Four Points by Sheraton (shared)", "J. Randle Centre & National Museum Entry", "Terra Kulture Show Ticket", "ORÍKÌ Massage", "Kalakuta Republic Museum", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, culture, history, museums, theatre, J. Randle Centre, John Randle Centre, Yoruba, Onikan, National Museum Lagos, Freedom Park, Amoke Oge, Nike Art Gallery, NOK by Alara, Terra Kulture, I Wan Blow, ITORO The Musical, ORÍKÌ Spa, Kalakuta Republic Museum, Fela, Túraká, Aso-Oke Festival, Lagos feat. Paris, Adekunle Gold, Tayc, African Fashion Week, SPINALL, Èkó Groove, Àríyá Village, Waje, The Unexpected Christmas",
                new[] { "Culture", "Art", "History", "Relaxed" },
                "2 nights at Four Points by Sheraton Lagos, Oniru (shared double; rate estimated). Alternatives: Misan Hotel or Shoregate Hotels",
                "Bolt, inDrive or LagRide between Lagos Island, Victoria Island, Lekki and Ikeja. Flights to Lagos are not included.",
                "J. Randle Centre, National Museum Lagos, Amoke Oge, Freedom Park, Nike Art Gallery, NOK by Alara, a Terra Kulture show, ORÍKÌ massage, Kalakuta Republic Museum and Túraká; optional December events at the J. Randle Centre",
                "Culture-Curious Traveler",
                new[]
                {
                    new DaySpec(1, "Lagos Island: Yoruba History & Freedom Park", With(Stays(Tier.Mid, 2, FourPointsName),
                        Rides(Tier.Mid, 3),
                        new ItemSpec("Morning", "J. Randle Centre for Yoruba Culture & History", "Adults ₦5,000, under-10s free; online tickets were sold out, so pay at the door. Open 10am to 6pm, closed Tuesday.", 4m, "Museum", JRandleName),
                        new ItemSpec("Morning", "National Museum Lagos", "Next door at Onikan.", 3m, "Museum", NationalMuseumName),
                        new ItemSpec("Afternoon", "Amala at Amoke Oge, Obalende", "The neater of the Amoke Oge branches, a short ride from Onikan. Open Tuesday to Sunday.", 4m, "Buka Lunch", AmokeOgeName),
                        new ItemSpec("Evening", "Freedom Park Lagos", "Live music and art in the former colonial prison on Lagos Island.", 5m, "Live Music", FreedomParkName),
                        new ItemSpec("Evening", "Or: An Evening Event at the J. Randle Centre", "Check the December programme: 'Lagos feat. Paris' on 11 December, African Fashion Week on 12-13 December, SPINALL's Èkó Groove on 20 December, or Àríyá Village from 23 December.", 20m, "December Events", JRandleName, true))),
                    new DaySpec(2, "Nike Art Gallery, NOK & Terra Kulture", new[]
                    {
                        new ItemSpec("Morning", "Nike Art Gallery", "Several floors of Nigerian art in Lekki.", 0m, "Art", NikeGalleryName),
                        new ItemSpec("Afternoon", "Lunch at NOK by Alara", "Contemporary African food on Akin Olugbade Street. Closed Monday.", 33m, "Lunch", NokName),
                        new ItemSpec("Evening", "A Play at Terra Kulture", "'I Wan Blow' on weekends until 13 December (₦25,000-₦50,000) or 'ITORO! The Musical' from 26 December (₦40,000-₦120,000 plus VAT). Eat at the Terra Kulture restaurant before the show.", 30m, "Theatre", TerraKultureName),
                        new ItemSpec("Evening", "Or: Sunday 20 December · Waje, The Unexpected Christmas", "At the National Arts Theatre, Iganmu. Tickets on Tix.Africa.", 20m, "20 December", null, true),
                    }),
                    new DaySpec(3, "ORÍKÌ, Kalakuta & a Túraká Sunset", new[]
                    {
                        new ItemSpec("Morning", "Massage at ORÍKÌ Spa", "An hour's massage to reset. Prices weren't published, so this is an estimate.", 60m, "Spa", OrikiName),
                        new ItemSpec("Afternoon", "Kalakuta Republic Museum", "Fela Kuti's former home in Ikeja, on the mainland.", 5m, "Music History", KalakutaName),
                        new ItemSpec("Evening", "Sunset at Túraká", "Drinks and dinner on the EbonyLife Place rooftop.", 30m, "Sunset", TurakaName),
                    }),
                }),

            new("lagos-detty-festival-week", "Detty December Lagos: Festival Week, 20-26 December",
                "Seven days at the busiest point of the season, from Sunday 20 to Saturday 26 December 2026, staying at Eko Hotels & Suites so you can walk to the Flytime shows at the Eko Convention Centre. The plan: House of R&B with Brandy (20 December), Rhythm Unplugged (21 December), the first night of Flytime Fest with Latto, Sexyy Red and A Boogie Wit da Hoodie (22 December), a dinner show at The Library (23 December), DJ Tunez's Christmas Eve special and Tungba Christmas at the Detty December Village in Ilubirin (24 and 25 December), and a Boxing Day at Jara Beach Resort. Afternoons are for beaches and long lunches.\n\nAlternatives on the same nights: Asake at Oasis Ground (20 December, general admission ₦100,000), Lauryn Hill at Detty December Fest (21 December), ICONIQ Fest at Lekki Coliseum (19-23 December), the later Flytime Fest nights (23-24 December), Flytime Circle (25 December) and 'ITORO! The Musical' at Terra Kulture from 26 December. Adekunle Gold's 'The Greatest Showman' is on 26 December, but the venue hadn't been confirmed.\n\nPrices: Flytime hadn't published 2026 prices on 1 December, so their costs here are estimates. Detty December Fest's Christmas nights were ₦25,000 for general access, ₦75,000-₦80,000 for Golden Circle and ₦150,000 for VIP, plus VAT. " + TicketAdvice + "\n\nChristmas Day: Many standalone restaurants, malls and banks close, while hotels stay open. Roads are quietest on the 25th and busiest around the venues from the 24th to the 27th.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Brandy, Rhythm Unplugged, Flytime Fest, Christmas Eve and Tungba Christmas at the Detty December Village, then Boxing Day at the beach: festival week in Lagos.",
                "Friends",
                new[] { "6 Nights at Eko Hotels & Suites (shared)", "House of R&B, Rhythm Unplugged and Flytime Fest Tickets (estimated)", "Detty December Fest Christmas Eve and Tungba Christmas Tickets", "Jara Day Pass on Boxing Day", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, festivals, concerts, Flytime, Flytime Fest, Eko Convention Centre, Eko Hotels, House of R&B, Brandy, Rhythm Unplugged, Latto, Sexyy Red, A Boogie, Flytime Circle, Detty December Fest, Detty December Village, Ilubirin, DJ Tunez, Christmas Eve, Tungba Christmas, Lauryn Hill, Asake, Future Fest, Oasis Ground, ICONIQ Fest, Lekki Coliseum, Boxing Day, Jara Beach Resort, ITORO, Terra Kulture, Adekunle Gold, The Library Lagos",
                new[] { "Music", "Festival", "Party", "Friends" },
                "6 nights at Eko Hotels & Suites, Victoria Island (shared double; December rate estimated from 2025 prices)",
                "Walk to the Eko Convention Centre; Bolt, inDrive or LagRide elsewhere, with heavy traffic around venues from 24 to 27 December. Flights to Lagos are not included.",
                "House of R&B, Rhythm Unplugged, Flytime Fest night one, The Library dinner show, Detty December Fest Christmas Eve and Tungba Christmas, SOL Beach, NOK by Alara, Hakuna Matata and a Jara day pass; optional Asake, Lauryn Hill, ICONIQ Fest, Flytime Fest nights two and three, Flytime Circle and ITORO!",
                "Music Lover",
                new[]
                {
                    new DaySpec(1, "Sunday 20 December · Arrive & House of R&B", With(Stays(Tier.Luxury, 6),
                        Rides(Tier.Mid, 7),
                        new ItemSpec("Afternoon", "Brunch at Cafeteria Nigeria", "All-day American brunch on Akin Adesola Street.", 20m, "Brunch", CafeteriaName),
                        new ItemSpec("Evening", "Flytime: House of R&B with Brandy", "At the Eko Convention Centre. 2026 prices weren't published when we checked, so this is an estimate.", 67m, "20 December", EkoName),
                        new ItemSpec("Evening", "Or: Asake, M$NEY in Lagos (Future Fest)", "At Oasis Ground, Coastal Road, Victoria Island. General admission ₦100,000, bleachers ₦200,000, VIP ₦250,000.", 67m, "20 December", null, true))),
                    new DaySpec(2, "Monday 21 December · Beach & Rhythm Unplugged", new[]
                    {
                        new ItemSpec("Afternoon", "SOL Beach by BoxMall", "An easy beach afternoon on Elegushi. Gate fee ₦5,000-₦10,000.", 15m, "Beach", SolName),
                        new ItemSpec("Evening", "Flytime: Rhythm Unplugged", "At the Eko Convention Centre. The price is an estimate.", 67m, "21 December", EkoName),
                        new ItemSpec("Evening", "Or: Lauryn Hill at Detty December Fest", "At the Detty December Village, Ilubirin. Tickets on DOT TIX; the price here is an estimate.", 40m, "21 December", null, true),
                        new ItemSpec("Evening", "Or: Obi's House at Hakuna Matata", "DJ Obi's Monday party.", 25m, "21 December", HakunaName, true),
                    }),
                    new DaySpec(3, "Tuesday 22 December · Flytime Fest, Night One", new[]
                    {
                        new ItemSpec("Afternoon", "Lunch at NOK by Alara", "Amala or the grill menu in Victoria Island.", 33m, "Lunch", NokName),
                        new ItemSpec("Evening", "Flytime Fest: Latto, Sexyy Red & A Boogie Wit da Hoodie", "At the Eko Convention Centre. The price is an estimate.", 67m, "22 December", EkoName),
                        new ItemSpec("Evening", "Or: ICONIQ Fest at Lekki Coliseum", "BNXN, Fola, Oxlade, Ruger and Mr P across 19-23 December. Prices hadn't been announced.", 40m, "19-23 December", null, true),
                    }),
                    new DaySpec(4, "Wednesday 23 December · Àríyá Village & The Library", new[]
                    {
                        new ItemSpec("Afternoon", "Àríyá Village at the J. Randle Centre", "The holiday event at the Yoruba culture centre opens today and runs to 3 January. Museum entry is ₦5,000; the event may cost extra.", 10m, "23 December", JRandleName),
                        new ItemSpec("Evening", "Dinner & Show at The Library Lagos", "Staged shows during dinner, then an afterparty.", 55m, "Dinner Show", LibraryName),
                        new ItemSpec("Evening", "Or: Flytime Fest, Night Two", "Line-up not announced when we checked. The price is an estimate.", 67m, "23 December", EkoName, true),
                    }),
                    new DaySpec(5, "Thursday 24 December · Christmas Eve", new[]
                    {
                        new ItemSpec("Afternoon", "Hakuna Matata Theme Park", "Inflatables at Eko Atlantic, ₦50,000 per person, sold at the gate.", 33m, "Fun", HakunaName),
                        new ItemSpec("Evening", "DJ Tunez & Friends: Christmas Eve Special", "At the Detty December Village, Ilubirin. General access ₦25,000, Golden Circle ₦75,000, VIP ₦150,000, plus VAT, on DOT TIX.", 18m, "24 December", null),
                        new ItemSpec("Evening", "Or: Flytime Fest, Night Three", "Line-up not announced when we checked. The price is an estimate.", 67m, "24 December", EkoName, true),
                    }),
                    new DaySpec(6, "Friday 25 December · Christmas Day & Tungba", new[]
                    {
                        new ItemSpec("Morning", "Christmas Morning", "Church or a slow breakfast at the hotel. Many restaurants, malls and banks are closed today, but hotels stay open.", 0m, "Christmas"),
                        new ItemSpec("Afternoon", "Christmas Lunch at Eko Hotels & Suites", "Choose from the hotel's restaurants, such as the Sky Restaurant or Lagoon Breeze. Book ahead; this is an estimate.", 40m, "Christmas Lunch", EkoName),
                        new ItemSpec("Evening", "6:00 PM · Tungba Christmas at Detty December Fest", "At the Detty December Village, Ilubirin. General access ₦25,000, Golden Circle ₦80,000, VIP ₦150,000, plus VAT, on DOT TIX.", 18m, "25 December", null),
                        new ItemSpec("Evening", "Or: Flytime Circle", "Flytime's new Christmas Day concert at the Eko Convention Centre. The line-up and price hadn't been published.", 67m, "25 December", EkoName, true),
                    }),
                    new DaySpec(7, "Saturday 26 December · Boxing Day at the Beach", new[]
                    {
                        new ItemSpec("Morning", "Drive East to Jara Beach Resort", "Boxing Day is the busiest beach day of the year, so book the day pass well ahead and leave early.", 0m, "Road Trip"),
                        new ItemSpec("Afternoon", "Day Pass at Jara Beach Resort", "Weekend day passes were ₦70,000 with alcohol or ₦50,000 without, food included.", 47m, "Boxing Day", JaraName),
                        new ItemSpec("Evening", "Or: Opening Week of 'ITORO! The Musical'", "At Terra Kulture Arena from 26 December, ₦40,000-₦120,000 plus VAT.", 27m, "26 December", TerraKultureName, true),
                        new ItemSpec("Evening", "Or: Adekunle Gold, The Greatest Showman", "A black-tie show with the MUSON Orchestra on 26 December. The venue hadn't been confirmed; check the artist's pages.", 40m, "26 December", null, true),
                    }),
                }),

            // ═══════════════════════════════════════════════════════════════════
            //  Mixed itineraries by budget
            // ═══════════════════════════════════════════════════════════════════

            new("lagos-detty-budget-3-days", "Detty December on a Budget: 3 Days in Lagos",
                "Three full days of Detty December for about US$100-$150 a day each, before flights. It mixes free and cheap culture, a beach day by shared boat, local food and one big night out. Day 1 is Lekki: Nike Art Gallery, the Lekki Arts & Crafts Market, amala at Àkànkè Àlàmàlà and sunset at SOL Beach. Day 2 is the canopy walk at Lekki Conservation Centre, pastries at Milk and Honey, and the cheapest ticket for a Detty December Fest night at Ilubirin. Day 3 is a shared boat to Tarkwa Bay, the J. Randle Centre and amala at Amoke Oge, then live music at Freedom Park.\n\nSaving money: Stay on the mainland at Yankee by Lustro in Yaba, share rides, and take shared boats from Five Cowries or the CMS jetty (about ₦2,000-₦4,000 each way in 2026 guides). Detty December Fest general access was ₦25,000 plus VAT on its Christmas nights, and Pressure Haus in Ikeja on 5 December started at ₦10,000. Upbeat's go-karts are ₦6,000 a race.\n\n" + GettingAround + "\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "Art in Lekki, a canopy walk, Tarkwa Bay by shared boat, buka amala and one big concert night: three Detty December days on a budget.",
                "Friends & Solo Travellers",
                new[] { "2 Nights at Yankee by Lustro (shared)", "Lekki Conservation Centre Entry", "One Detty December Fest Ticket (general access)", "Shared Boat to Tarkwa Bay", "Ride-Hailing and Boat Budget" },
                "Lagos, Detty December, December 2026, budget, cheap, affordable, Nike Art Gallery, Lekki Arts & Crafts Market, Àkànkè Àlàmàlà, amala, SOL Beach, Lekki Conservation Centre, canopy walk, Milk and Honey, Detty December Fest, Ilubirin, Tarkwa Bay, shared boat, Five Cowries, J. Randle Centre, Amoke Oge, Freedom Park, Pressure Haus, Upbeat go-kart, Yankee by Lustro, Yaba",
                new[] { "Budget", "Culture", "Beach", "Music" },
                "2 nights at Yankee by Lustro, Yaba (shared studio). Alternative: Misan Hotel, Lekki Phase 1",
                "Shared rides on Bolt, inDrive or LagRide and a shared boat to Tarkwa Bay. Flights to Lagos are not included.",
                "Nike Art Gallery, Lekki Arts & Crafts Market, SOL Beach, Lekki Conservation Centre, a Detty December Fest night, Tarkwa Bay, the J. Randle Centre and Freedom Park; optional Pressure Haus and Upbeat go-karts",
                "Budget Explorer",
                new[]
                {
                    new DaySpec(1, "Art, Crafts & a Lekki Sunset", With(Stays(Tier.Budget, 2),
                        Rides(Tier.Budget, 3),
                        new ItemSpec("Morning", "Nike Art Gallery", "Free to walk around several floors of Nigerian art.", 0m, "Free", NikeGalleryName),
                        new ItemSpec("Afternoon", "Lekki Arts & Crafts Market", "Browse and bargain for adire, beads and carvings.", 5m, "Market", LekkiMarketName),
                        new ItemSpec("Afternoon", "Amala at Àkànkè Àlàmàlà", "Amala Special was ₦6,000 in 2025 at Ibile Foods on Admiralty Way. Call first to check the amala area is open.", 4m, "Cheap Eats", AkankeName),
                        new ItemSpec("Evening", "Sunset at SOL Beach by BoxMall", "Gate fee ₦5,000-₦10,000; loungers are free.", 7m, "Sunset", SolName))),
                    new DaySpec(2, "Canopy Walk & a Concert Night", new[]
                    {
                        new ItemSpec("Morning", "Lekki Conservation Centre Canopy Walk", "Go early, before the heat.", 10m, "Nature", LekkiConservationName),
                        new ItemSpec("Afternoon", "Pastries at Milk and Honey", "About ₦15,000 a head on Admiralty Road.", 8m, "Treat", MilkHoneyName),
                        new ItemSpec("Afternoon", "Or: Go-Kart Race at Upbeat", "₦6,000 for 10 minutes on Admiralty Road.", 4m, "Optional", UpbeatName, true),
                        new ItemSpec("Evening", "A Detty December Fest Night (General Access)", "Pick a night between 18 and 30 December at the Detty December Village, Ilubirin. General access was ₦25,000 plus VAT on the Christmas nights; buy on DOT TIX.", 18m, "Concert", null),
                        new ItemSpec("Evening", "Or: Saturday 5 December · Pressure Haus, Ikeja", "Niniola and Zinoleesky at Edmark Food Court from 5pm, with tickets from ₦10,000 listed by a blog.", 7m, "5 December", null, true),
                    }),
                    new DaySpec(3, "Tarkwa Bay & Lagos Island", new[]
                    {
                        new ItemSpec("Morning", "Shared Boat to Tarkwa Bay", "About ₦2,000-₦4,000 each way from Five Cowries or the CMS jetty, plus a small beach fee. Agree the return trip separately and wear the life jacket.", 8m, "Beach", TarkwaBayName),
                        new ItemSpec("Afternoon", "J. Randle Centre for Yoruba Culture & History", "Adults ₦5,000. Closed Tuesday.", 4m, "Museum", JRandleName),
                        new ItemSpec("Afternoon", "Amala at Amoke Oge, Obalende", "Buka prices, a short ride from Onikan.", 4m, "Buka", AmokeOgeName),
                        new ItemSpec("Evening", "Live Music at Freedom Park", "Music and art in the old colonial prison.", 5m, "Live Music", FreedomParkName),
                    }),
                }),

            new("lagos-detty-budget-week", "Detty December on a Budget: A Week in Lagos",
                "Seven days of Detty December on a tight budget, mixing culture, beaches, food and a couple of big nights out. You'll see Lekki's art and the canopy walk, Lagos Island's museums and Freedom Park, Fela's Kalakuta in Ikeja and Tarkwa Bay by shared boat. Food is mostly buka and casual spots, such as Amoke Oge, Ofada Boy, BFF Lagos and Àkànkè Àlàmàlà. The nights out are a play at Terra Kulture on its cheapest ticket and a Detty December Fest night at Ilubirin. Roller skating at Kriss Kross and go-karts at Upbeat break things up.\n\nDated extras: Pressure Haus in Ikeja on 5 December (from ₦10,000), the Amala & Palm Wine Festival in Surulere on Sunday 13 December, and Àríyá Village at the J. Randle Centre from 23 December.\n\nSaving money: Stay at Yankee by Lustro in Yaba, share rides and boats, eat at bukas and pick one or two ticketed nights.\n\n" + GettingAround + "\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "Museums, art, Tarkwa Bay, buka amala, skating and two big nights out: a full week of Detty December in Lagos on a budget.",
                "Friends & Solo Travellers",
                new[] { "6 Nights at Yankee by Lustro (shared)", "Museum and Park Entries", "Terra Kulture Show (cheapest ticket)", "One Detty December Fest Ticket (general access)", "Shared Boat to Tarkwa Bay", "Ride-Hailing and Boat Budget" },
                "Lagos, Detty December, December 2026, budget, cheap, a week in Lagos, Nike Art Gallery, Lekki Arts & Crafts Market, Lekki Conservation Centre, Upbeat, go-kart, J. Randle Centre, National Museum, Freedom Park, Amoke Oge, Tarkwa Bay, BFF Lagos, Kalakuta Republic Museum, Ofada Boy, Terra Kulture, I Wan Blow, Kriss Kross, Detty December Fest, Wave Beach, Àkànkè Àlàmàlà, Pressure Haus, Amala & Palm Wine Festival, Àríyá Village, Yankee by Lustro",
                new[] { "Budget", "Culture", "Food", "Music" },
                "6 nights at Yankee by Lustro, Yaba (shared studio). Alternative: Misan Hotel, Lekki Phase 1",
                "Shared rides on Bolt, inDrive or LagRide and a shared boat to Tarkwa Bay. Flights to Lagos are not included.",
                "Nike Art Gallery, Lekki Arts & Crafts Market, SOL Beach, Lekki Conservation Centre, Upbeat, the J. Randle Centre, National Museum, Freedom Park, Tarkwa Bay, BFF Lagos, Kalakuta, Ofada Boy, a Terra Kulture show, Kriss Kross, a Detty December Fest night and Wave Beach; optional Pressure Haus, the Amala & Palm Wine Festival and Àríyá Village",
                "Budget Explorer",
                new[]
                {
                    new DaySpec(1, "Lekki Art & a Beach Sunset", With(Stays(Tier.Budget, 6),
                        Rides(Tier.Budget, 7),
                        new ItemSpec("Morning", "Nike Art Gallery", "Free to walk around.", 0m, "Free", NikeGalleryName),
                        new ItemSpec("Afternoon", "Lekki Arts & Crafts Market", "Adire, beads and carvings; bargain hard.", 5m, "Market", LekkiMarketName),
                        new ItemSpec("Evening", "Sunset at SOL Beach by BoxMall", "Gate fee ₦5,000-₦10,000.", 7m, "Sunset", SolName))),
                    new DaySpec(2, "Canopy Walk & Go-Karts", new[]
                    {
                        new ItemSpec("Morning", "Lekki Conservation Centre", "The canopy walk, early in the day.", 10m, "Nature", LekkiConservationName),
                        new ItemSpec("Afternoon", "Go-Kart Race at Upbeat", "₦6,000 for 10 minutes.", 4m, "Fun", UpbeatName),
                        new ItemSpec("Evening", "Amala at Àkànkè Àlàmàlà", "Amala Special was ₦6,000 in 2025. Call first.", 4m, "Cheap Eats", AkankeName),
                    }),
                    new DaySpec(3, "Lagos Island History", new[]
                    {
                        new ItemSpec("Morning", "J. Randle Centre for Yoruba Culture & History", "Adults ₦5,000; closed Tuesday.", 4m, "Museum", JRandleName),
                        new ItemSpec("Morning", "National Museum Lagos", "Next door at Onikan.", 3m, "Museum", NationalMuseumName),
                        new ItemSpec("Afternoon", "Amala at Amoke Oge, Obalende", "Buka prices.", 4m, "Buka", AmokeOgeName),
                        new ItemSpec("Evening", "Freedom Park Lagos", "Live music and art.", 5m, "Live Music", FreedomParkName),
                    }),
                    new DaySpec(4, "Tarkwa Bay & a Mainland Night", new[]
                    {
                        new ItemSpec("Morning", "Shared Boat to Tarkwa Bay", "About ₦2,000-₦4,000 each way, plus a small beach fee. Wear the life jacket.", 8m, "Beach", TarkwaBayName),
                        new ItemSpec("Evening", "Platters & Karaoke at BFF Lagos", "The BFF Platter was ₦17,500 in 2025; share it.", 12m, "Night Out", BffName),
                    }),
                    new DaySpec(5, "Fela's Kalakuta, Ofada & a Play", new[]
                    {
                        new ItemSpec("Morning", "Kalakuta Republic Museum", "Fela Kuti's former home in Ikeja.", 5m, "Music History", KalakutaName),
                        new ItemSpec("Afternoon", "Ofada Rice at Ofada Boy", "Ofada and ayamase on Mba Street, Surulere.", 8m, "Local Favourite", OfadaBoyName),
                        new ItemSpec("Evening", "A Play at Terra Kulture (Cheapest Ticket)", "'I Wan Blow' tickets started at ₦25,000 (weekends until 13 December), and 'ITORO! The Musical' at ₦40,000 plus VAT from 26 December.", 17m, "Theatre", TerraKultureName),
                        new ItemSpec("Evening", "Or: Saturday 5 December · Pressure Haus, Ikeja", "Niniola and Zinoleesky at Edmark Food Court from 5pm.", 7m, "5 December", null, true),
                    }),
                    new DaySpec(6, "Skating & a Concert Night", new[]
                    {
                        new ItemSpec("Afternoon", "Roller Skating at Kriss Kross", "At the Federal Palace Hotel, Victoria Island.", 10m, "Skating", KrissKrossName),
                        new ItemSpec("Evening", "A Detty December Fest Night (General Access)", "At the Detty December Village, Ilubirin, between 18 and 30 December. General access was ₦25,000 plus VAT on the Christmas nights.", 18m, "Concert", null),
                        new ItemSpec("Evening", "Or: From 23 December · Àríyá Village", "The holiday event at the J. Randle Centre.", 6m, "23 December+", JRandleName, true),
                    }),
                    new DaySpec(7, "An Easy Last Day", new[]
                    {
                        new ItemSpec("Afternoon", "Wave Beach Lagos on a Weekday", "Entry is lower or free on weekdays.", 7m, "Beach", WaveName),
                        new ItemSpec("Afternoon", "Or: Sunday 13 December · Amala & Palm Wine Festival", "At The Stables, Surulere. Prices hadn't been announced.", 10m, "13 December", null, true),
                        new ItemSpec("Evening", "Farewell Amala at Àkànkè Àlàmàlà", "One more plate before you leave.", 4m, "Cheap Eats", AkankeName),
                    }),
                }),

            new("lagos-detty-weekend", "Detty December Weekend in Lagos: Friday to Sunday",
                "A mid-range weekend for people flying in on a Friday. Friday night is dinner at Yellow Chilli and the dinner show at ZAZA. Saturday is brunch at The Brunch Bar, an afternoon at SOL Beach (or KYMA for more), sunset drinks at Túraká and a concert night. Sunday is the Sunday at Ilashe beach party, then late food at Jay's Diner. If you can stay for Monday, Obi's House plays at Hakuna Matata on 7, 14, 21 and 28 December.\n\nWhich concert: On 18-30 December, Detty December Fest runs nightly at the Detty December Village, Ilubirin. On 20-25 December, Flytime is at the Eko Convention Centre. Asake plays Oasis Ground on 20 December, and Pressure Haus is in Ikeja on 5 December.\n\nWhere to stay: Misan Hotel in Lekki Phase 1, near the brunch spots and beach clubs; Four Points by Sheraton and Shoregate are alternatives.\n\n" + GettingAround + "\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "ZAZA on Friday, beach, sunset and a concert on Saturday, and Sunday at Ilashe: a Detty December weekend in Lagos.",
                "Friends & Couples",
                new[] { "2 Nights at Misan Hotel (shared)", "ZAZA Dinner-Show Entry", "SOL Beach Entry", "One Concert Ticket (estimated)", "Sunday at Ilashe Ticket", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, weekend, Friday to Sunday, Yellow Chilli, ZAZA Lagos, dinner show, The Brunch Bar, SOL Beach, KYMA Beach, Túraká, sunset, concert, Detty December Fest, Flytime, Asake, Pressure Haus, Sunday at Ilashe, Jay's Diner, Obi's House, Hakuna Matata, Misan Hotel",
                new[] { "Party", "Beach", "Food", "Music" },
                "2 nights at Misan Hotel, Lekki Phase 1 (shared double). Alternatives: Four Points by Sheraton or Shoregate Hotels",
                "Bolt, inDrive or LagRide; the Sunday at Ilashe boat was included in its 2025 tickets. Flights to Lagos are not included.",
                "Yellow Chilli, ZAZA dinner show, The Brunch Bar, SOL Beach, Túraká, a concert night, Sunday at Ilashe and Jay's Diner; optional KYMA, Cafe Verde and Obi's House",
                "Weekend Warrior",
                new[]
                {
                    new DaySpec(1, "Friday · Yellow Chilli & ZAZA", With(Stays(Tier.Mid, 2),
                        Rides(Tier.Mid, 3),
                        new ItemSpec("Afternoon", "Matcha at Cafe Verde", "A quiet hour after the flight, in Lekki Phase 1.", 8m, "Coffee", CafeVerdeName),
                        new ItemSpec("Evening", "Dinner at Yellow Chilli", "Jollof Fiesta and seafood okra in Victoria Island.", 15m, "Dinner", YellowChilliName),
                        new ItemSpec("Evening", "10:00 PM · Dinner Show at ZAZA Lagos", "Over-25s only, reservation only; entry about ₦15,000-₦25,000.", 35m, "Night Out", ZazaName))),
                    new DaySpec(2, "Saturday · Brunch, Beach, Sunset & a Concert", new[]
                    {
                        new ItemSpec("Morning", "Brunch at The Brunch Bar Lagos", "All-day brunch on Grace Anjous Drive.", 23m, "Brunch", BrunchBarName),
                        new ItemSpec("Afternoon", "SOL Beach by BoxMall", "Loungers and the adults' pool on Elegushi.", 15m, "Beach", SolName),
                        new ItemSpec("Afternoon", "Or: KYMA Beach Lagos", "A beach bed or casita at the dressier club along the same beach. Ask about the minimum spend.", 60m, "Upgrade", KymaName, true),
                        new ItemSpec("Evening", "Sunset Drinks at Túraká", "On the EbonyLife Place rooftop before the show.", 20m, "Sunset", TurakaName),
                        new ItemSpec("Evening", "A Concert Night", "Detty December Fest at Ilubirin (18-30 December), Flytime at the Eko Convention Centre (20-25 December) or Asake at Oasis Ground (20 December). The cost is an estimate for a general-admission ticket.", 40m, "Concert", null),
                    }),
                    new DaySpec(3, "Sunday · Ilashe & Jay's Diner", new[]
                    {
                        new ItemSpec("Afternoon", "Sunday at Ilashe", "Beach-house party with the boat included (₦70,000-₦100,000 in December 2025). Check the organiser's page for 2026 dates.", 67m, "Sunday Party", IlasheName),
                        new ItemSpec("Evening", "Late Food at Jay's Diner", "Creamy asun pasta at Falomo Square.", 12m, "Late Food", JaysName),
                        new ItemSpec("Evening", "Or: Monday · Obi's House at Hakuna Matata", "Staying on? DJ Obi's Monday party on 7, 14, 21 and 28 December.", 25m, "Mondays", HakunaName, true),
                    }),
                }),

            new("lagos-detty-first-timer", "First Time in Lagos for Detty December: 4 Days",
                "Four mid-range days for a first Detty December, with a bit of everything. Day 1 is culture: the J. Randle Centre, amala at Amoke Oge, then dinner and a play at Terra Kulture. Day 2 is the canopy walk at Lekki Conservation Centre, lunch at Mamatcha, an afternoon at Wave Beach and a night at Boho. Day 3 is Nike Art Gallery and the Lekki market, a go-kart race at Upbeat, lunch at NOK by Alara and a concert night. Day 4 is a shared boat to Tarkwa Bay and a farewell dinner at SLoW.\n\nWhich concert: Detty December Fest runs nightly at Ilubirin from 18 to 30 December, Flytime is at the Eko Convention Centre from 20 to 25 December, and ICONIQ Fest is at Lekki Coliseum from 19 to 23 December.\n\nWhere to stay: Four Points by Sheraton in Oniru, between Victoria Island and Lekki. Misan Hotel and Shoregate cost less.\n\n" + GettingAround + "\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "Yoruba history and a play, the canopy walk and a beach club, art, go-karts and a concert, then Tarkwa Bay: a first Detty December in Lagos.",
                "Friends & Couples",
                new[] { "3 Nights at Four Points by Sheraton (shared)", "J. Randle Centre and Terra Kulture Tickets", "Lekki Conservation Centre Entry", "One Concert Ticket (estimated)", "Shared Boat to Tarkwa Bay", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, first time in Lagos, first-timer, J. Randle Centre, Amoke Oge, amala, Terra Kulture, play, Lekki Conservation Centre, canopy walk, Mamatcha, Wave Beach, Boho, Nike Art Gallery, Lekki Arts & Crafts Market, Upbeat, go-kart, NOK by Alara, concert, Detty December Fest, Flytime, ICONIQ Fest, Tarkwa Bay, SLoW, Four Points by Sheraton",
                new[] { "Culture", "Beach", "Party", "Food" },
                "3 nights at Four Points by Sheraton Lagos, Oniru (shared double; rate estimated). Alternatives: Misan Hotel or Shoregate Hotels",
                "Bolt, inDrive or LagRide and a shared boat to Tarkwa Bay. Flights to Lagos are not included.",
                "J. Randle Centre, Amoke Oge, Terra Kulture, Lekki Conservation Centre, Mamatcha, Wave Beach, Boho, Nike Art Gallery, Lekki Arts & Crafts Market, Upbeat, NOK by Alara, a concert, Tarkwa Bay and SLoW",
                "First-Timer",
                new[]
                {
                    new DaySpec(1, "Culture Day & a Play", With(Stays(Tier.Mid, 3, FourPointsName),
                        Rides(Tier.Mid, 4),
                        new ItemSpec("Morning", "J. Randle Centre for Yoruba Culture & History", "Adults ₦5,000, under-10s free; closed Tuesday.", 4m, "Museum", JRandleName),
                        new ItemSpec("Afternoon", "Amala at Amoke Oge, Obalende", "Amala, gbegiri and ewedu at buka prices.", 4m, "Buka", AmokeOgeName),
                        new ItemSpec("Evening", "Dinner & a Play at Terra Kulture", "Nigerian food at the restaurant, then 'I Wan Blow' (weekends until 13 December, from ₦25,000) or 'ITORO! The Musical' (from 26 December, from ₦40,000 plus VAT).", 35m, "Theatre", TerraKultureName))),
                    new DaySpec(2, "Canopy Walk, Wave Beach & Boho", new[]
                    {
                        new ItemSpec("Morning", "Lekki Conservation Centre", "The canopy walk, early.", 10m, "Nature", LekkiConservationName),
                        new ItemSpec("Afternoon", "Lunch at Mamatcha", "Matcha and the Crowd Favourite Pizza on Fola Osibo Street.", 20m, "Lunch", MamatchaName),
                        new ItemSpec("Afternoon", "Wave Beach Lagos", "DJs on the sand from the afternoon.", 15m, "Beach Club", WaveName),
                        new ItemSpec("Evening", "Boho Lagos", "The speakeasy-style club on Akin Adesola Street, busiest from 1am.", 25m, "Club", BohoName),
                    }),
                    new DaySpec(3, "Art, Go-Karts, NOK & a Concert", new[]
                    {
                        new ItemSpec("Morning", "Nike Art Gallery", "Several floors of Nigerian art.", 0m, "Art", NikeGalleryName),
                        new ItemSpec("Morning", "Lekki Arts & Crafts Market", "Souvenirs and adire.", 10m, "Market", LekkiMarketName),
                        new ItemSpec("Afternoon", "Go-Kart Race at Upbeat", "₦6,000 for 10 minutes.", 4m, "Fun", UpbeatName),
                        new ItemSpec("Afternoon", "Lunch at NOK by Alara", "Try the amala everyone argues about. Closed Monday.", 33m, "Lunch", NokName),
                        new ItemSpec("Evening", "A Concert Night", "Detty December Fest, Flytime or ICONIQ Fest, depending on your dates. The cost is an estimate for a general-admission ticket.", 40m, "Concert", null),
                    }),
                    new DaySpec(4, "Tarkwa Bay & a Farewell Dinner", new[]
                    {
                        new ItemSpec("Morning", "Shared Boat to Tarkwa Bay", "About ₦2,000-₦4,000 each way; wear the life jacket.", 10m, "Beach", TarkwaBayName),
                        new ItemSpec("Evening", "Farewell Dinner at SLoW Lagos", "Book on +234 901 666 6660.", 25m, "Dinner", SlowName),
                    }),
                }),

            new("lagos-detty-christmas-new-year", "Christmas to New Year in Lagos: 9 Days",
                "Nine mid-range days from Christmas Eve to New Year's Day 2027, with a big night most evenings and slow days in between. The concerts: DJ Tunez's Christmas Eve special and Tungba Christmas at the Detty December Village in Ilubirin, 'ITORO! The Musical' at Terra Kulture, and Summer Walker at Detty December Fest. The slower days have a Boxing Day at Jara Beach Resort, Sunday at Ilashe, a massage at ORÍKÌ, Obi's House on 28 December, Àríyá Village at the J. Randle Centre, a dinner show at The Library and a quiet day in Lekki. New Year's Eve is a choice between The Countdown, a club night at CASA45 in Victoria Island, and the Crossover into 2027 service at The Liberty Church in Oniru. New Year's Day is a late brunch and an easy beach afternoon, with the Mainland Block Party that night if you have the energy.\n\nGood to know: On Christmas Day many standalone restaurants, malls and banks close, while hotels stay open. Detty December Fest ends on 30 December. We found no confirmed state fireworks show for New Year's Eve 2026; the 2025 edition was cancelled. On New Year's Eve, arrive early and allow three hours or more to get home after midnight.\n\nWhere to stay: Misan Hotel in Lekki Phase 1; Four Points by Sheraton or Shoregate as alternatives.\n\n" + GettingAround + "\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "Christmas Eve and Tungba Christmas at Ilubirin, Boxing Day at the beach, ITORO!, Summer Walker and a New Year's Eve countdown: nine days of Lagos over the holidays.",
                "Friends & Couples",
                new[] { "8 Nights at Misan Hotel (shared)", "Detty December Fest Christmas Eve, Tungba Christmas and Summer Walker Tickets", "ITORO! Ticket", "Jara Day Pass on Boxing Day", "New Year's Eve Party Ticket (estimated)", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, Christmas in Lagos, New Year in Lagos, New Year's Eve 2026, crossover, Christmas Eve, DJ Tunez, Tungba Christmas, Detty December Fest, Detty December Village, Ilubirin, Flytime Circle, Boxing Day, Jara Beach Resort, ITORO The Musical, Terra Kulture, Summer Walker, Sunday at Ilashe, ORÍKÌ Spa, Obi's House, Hakuna Matata, Àríyá Village, J. Randle Centre, The Library Lagos, The Countdown, CASA45, Liberty Church, Crossover into 2027, Mainland Block Party, Misan Hotel",
                new[] { "Festive", "Music", "Beach", "Party" },
                "8 nights at Misan Hotel, Lekki Phase 1 (shared double). Alternatives: Four Points by Sheraton or Shoregate Hotels",
                "Bolt, inDrive or LagRide, with fewer drivers on Christmas Day and New Year's Day. Flights to Lagos are not included.",
                "Detty December Fest Christmas Eve, Tungba Christmas and Summer Walker, Jara on Boxing Day, ITORO!, Sunday at Ilashe, ORÍKÌ, Obi's House, Àríyá Village, The Library, Lekki Conservation Centre, Upbeat and a New Year's Eve party; optional Flytime Fest, Flytime Circle, Young Thug, the Liberty Church crossover and the Mainland Block Party",
                "Festive Traveller",
                new[]
                {
                    new DaySpec(1, "Thursday 24 December · Arrive & Christmas Eve", With(Stays(Tier.Mid, 8),
                        Rides(Tier.Mid, 9),
                        new ItemSpec("Afternoon", "Pastries at Milk and Honey", "Coffee and a milkshake in Lekki Phase 1 after the flight.", 10m, "Arrival Treat", MilkHoneyName),
                        new ItemSpec("Evening", "DJ Tunez & Friends: Christmas Eve Special", "At the Detty December Village, Ilubirin. General access ₦25,000 plus VAT on DOT TIX.", 18m, "24 December", null),
                        new ItemSpec("Evening", "Or: Flytime Fest, Night Three", "At the Eko Convention Centre. The line-up and price weren't out when we checked; the cost is an estimate.", 67m, "24 December", EkoName, true))),
                    new DaySpec(2, "Friday 25 December · Christmas Day & Tungba", new[]
                    {
                        new ItemSpec("Morning", "Christmas Morning", "Church, or a slow breakfast at the hotel. Many restaurants and malls are shut today.", 0m, "Christmas"),
                        new ItemSpec("Afternoon", "Christmas Lunch at Eko Hotels & Suites", "Hotel restaurants stay open on Christmas Day. Book ahead; the cost is an estimate.", 40m, "Christmas Lunch", EkoName),
                        new ItemSpec("Evening", "6:00 PM · Tungba Christmas", "At the Detty December Village, Ilubirin. General access ₦25,000 plus VAT on DOT TIX.", 18m, "25 December", null),
                        new ItemSpec("Evening", "Or: Flytime Circle", "Flytime's Christmas Day concert at the Eko Convention Centre; the line-up and price hadn't been published.", 67m, "25 December", EkoName, true),
                    }),
                    new DaySpec(3, "Saturday 26 December · Boxing Day at Jara & ITORO!", new[]
                    {
                        new ItemSpec("Morning", "Drive East to Jara Beach Resort", "Book the day pass well ahead; Boxing Day is the busiest beach day of the year.", 0m, "Road Trip"),
                        new ItemSpec("Afternoon", "Day Pass at Jara Beach Resort", "Weekend passes were ₦70,000 with alcohol or ₦50,000 without, food included.", 47m, "Boxing Day", JaraName),
                        new ItemSpec("Evening", "'ITORO! The Musical' at Terra Kulture", "Opening week at the Terra Kulture Arena, ₦40,000-₦120,000 plus VAT. If you won't make it back from Jara in time, book a later date before 10 January.", 27m, "Theatre", TerraKultureName),
                    }),
                    new DaySpec(4, "Sunday 27 December · Ilashe & Summer Walker", new[]
                    {
                        new ItemSpec("Afternoon", "Sunday at Ilashe", "The beach-house party, with the boat included in its 2025 tickets (₦70,000-₦100,000). Check 2026 dates.", 67m, "Sunday Party", IlasheName),
                        new ItemSpec("Evening", "Summer Walker at Detty December Fest", "At the Detty December Village, Ilubirin. Tickets on DOT TIX; the cost is an estimate.", 40m, "27 December", null),
                    }),
                    new DaySpec(5, "Monday 28 December · Spa Day & Obi's House", new[]
                    {
                        new ItemSpec("Morning", "Massage at ORÍKÌ Spa", "Prices weren't published, so this is an estimate.", 60m, "Spa", OrikiName),
                        new ItemSpec("Afternoon", "Lunch at Cilantro Lagos", "Indian food on Musa Yar'Adua Street.", 20m, "Lunch", CilantroName),
                        new ItemSpec("Evening", "Obi's House at Hakuna Matata", "DJ Obi's Monday party at Eko Atlantic. The price wasn't published; the cost is an estimate.", 25m, "28 December", HakunaName),
                        new ItemSpec("Evening", "Or: Young Thug at Detty December Fest", "At the Detty December Village, Ilubirin. Tickets on DOT TIX; the cost is an estimate.", 40m, "28 December", null, true),
                    }),
                    new DaySpec(6, "Tuesday 29 December · Àríyá Village & The Library", new[]
                    {
                        new ItemSpec("Afternoon", "Àríyá Village at the J. Randle Centre", "The holiday event runs from 23 December to 3 January. Check opening hours; the museum itself is closed on Tuesdays.", 10m, "Àríyá Village", JRandleName),
                        new ItemSpec("Afternoon", "Amala at Amoke Oge, Obalende", "A buka lunch on Lagos Island.", 4m, "Buka", AmokeOgeName),
                        new ItemSpec("Evening", "Dinner & Show at The Library Lagos", "Open Wednesday to Sunday, so book it for tomorrow if needed. Sources give ₦40,000-₦100,000 per person.", 55m, "Dinner Show", LibraryName),
                    }),
                    new DaySpec(7, "Wednesday 30 December · A Quiet Lekki Day", new[]
                    {
                        new ItemSpec("Morning", "Lekki Conservation Centre", "The canopy walk before the heat.", 10m, "Nature", LekkiConservationName),
                        new ItemSpec("Afternoon", "Go-Kart Race at Upbeat", "₦6,000 for 10 minutes.", 4m, "Fun", UpbeatName),
                        new ItemSpec("Evening", "Dinner at SLoW Lagos", "Book ahead; it's the last night of Detty December Fest, so traffic will be heavy.", 25m, "Dinner", SlowName),
                    }),
                    new DaySpec(8, "Thursday 31 December · New Year's Eve", new[]
                    {
                        new ItemSpec("Afternoon", "Brunch at The Brunch Bar Lagos", "A late brunch and an easy afternoon before the night.", 23m, "Brunch", BrunchBarName),
                        new ItemSpec("Evening", "10:00 PM · The Countdown at CASA45", "Lituation Events' New Year's Eve club night at 35 Adeola Odeku Street, Victoria Island, until 5am. Prices are shown only at checkout on Eventbrite; the cost here is an estimate.", 40m, "New Year's Eve", null),
                        new ItemSpec("Evening", "Or: 8:00 PM · Crossover into 2027, The Liberty Church", "A crossover service with Adeyinka Alaseyori and Judikay at Landmark Centre Annex, Water Corporation Drive, Oniru. Register on Eventbrite; it may be free.", 0m, "Crossover", null, true),
                    }),
                    new DaySpec(9, "Friday 1 January · New Year's Day", new[]
                    {
                        new ItemSpec("Afternoon", "Late Brunch at Art Cafe", "Pancakes or the American Brunch on the patio.", 22m, "Brunch", ArtCafeName),
                        new ItemSpec("Afternoon", "Recovery Afternoon at SOL Beach", "Loungers and the sea; there are fewer drivers on 1 January, so book your ride back.", 15m, "Beach", SolName),
                        new ItemSpec("Evening", "Or: Mainland Block Party, 'Mission 27k'", "8pm to 5am in Ikeja (venue to be announced), early-bird tickets from ₦7,500.", 5m, "1 January", null, true),
                    }),
                }),

            new("lagos-detty-luxury", "Luxury Detty December in Lagos: 4 Days",
                "Four days at the top end, with a car and driver throughout. Day 1 is a couples' massage at ORÍKÌ and the dinner show at The Library. Day 2 is a private boat to a beach house on Ilashe, then dinner at LYA in KYMA Beach Lagos. Day 3 is brunch at Amara By Delis and VIP tickets for a Detty December Fest night or Flytime. Day 4 is a day at Lobster Beach Resort, then dinner at SLoW and cocktails at OCTO. Mako, VANITI tables, Wakame and a night at Jara are optional extras.\n\nPrices at this level: Clubs and beach clubs don't publish minimum spends, and December VIP tables in Lagos run from about ₦500,000 to over ₦1,000,000. Detty December Fest's VIP tickets were ₦150,000 plus VAT on its Christmas nights. Private boats to Ilashe cost ₦600,000-₦950,000 for a group charter.\n\nWhere to stay: Eko Hotels & Suites in Victoria Island, next to the Flytime shows; Lobster Beach Resort, Jara and Pop Beach Club are the beach alternatives.\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "A couples' massage and The Library, a private boat to Ilashe, VIP concert tickets and Lobster Beach Resort, with a driver throughout: four luxury days in Lagos.",
                "Couples & Friends",
                new[] { "3 Nights at Eko Hotels & Suites (shared)", "Car with a Driver", "ORÍKÌ Couples' Massage", "Private Ilashe Beach-House Day", "VIP Concert Ticket", "Lobster Beach Resort Day" },
                "Lagos, Detty December, December 2026, luxury, VIP, premium, Eko Hotels & Suites, car with driver, ORÍKÌ Spa, couples massage, The Library Lagos, dinner show, Ilashe, private boat, beach house, La Manga, Sencillo, KYMA Beach, LYA, Amara By Delis, VIP tickets, Detty December Fest, Flytime, Lobster Beach Resort, SLoW, OCTO, Mako, VANITI, Wakame, Jara Beach Resort",
                new[] { "Luxury", "Romance", "Beach", "Music" },
                "3 nights at Eko Hotels & Suites, Victoria Island (shared double; December rate estimated). Alternatives: Lobster Beach Resort, Jara Beach Resort or Pop Beach Club",
                "A car with a driver for all four days and a private boat to Ilashe (shared cost). Flights to Lagos are not included.",
                "ORÍKÌ couples' massage, The Library dinner show, a private Ilashe beach-house day, LYA at KYMA, Amara By Delis, a VIP concert night, a Lobster Beach Resort day, SLoW and OCTO; optional Mako, VANITI and Wakame",
                "Luxury Traveller",
                new[]
                {
                    new DaySpec(1, "Spa & The Library", With(Stays(Tier.Luxury, 3),
                        Rides(Tier.Luxury, 4),
                        new ItemSpec("Afternoon", "Couples' Massage at ORÍKÌ Spa", "A package such as 'Euphoria for Two Spa Retreat'. Prices weren't published, so this is an estimate.", 100m, "Couples' Spa", OrikiName),
                        new ItemSpec("Evening", "Dinner & Show at The Library Lagos", "Open-fire steaks or the tomahawk during the show, then the afterparty. Book a good table on +234 903 943 0832.", 70m, "Dinner Show", LibraryName))),
                    new DaySpec(2, "A Private Beach House on Ilashe", new[]
                    {
                        new ItemSpec("Morning", "Private Boat to Ilashe", "Charter a boat from Ikoyi or Victoria Island (₦600,000-₦950,000 per boat in 2026, shared across your group). Life jackets are compulsory.", 100m, "Private Boat", IlasheName),
                        new ItemSpec("Afternoon", "Beach-House Day on Ilashe", "La Manga charged ₦600,000 for a couple's day in 2026; Sencillo, Havara and Aqualina suit bigger groups. Confirm what's included and the boat back before dark.", 200m, "Beach House", IlasheName),
                        new ItemSpec("Evening", "Dinner at LYA, KYMA Beach Lagos", "Back on land for dinner and the DJ set. Ask about the minimum spend when you book.", 80m, "Dinner", KymaName),
                    }),
                    new DaySpec(3, "Brunch & a VIP Concert Night", new[]
                    {
                        new ItemSpec("Morning", "Brunch at Amara By Delis", "Açaí bowls, salads and pastries in Victoria Island.", 35m, "Brunch", AmaraName),
                        new ItemSpec("Evening", "VIP Tickets: Detty December Fest or Flytime", "Detty December Fest VIP was ₦150,000 plus VAT on its Christmas nights; Flytime's 2026 VIP prices weren't published.", 110m, "VIP", null),
                        new ItemSpec("Evening", "Or: A Table at VANITI Lagos", "Book a table for the night's performer; minimum spends are quoted on request.", 200m, "Table", VanitiName, true),
                        new ItemSpec("Evening", "Or: Sundowners at Mako, Ikoyi", "A members-oriented lounge by the lagoon; ask about entry.", 50m, "Optional", MakoName, true),
                    }),
                    new DaySpec(4, "Lobster Beach Resort, SLoW & OCTO", new[]
                    {
                        new ItemSpec("Morning", "Lobster Beach Resort Day", "Beachfront at Museyo, with a massage, a horse ride or wine tasting booked through the resort.", 150m, "Beach Day", LobsterName),
                        new ItemSpec("Afternoon", "Or: Stay a Night at Jara Beach Resort", "All-inclusive at Museyo from ₦150,000 per adult, plus taxes.", 113m, "Optional", JaraName, true),
                        new ItemSpec("Evening", "Dinner at SLoW Lagos", "Back in Victoria Island for dinner at Temple Muse.", 35m, "Dinner", SlowName),
                        new ItemSpec("Evening", "Cocktails at OCTO Lagos", "Velvet booths and bottle service until 3am.", 45m, "Cocktails", OctoName),
                        new ItemSpec("Evening", "Or: Dinner at Wakame, Lagos Marriott Ikeja", "Pan-Asian dining on the mainland, Wednesday to Sunday.", 50m, "Optional", WakameName, true),
                    }),
                }),

            new("lagos-detty-vip-festival", "VIP Festival Week in Lagos: 20-26 December",
                "Our festival week from 20 to 26 December, at the luxury end. You stay in a suite at Eko Hotels & Suites, a short walk from Flytime at the Eko Convention Centre. A driver takes you everywhere else, and you buy VIP tickets for the shows. The nights are House of R&B with Brandy, Rhythm Unplugged, Flytime Fest's first night, the Christmas Eve special and Tungba Christmas at the Detty December Village, and 'ITORO! The Musical' on its top tier. Between the shows you have afternoons at KYMA, a massage at ORÍKÌ, a private beach house on Ilashe, a long Christmas lunch and a day at Lobster Beach Resort.\n\nPrices at this level: Flytime hadn't published 2026 prices when we checked, so VIP costs here are estimates. Detty December Fest VIP was ₦150,000 plus VAT on its Christmas nights. Asake's tables at Oasis Ground on 20 December ran from ₦10 million to ₦20 million. " + ClubTables + "\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "A suite at Eko, VIP tickets for Brandy, Rhythm Unplugged, Flytime Fest and Christmas at the Detty December Village, and beach days between: festival week at the top end.",
                "Couples & Friends",
                new[] { "6 Nights in an Eko Signature Suite (shared)", "Car with a Driver", "VIP Tickets for Six Shows (estimated)", "ORÍKÌ Spa Day", "Private Ilashe Beach-House Day", "Lobster Beach Resort Day" },
                "Lagos, Detty December, December 2026, VIP, luxury, festival week, Eko Hotels, Eko Signature, Eko Convention Centre, Flytime, House of R&B, Brandy, Rhythm Unplugged, Flytime Fest, Latto, Sexyy Red, A Boogie, Detty December Fest VIP, Christmas Eve, Tungba Christmas, ITORO The Musical, KYMA Beach, ORÍKÌ Spa, Ilashe, private boat, Lobster Beach Resort, The Library, SLoW, OCTO, Asake tables",
                new[] { "Luxury", "Music", "Festival", "Beach" },
                "6 nights in an Eko Signature suite, Eko Hotels & Suites (shared; ₦635,000 a night in 2025, December likely higher)",
                "A car with a driver for all seven days and a private boat to Ilashe. Flights to Lagos are not included.",
                "VIP tickets for House of R&B, Rhythm Unplugged, Flytime Fest night one, the Detty December Fest Christmas Eve special and Tungba Christmas, and ITORO!; KYMA, ORÍKÌ, a private Ilashe beach-house day, Christmas lunch, Lobster Beach Resort, The Library, SLoW and OCTO",
                "Luxury Traveller",
                new[]
                {
                    new DaySpec(1, "Sunday 20 December · House of R&B", new[]
                    {
                        new ItemSpec("Morning", "Check In: Eko Signature Suite, 6 nights", "An Eko Signature Club Suite was ₦635,000 a night in 2025; December costs more and books up early. Email reservation@ekohotels.com.", 1272m, "Your Base", EkoName),
                        Rides(Tier.Luxury, 7),
                        new ItemSpec("Evening", "VIP: House of R&B with Brandy", "At the Eko Convention Centre. VIP prices weren't published; this is an estimate.", 150m, "20 December", EkoName),
                        new ItemSpec("Evening", "Or: Asake, M$NEY in Lagos (VIP or VVIP)", "At Oasis Ground: VIP ₦250,000, VVIP ₦300,000, tables ₦10-20 million.", 200m, "20 December", null, true),
                    }),
                    new DaySpec(2, "Monday 21 December · KYMA & Rhythm Unplugged", new[]
                    {
                        new ItemSpec("Afternoon", "Casita at KYMA Beach Lagos", "A private casita for the afternoon; minimum spends are quoted when you book.", 120m, "Beach Club", KymaName),
                        new ItemSpec("Evening", "VIP: Rhythm Unplugged", "At the Eko Convention Centre. This is an estimate.", 150m, "21 December", EkoName),
                        new ItemSpec("Evening", "Or: Lauryn Hill at Detty December Fest (VIP)", "At the Detty December Village, Ilubirin.", 110m, "21 December", null, true),
                    }),
                    new DaySpec(3, "Tuesday 22 December · Spa & Flytime Fest", new[]
                    {
                        new ItemSpec("Afternoon", "Spa Afternoon at ORÍKÌ", "A long treatment or a couples' package. This is an estimate.", 100m, "Spa", OrikiName),
                        new ItemSpec("Evening", "VIP: Flytime Fest Night One", "Latto, Sexyy Red and A Boogie Wit da Hoodie at the Eko Convention Centre. This is an estimate.", 150m, "22 December", EkoName),
                    }),
                    new DaySpec(4, "Wednesday 23 December · Ilashe by Private Boat", new[]
                    {
                        new ItemSpec("Morning", "Private Boat & Beach House on Ilashe", "A charter boat (₦600,000-₦950,000) and a beach house for the day, such as La Manga (₦600,000 for a couple's day in 2026). Back before dark.", 300m, "Private Beach", IlasheName),
                        new ItemSpec("Evening", "Dinner at SLoW, then OCTO", "Dinner at Temple Muse and cocktails two doors along.", 80m, "Dinner", SlowName),
                        new ItemSpec("Evening", "Or: Flytime Fest Night Two (VIP)", "The line-up hadn't been announced. This is an estimate.", 150m, "23 December", EkoName, true),
                    }),
                    new DaySpec(5, "Thursday 24 December · Christmas Eve", new[]
                    {
                        new ItemSpec("Morning", "Brunch at Amara By Delis", "Pastries and smoothies in Victoria Island.", 35m, "Brunch", AmaraName),
                        new ItemSpec("Evening", "VIP: DJ Tunez & Friends Christmas Eve Special", "At the Detty December Village, Ilubirin. VIP ₦150,000 plus VAT on DOT TIX; tables on request.", 110m, "24 December", null),
                        new ItemSpec("Evening", "Or: Flytime Fest Night Three (VIP)", "At the Eko Convention Centre. This is an estimate.", 150m, "24 December", EkoName, true),
                    }),
                    new DaySpec(6, "Friday 25 December · Christmas Lunch & Tungba", new[]
                    {
                        new ItemSpec("Afternoon", "Christmas Lunch at the Sky Restaurant, Eko Hotels", "The penthouse restaurant at Eko. Book ahead; this is an estimate.", 80m, "Christmas Lunch", EkoName),
                        new ItemSpec("Evening", "VIP: Tungba Christmas", "At the Detty December Village, Ilubirin, from 6pm. VIP seating ₦150,000 plus VAT.", 110m, "25 December", null),
                        new ItemSpec("Evening", "Or: Flytime Circle", "Flytime's Christmas Day concert at the Eko Convention Centre; details hadn't been published.", 150m, "25 December", EkoName, true),
                    }),
                    new DaySpec(7, "Saturday 26 December · Lobster Beach & ITORO!", new[]
                    {
                        new ItemSpec("Morning", "Lobster Beach Resort Day", "A massage or horse ride by the sea at Museyo. Book ahead for Boxing Day.", 150m, "Beach Day", LobsterName),
                        new ItemSpec("Evening", "Top-Tier Seats for 'ITORO! The Musical'", "At the Terra Kulture Arena; the top tier was ₦120,000 plus VAT.", 85m, "Theatre", TerraKultureName),
                        new ItemSpec("Evening", "Or: Dinner & Show at The Library Lagos", "A dinner show and afterparty in Victoria Island.", 70m, "Optional", LibraryName, true),
                    }),
                }),

            new("lagos-detty-squad", "Squad Trip to Lagos for Detty December: 5 Days",
                "Five days for a group of friends, with something different every day so it isn't all clubbing. Day 1 is SOL Beach, then Boho and Jay's Diner. Day 2 is paintball at Seal Team, lunch at TKO, go-karts at Upbeat and a Wave Beach party. Day 3 is Sunday at Ilashe, then cocktails at OCTO. Day 4 is a mainland food day at Amoke Oge and Ofada Boy, with go-karts at Go Kartz by Immersia and a karaoke platter night at BFF Lagos. Day 5 is brunch, Hakuna Matata (it's ₦50,000 per person, children and adults alike) and a concert night. Obi's House on Mondays and the Mainland Block Party on New Year's Day are extras.\n\nGroups: Split tables, boats and platters to keep costs down, and book everything for the whole group in one booking. Agree how you'll get home before every night out.\n\nWhere to stay: Misan Hotel in Lekki Phase 1; Four Points by Sheraton or Shoregate are alternatives, or take a group stay at Pop Beach Club.\n\n" + GettingAround + "\n\n" + TicketAdvice + "\n\n" + PriceNote,
                "Paintball, go-karts, Sunday at Ilashe, a buka crawl and Hakuna Matata, with Boho, Wave Beach and a concert at night: five days for a squad.",
                "Friends",
                new[] { "4 Nights at Misan Hotel (shared)", "Seal Team Paintball", "Upbeat Go-Karts", "Sunday at Ilashe Ticket", "Hakuna Matata Entry", "One Concert Ticket (estimated)", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, squad trip, group trip, friends, SOL Beach, Boho, Jay's Diner, Seal Team Paintball, TKO, Upbeat, go-kart, Wave Beach, Sunday at Ilashe, OCTO, The GuestList, Amoke Oge, Ofada Boy, Go Kartz by Immersia, BFF Lagos, karaoke, The Brunch Bar, Hakuna Matata, concert, Detty December Fest, Obi's House, Mainland Block Party, Misan Hotel",
                new[] { "Friends", "Adventure", "Party", "Food" },
                "4 nights at Misan Hotel, Lekki Phase 1 (shared double). Alternatives: Four Points by Sheraton, Shoregate Hotels or a group stay at Pop Beach Club",
                "Bolt, inDrive or LagRide (book bigger cars for the group); the Sunday at Ilashe boat was included in its 2025 tickets. Flights to Lagos are not included.",
                "SOL Beach, Boho, Jay's Diner, Seal Team Paintball, TKO, Upbeat, Wave Beach, Sunday at Ilashe, OCTO, Amoke Oge, Ofada Boy, BFF Lagos, The Brunch Bar, Hakuna Matata and a concert night; optional The GuestList, Go Kartz by Immersia, Obi's House and the Mainland Block Party",
                "Social Butterfly",
                new[]
                {
                    new DaySpec(1, "Beach Afternoon & Boho", With(Stays(Tier.Mid, 4),
                        Rides(Tier.Mid, 5),
                        new ItemSpec("Afternoon", "SOL Beach by BoxMall", "Loungers, the pool and jet skis on Elegushi; gate fee ₦5,000-₦10,000.", 15m, "Beach", SolName),
                        new ItemSpec("Evening", "Boho Lagos", "Book through boholagos.com for the group; it's busiest from 1am.", 25m, "Club", BohoName),
                        new ItemSpec("Evening", "Late Food at Jay's Diner", "Wings, burgers and the creamy asun pasta.", 12m, "Late Food", JaysName))),
                    new DaySpec(2, "Paintball, Go-Karts & Wave Beach", new[]
                    {
                        new ItemSpec("Morning", "Seal Team Paintball", "A group paintball session in Victoria Island.", 20m, "Squad Activity", SealTeamName),
                        new ItemSpec("Afternoon", "Lunch at TKO Lagos", "Club sandwiches and cocktails in Lekki Phase 1.", 20m, "Lunch", TkoName),
                        new ItemSpec("Afternoon", "Go-Kart Races at Upbeat", "₦6,000 per 10-minute race; run a group final.", 8m, "Race", UpbeatName),
                        new ItemSpec("Evening", "Wave Beach Lagos Party", "DJs on the sand until late. Entry was about ₦10,000 at weekends in 2025.", 15m, "Beach Party", WaveName),
                    }),
                    new DaySpec(3, "Sunday at Ilashe & OCTO", new[]
                    {
                        new ItemSpec("Afternoon", "Sunday at Ilashe", "The beach-house party with the boat included (₦70,000-₦100,000 in December 2025; a VIP table of eight was ₦2.8 million). Check 2026 dates.", 67m, "Sunday Party", IlasheName),
                        new ItemSpec("Evening", "Cocktails at OCTO Lagos", "Book a lounge for the group on WhatsApp +234 909 822 2444.", 35m, "Cocktails", OctoName),
                        new ItemSpec("Evening", "Or: The GuestList (1am-6am)", "Invite-only, upstairs from Mr Panther.", 40m, "After-Hours", GuestListName, true),
                    }),
                    new DaySpec(4, "Mainland Food Day & BFF Karaoke", new[]
                    {
                        new ItemSpec("Morning", "Amala at Amoke Oge", "Buka amala at the Surulere or Onipanu branch.", 4m, "Buka", AmokeOgeName),
                        new ItemSpec("Afternoon", "Ofada Rice at Ofada Boy", "Ofada and ayamase on Mba Street, Surulere.", 8m, "Local Favourite", OfadaBoyName),
                        new ItemSpec("Afternoon", "Or: Go Kartz by Immersia", "Electric go-karts and VR at Leisure Mall, Surulere. Book by WhatsApp.", 15m, "Optional", GoKartzName, true),
                        new ItemSpec("Evening", "Platters & Karaoke at BFF Lagos", "Share the platters (₦17,500-₦30,000 in 2025) at Jibowu.", 15m, "Karaoke", BffName),
                    }),
                    new DaySpec(5, "Brunch, Hakuna Matata & a Concert", new[]
                    {
                        new ItemSpec("Morning", "Brunch at The Brunch Bar Lagos", "All-day brunch on Grace Anjous Drive.", 23m, "Brunch", BrunchBarName),
                        new ItemSpec("Afternoon", "Hakuna Matata Theme Park", "Inflatables for grown-ups too; ₦50,000 per person at the gate. Check it's open that day.", 33m, "Fun", HakunaName),
                        new ItemSpec("Evening", "A Concert Night", "Detty December Fest at Ilubirin (18-30 December), Flytime at the Eko Convention Centre (20-25 December) or ICONIQ Fest at Lekki Coliseum (19-23 December). The cost is an estimate for general admission.", 40m, "Concert", null),
                        new ItemSpec("Evening", "Or: Monday · Obi's House at Hakuna Matata", "DJ Obi's party on 7, 14, 21 and 28 December.", 25m, "Mondays", HakunaName, true),
                        new ItemSpec("Evening", "Or: 1 January · Mainland Block Party", "8pm to 5am in Ikeja, early-bird tickets from ₦7,500.", 5m, "New Year's Day", null, true),
                    }),
                }),

            new("lagos-detty-couples", "Couples' Detty December in Lagos: 3 Days",
                "Three days for couples who want the festive buzz and some time alone. Day 1 is matcha at Cafe Verde, a pottery class together, sunset at Túraká and dinner at SLoW. Day 2 is a couples' massage at ORÍKÌ, brunch at Amara By Delis, then a play at Terra Kulture and cocktails at OCTO. Day 3 drives to Museyo for a day and a night at Lobster Beach Resort, with horse riding or a massage by the sea. A day pass at Jara and dinner at Wakame are alternatives.\n\nPottery: We couldn't confirm pottery classes at Trib3, so book a session with Ablesworth Pottery in Ikoyi (@potterybyablesworth) or Clay of Lagos (@Clay_of_Lagos), and confirm the time and price when you book.\n\nWhere to stay: Two nights at Four Points by Sheraton in Oniru, then the last night in a beachfront loft at Lobster Beach Resort.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Pottery for two, a Túraká sunset, a couples' massage, a play and a night at Lobster Beach Resort: three days for couples in Lagos.",
                "Couples",
                new[] { "2 Nights at Four Points by Sheraton and 1 Night at Lobster Beach Resort (shared)", "Pottery Class for Two (estimated)", "ORÍKÌ Couples' Massage", "Terra Kulture Show Tickets", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, couples, romantic, date ideas, Cafe Verde, matcha, pottery class, Ablesworth Pottery, Clay of Lagos, Túraká, sunset, SLoW, ORÍKÌ Spa, couples massage, Amara By Delis, Terra Kulture, I Wan Blow, ITORO, OCTO, Lobster Beach Resort, horse riding, Jara Beach Resort, Wakame, Four Points by Sheraton",
                new[] { "Romance", "Relaxed", "Beach", "Culture" },
                "2 nights at Four Points by Sheraton Lagos, Oniru (rate estimated), then 1 night at Lobster Beach Resort (shared double)",
                "Bolt, inDrive or LagRide in the city, and a car to Museyo on Day 3. Flights to Lagos are not included.",
                "Cafe Verde, a pottery class, Túraká, SLoW, an ORÍKÌ couples' massage, Amara By Delis, a Terra Kulture play, OCTO and Lobster Beach Resort; optional Jara and Wakame",
                "Romantic",
                new[]
                {
                    new DaySpec(1, "Matcha, Pottery & a Túraká Sunset", With(Stays(Tier.Mid, 2, FourPointsName),
                        Rides(Tier.Mid, 3),
                        new ItemSpec("Morning", "Matcha at Cafe Verde", "A slow start on Adebisi Ogunniyi Crescent, Lekki Phase 1.", 8m, "Coffee", CafeVerdeName),
                        new ItemSpec("Afternoon", "Pottery Class for Two", "Book with Ablesworth Pottery in Ikoyi or Clay of Lagos in Lekki. Confirm the time and price when you book; the cost is an estimate.", 40m, "Date Idea"),
                        new ItemSpec("Evening", "6:00 PM · Sunset at Túraká", "Window seats on the EbonyLife Place rooftop.", 20m, "Sunset", TurakaName),
                        new ItemSpec("Evening", "Dinner at SLoW Lagos", "Charred seabream and gin and tonics at Temple Muse.", 30m, "Dinner", SlowName))),
                    new DaySpec(2, "Couples' Massage, a Play & OCTO", new[]
                    {
                        new ItemSpec("Morning", "Couples' Massage at ORÍKÌ Spa", "'Soul to Soul' or 'Just the Two of Us'. Prices weren't published, so this is an estimate.", 80m, "Couples' Spa", OrikiName),
                        new ItemSpec("Afternoon", "Brunch at Amara By Delis", "Açaí bowls and pastries on Karimu Kotun Street.", 35m, "Brunch", AmaraName),
                        new ItemSpec("Evening", "A Play at Terra Kulture", "'I Wan Blow' on weekends until 13 December (₦25,000-₦50,000) or 'ITORO! The Musical' from 26 December (₦40,000-₦120,000 plus VAT).", 30m, "Theatre", TerraKultureName),
                        new ItemSpec("Evening", "Cocktails at OCTO Lagos", "A booth in the speakeasy on Musa Yar'Adua Street.", 30m, "Cocktails", OctoName),
                    }),
                    new DaySpec(3, "A Day & Night at Lobster Beach Resort", new[]
                    {
                        new ItemSpec("Morning", "Drive to Museyo & Check In: Lobster Beach Resort, 1 night", "A one-bed beachfront loft for a couple was ₦350,000 a night on the resort's website. About an hour from Victoria Island.", 117m, "Beach Stay", LobsterName),
                        new ItemSpec("Afternoon", "Horse Ride or a Massage by the Sea", "Book activities through the resort; a July 2026 blog listed horse rides at ₦15,000 per person and a couples' massage at ₦130,000.", 45m, "By the Sea", LobsterName),
                        new ItemSpec("Afternoon", "Or: Day Pass at Jara Beach Resort", "The all-inclusive next door, ₦40,000-₦70,000 a day.", 40m, "Optional", JaraName, true),
                        new ItemSpec("Evening", "Sunset Dinner at the Resort", "Seafood or Nigerian dishes at Lobster's restaurant.", 30m, "Dinner", LobsterName),
                        new ItemSpec("Evening", "Or: Dinner at Wakame (If You Stay in the City)", "Pan-Asian dining at the Lagos Marriott Ikeja, Wednesday to Sunday.", 50m, "Optional", WakameName, true),
                    }),
                }),

            new("lagos-detty-family", "Family Detty December in Lagos: 4 Days",
                "Four days for families, with children's days that adults enjoy too, plus one evening out for the grown-ups. Day 1 is Hakuna Matata, lunch at Yellow Chilli and roller skating at Kriss Kross. Day 2 is the canopy walk at Lekki Conservation Centre, trampolines and go-karts at Upbeat, treats at Milk and Honey and an Indian dinner at Cilantro. Day 3 is Rufus & Bee and the J. Randle Centre (free for under-10s), then a Sichuan lunch by the pool at Shu Garden. Day 4 is a family day pass at Jara Beach Resort. Illusion Zone, Farm City Lekki and Apapa Amusement Park are there as swaps, and The Library or Túraká make a grown-ups' night out.\n\nGood to know: Hakuna Matata costs ₦50,000 for children and adults alike, at the gate only; check its opening days first. Jara's child day passes were ₦20,000 on weekdays and ₦35,000 at weekends. Christmas Day closes many restaurants and malls, so plan meals at the hotel.\n\nWhere to stay: Four Points by Sheraton in Oniru; Misan Hotel and Shoregate cost less.\n\n" + GettingAround + "\n\n" + PriceNote,
                "Hakuna Matata, skating, trampolines, the canopy walk and a family beach day at Jara: four Detty December days for families in Lagos.",
                "Families",
                new[] { "3 Nights at Four Points by Sheraton (shared)", "Hakuna Matata Entry", "Kriss Kross, Upbeat and Rufus & Bee", "Lekki Conservation Centre and J. Randle Centre", "Jara Family Day Pass", "Ride-Hailing Budget" },
                "Lagos, Detty December, December 2026, family, kids, children, Hakuna Matata Theme Park, Yellow Chilli, Kriss Kross Skating Rink, Lekki Conservation Centre, Upbeat Recreation Centre, trampoline, go-kart, Milk and Honey, Cilantro, Rufus & Bee, J. Randle Centre, Shu Garden, Jara Beach Resort, child day pass, Illusion Zone, Farm City Lekki, Apapa Amusement Park, Four Points by Sheraton",
                new[] { "Family", "Fun", "Beach", "Culture" },
                "3 nights at Four Points by Sheraton Lagos, Oniru (shared double; rate estimated). Alternatives: Misan Hotel or Shoregate Hotels",
                "Bolt, inDrive or LagRide, or a car with a driver for a family; a car to Museyo on Day 4. Flights to Lagos are not included.",
                "Hakuna Matata, Yellow Chilli, Kriss Kross, Lekki Conservation Centre, Upbeat, Milk and Honey, Cilantro, Rufus & Bee, the J. Randle Centre, Shu Garden and a Jara family day pass; optional Illusion Zone, Farm City Lekki, Apapa Amusement Park and a grown-ups' night at The Library or Túraká",
                "Family Adventurer",
                new[]
                {
                    new DaySpec(1, "Hakuna Matata & Skating", With(Stays(Tier.Mid, 3, FourPointsName),
                        Rides(Tier.Mid, 4),
                        new ItemSpec("Morning", "Hakuna Matata Theme Park", "Wet and dry inflatable zones; ₦50,000 per person, babies who can't walk free. Bring swimwear.", 33m, "Must-Do", HakunaName),
                        new ItemSpec("Afternoon", "Lunch at Yellow Chilli", "Jollof and pounded yam in Victoria Island.", 12m, "Family Lunch", YellowChilliName),
                        new ItemSpec("Afternoon", "Roller Skating at Kriss Kross", "At the Federal Palace Hotel; instructors help beginners.", 10m, "Skating", KrissKrossName))),
                    new DaySpec(2, "Canopy Walk, Trampolines & Cilantro", new[]
                    {
                        new ItemSpec("Morning", "Lekki Conservation Centre", "The canopy walk and boardwalks, early before the heat.", 10m, "Nature", LekkiConservationName),
                        new ItemSpec("Afternoon", "Trampolines & Go-Karts at Upbeat", "Go-karts ₦6,000 a race; trampoline prices weren't published.", 12m, "Fun", UpbeatName),
                        new ItemSpec("Afternoon", "Treats at Milk and Honey", "Milkshakes and pastries on Admiralty Road.", 8m, "Treats", MilkHoneyName),
                        new ItemSpec("Afternoon", "Or: Farm City Lekki", "A farm day out for children.", 10m, "Optional", FarmCityName, true),
                        new ItemSpec("Evening", "Family Dinner at Cilantro Lagos", "Butter chicken and naan; 5% service charge and taxes are added.", 20m, "Dinner", CilantroName),
                    }),
                    new DaySpec(3, "Rufus & Bee, J. Randle & Shu Garden", new[]
                    {
                        new ItemSpec("Morning", "Games at Rufus & Bee", "Games and food in Victoria Island.", 15m, "Games", RufusBeeName),
                        new ItemSpec("Morning", "Or: Illusion Zone", "Optical-illusion rooms for photos.", 10m, "Optional", IllusionZoneName, true),
                        new ItemSpec("Afternoon", "J. Randle Centre for Yoruba Culture & History", "Adults ₦5,000, under-10s free; closed Tuesday.", 4m, "Museum", JRandleName),
                        new ItemSpec("Afternoon", "Or: Apapa Amusement Park", "Cheap rides paid one by one; go early to beat port traffic.", 5m, "Budget Swap", ApapaParkName, true),
                        new ItemSpec("Evening", "Sichuan Dinner by the Pool at Shu Garden", "Dumplings and noodles in Ikeja GRA, ₦15,000-₦25,000 plus 17.5% tax.", 15m, "Dinner", ShuName),
                        new ItemSpec("Evening", "Or: Grown-Ups' Night at The Library Lagos", "Book a sitter and go for the dinner show.", 55m, "Adults Only", LibraryName, true),
                    }),
                    new DaySpec(4, "A Family Beach Day at Jara", new[]
                    {
                        new ItemSpec("Morning", "Drive East to Jara Beach Resort", "About an hour from Lekki Phase 1; leave early.", 0m, "Road Trip"),
                        new ItemSpec("Afternoon", "Family Day Pass at Jara Beach Resort", "Adults ₦40,000-₦70,000 and children ₦20,000-₦35,000 depending on the day, food included. Book ahead.", 35m, "Beach Day", JaraName),
                        new ItemSpec("Evening", "Or: Grown-Ups' Sunset at Túraká", "Drinks on the EbonyLife Place rooftop once you're back in the city.", 25m, "Adults Only", TurakaName, true),
                    }),
                }),
        };

        // ═══════════════════════════════════════════════════════════════════════
        //  Events (December 2026 – January 2027)
        // ═══════════════════════════════════════════════════════════════════════
        // Sources: atqnews.com Lagos December 2026 calendar; dettydecfest.com and tix.dot360.co (Detty December Fest);
        // eurweb.com and riotimesonline.com (Flytime); pulse.ng and dancehallmag.com (Future Fest, Detty December Fest);
        // iconiqfest.com; jrandlecentre.com/events; thisdaylive.com 2026-11-20 (Pressure Haus); terrakulture listings
        // (via DestinationsSeeder research); eventbrite.co.uk (NYE); riotimesonline.com (Mainland Block Party);
        // tix.africa (Waje); streamlinefeed.co.ke (Amala & Palm Wine Festival). Times are WAT. Where no start time was
        // published, the time is set to the evening and the description says to check.
        // Not seeded (unconfirmed venue or details): Adekunle Gold's 26 December show, Victony's Bonfire Experience,
        // Elite Fest, AfroJazz, Retro December, the Cubana carnival, any NYE fireworks and the South Social.

        private const string IlubirinVenue = "Detty December Village, Ilubirin";
        private const string IlubirinAddress = "Ilubirin Mixed Use Development, off Bourdillon Road, Lagos Island (by Ikoyi)";
        private const string DdfTickets = "https://tix.dot360.co/org/livespot/detty-december";
        private const string DdfSite = "https://dettydecfest.com/";

        private static EventSpec ObisHouse(int day) => new(
            $"Obi's House at Hakuna Matata, {day} December",
            WatToUtc(2026, 12, day, 21), null, HakunaName, null,
            "Hakuna Matata Theme Park, Eko Atlantic City, Ahmadu Bello Way, Victoria Island",
            "Obi's House", null, null, "Price not published",
            null, null, "https://obishouseglobal.com",
            "Obi's House is DJ Obi's Monday-night Afrobeats party, which started as a lockdown house party and now tours internationally. The Lagos State December 2026 calendar lists it at Hakuna Matata Theme Park. One other listing placed the Monday party at Shiro Lagos in Oniru, so check the organiser's pages before you go. The start time wasn't published.");

        private static readonly EventSpec[] Events =
        {
            new("Pressure Haus", WatToUtc(2026, 12, 5, 17), null, null,
                "Edmark Food Court, Edmark Plaza", "Adeniyi Jones, Ikeja (31B Aromire Avenue is a vendor address inside the plaza; unconfirmed)",
                "DefEar's Management and Ace Management", 1_000_000, 100_000_000,
                "Prices from a single blog, not confirmed by the organiser: ₦10,000 early bird to ₦1m for a table of 10",
                null, null, null,
                "A Detty December concert at the open-air Edmark Food Court in Ikeja, headlined by Niniola and Zinoleesky, with DJs Leezy Ace, Consequence, Shawn and Khizzo and the hypeman Crowd Kontroller. It starts at 5pm."),

            new("I Wan Blow at Terra Kulture", WatToUtc(2026, 11, 21, 18), WatToUtc(2026, 12, 13, 22), TerraKultureName, null,
                "Terra Kulture Lawn, Plot 1376 Tiamiyu Savage Street, Victoria Island",
                "Terra Kulture", 2_500_000, 5_000_000, "₦25,000, ₦35,000 or ₦50,000",
                null, null, null,
                "An interactive comedy on the Terra Kulture Lawn, running on weekends from 21 November to 13 December 2026, including 5, 6, 12 and 13 December. Check show times when you book."),

            new("ITORO! The Musical", WatToUtc(2026, 12, 26, 18), WatToUtc(2027, 1, 10, 22), TerraKultureName, null,
                "Terra Kulture Arena, Plot 1376 Tiamiyu Savage Street, Victoria Island",
                "Terra Kulture", 4_000_000, 12_000_000, "₦40,000, ₦80,000 or ₦120,000, plus VAT",
                null, null, null,
                "A musical at the 450-seat Terra Kulture Arena from 26 December 2026 to 10 January 2027. Check performance times when you book."),

            new("Aso-Oke Festival", WatToUtc(2026, 12, 4, 10), WatToUtc(2026, 12, 5, 18), JRandleName, null,
                "J. Randle Centre, Onikan Roundabout, Lagos Island",
                "J. Randle Centre / Lagos State", null, null, "Price not published",
                null, null, "https://www.jrandlecentre.com/events/",
                "A two-day festival of aso-oke, the handwoven Yoruba cloth, listed on the Lagos State December 2026 calendar at the J. Randle Centre."),

            new("Lagos feat. Paris Festival", WatToUtc(2026, 12, 11, 19), null, JRandleName, null,
                "J. Randle Centre, Onikan Roundabout, Lagos Island",
                "J. Randle Centre", null, null, "Price not published",
                null, null, "https://www.jrandlecentre.com/events/",
                "An evening festival linking Lagos and Paris, with an open-air finale headlined by Adekunle Gold and Tayc. It starts at 7pm."),

            new("African Fashion Week at J. Randle Centre", WatToUtc(2026, 12, 12, 12), WatToUtc(2026, 12, 13, 22), JRandleName, null,
                "J. Randle Centre, Onikan Roundabout, Lagos Island",
                "African Fashion Week", null, null, "Price not published",
                null, null, "https://www.jrandlecentre.com/events/",
                "Two days of African fashion shows at the J. Randle Centre, listed on the Lagos State December 2026 calendar. Check the schedule before you go."),

            new("Amala & Palm Wine Festival", WatToUtc(2026, 12, 13, 12), null, null,
                "The Stables, Surulere", "Surulere, Lagos (street address not published; the 2025 edition was at Stable Event Centre)",
                "Amala & Palm Wine Festival", null, null, "Ticket price not announced",
                null, null, null,
                "A food festival of amala and palm wine on Sunday 13 December 2026 in Surulere. The start time wasn't published."),

            new("Davido Lagos Concerts", WatToUtc(2026, 12, 17, 19), WatToUtc(2026, 12, 19, 23, 59), null,
                "Wole Soyinka Centre (National Theatre)", "National Theatre, Iganmu, Lagos",
                "Davido", null, null, "Price not published",
                null, null, null,
                "Davido plays three nights, 17 to 19 December 2026, at the Wole Soyinka Centre in Iganmu. Check his official pages for tickets and times."),

            new("Detty December Fest", WatToUtc(2026, 12, 18, 18), WatToUtc(2026, 12, 30, 23, 59), null,
                IlubirinVenue, IlubirinAddress,
                "Livespot", 2_500_000, 15_000_000,
                "Prices vary by night; the Christmas nights were ₦25,000 (general access) to ₦150,000 (VIP), plus VAT",
                null, DdfTickets, DdfSite,
                "A 13-night festival at the Detty December Village in Ilubirin, with three stages: the Detty Festival Stage, the Detty Pulse Stage and the Detty Village. Headline nights include Wizkid (18 December), Lauryn Hill (21 December), Summer Walker (27 December) and Young Thug (28 December). Tickets are sold only on DOT TIX. The organiser plans shuttles and ride-hailing partnerships but hadn't published parking details."),

            new("Detty December Fest: DJ Tunez & Friends Christmas Eve Special", WatToUtc(2026, 12, 24, 18), null, null,
                IlubirinVenue, IlubirinAddress,
                "Livespot", 2_500_000, 15_000_000,
                "General access ₦25,000, Golden Circle ₦75,000, VIP ₦150,000, plus VAT; tables on request",
                null, "https://tix.dot360.co/event/detty-december-festival-christmas-eve-special", DdfSite,
                "DJ Tunez and friends on the Detty Pulse Stage on Christmas Eve. The start time wasn't published."),

            new("Detty December Fest: Tungba Christmas", WatToUtc(2026, 12, 25, 18), null, null,
                IlubirinVenue, IlubirinAddress,
                "Livespot", 2_500_000, 15_000_000,
                "General access ₦25,000, Golden Circle ₦80,000, VIP seating ₦150,000, plus VAT",
                null, "https://tix.dot360.co/event/detty-december-festival-christmas-eve-special-copy", DdfSite,
                "A Christmas Day show of tungba and Yoruba party music on the Detty Pulse Stage, from 6pm."),

            new("Future Fest: Kaytranada", WatToUtc(2026, 12, 13, 19), null, null,
                "Oasis Ground", "Coastal Road, Victoria Island",
                "Future Fest", null, null, "Price not published",
                null, null, null,
                "Kaytranada at Oasis Ground on 13 December 2026, part of Future Fest '26. Check the organiser's pages for tickets and times."),

            new("Future Fest: YBNL The Reunion", WatToUtc(2026, 12, 18, 19), null, null,
                "Oasis Ground", "Coastal Road, Victoria Island",
                "Future Fest", null, null, "Price not published",
                null, null, null,
                "A YBNL reunion show at Oasis Ground on 18 December 2026, part of Future Fest '26."),

            new("Asake: M$NEY in Lagos", WatToUtc(2026, 12, 20, 19), null, null,
                "Oasis Ground", "Coastal Road, Victoria Island",
                "Future Fest", 10_000_000, 30_000_000,
                "General admission ₦100,000, bleachers ₦200,000, VIP ₦250,000, VVIP ₦300,000; tables ₦10m-₦20m",
                null, null, null,
                "Asake's Lagos show at Oasis Ground on 20 December 2026, part of Future Fest '26."),

            new("Flytime: House of R&B", WatToUtc(2026, 12, 20, 19), null, EkoName, null,
                "Eko Convention Centre, Eko Hotels & Suites, Plot 1415 Adetokunbo Ademola Street, Victoria Island",
                "Flytime", null, null, "2026 prices not published; Flytime has sold tickets through Cene",
                null, null, null,
                "An R&B night headlined by Brandy, opening Flytime's six nights at the Eko Convention Centre."),

            new("Flytime: Rhythm Unplugged", WatToUtc(2026, 12, 21, 19), null, EkoName, null,
                "Eko Convention Centre, Eko Hotels & Suites, Plot 1415 Adetokunbo Ademola Street, Victoria Island",
                "Flytime", null, null, "2026 prices not published",
                null, null, null,
                "Coca-Cola Rhythm Unplugged at the Eko Convention Centre. Lil Baby, Kehlani and Yung Miami were reported on the line-up."),

            new("Flytime Fest", WatToUtc(2026, 12, 22, 19), WatToUtc(2026, 12, 24, 23, 59), EkoName, null,
                "Eko Convention Centre, Eko Hotels & Suites, Plot 1415 Adetokunbo Ademola Street, Victoria Island",
                "Flytime", null, null, "2026 prices not published",
                null, null, null,
                "Three nights at the Eko Convention Centre. Latto, Sexyy Red and A Boogie Wit da Hoodie headline 22 December; the 23 and 24 December line-ups hadn't been announced on 1 December."),

            new("Flytime Circle", WatToUtc(2026, 12, 25, 19), null, EkoName, null,
                "Eko Convention Centre, Eko Hotels & Suites, Plot 1415 Adetokunbo Ademola Street, Victoria Island",
                "Flytime", null, null, "Line-up, time and price not yet published",
                null, null, null,
                "A new Christmas Day concert from Flytime for family and friends, closing its six nights at the Eko Convention Centre."),

            new("ICONIQ Fest Lagos", WatToUtc(2026, 12, 19, 19), WatToUtc(2026, 12, 23, 23, 59), null,
                "Lekki Coliseum", "Plot 14, Providence Street, off Admiralty Way, Lekki Phase 1",
                "ICONIQ Fest", null, null, "Tickets not yet on sale on 1 December",
                null, null, "https://www.iconiqfest.com/",
                "Five nights at Lekki Coliseum with BNXN, Fola, Oxlade, Ruger and Mr P."),

            new("Waje: The Unexpected Christmas", WatToUtc(2026, 12, 20, 18), null, null,
                "National Arts Theatre", "National Theatre, Iganmu, Lagos",
                "Waje", null, null, "See Tix.Africa for prices",
                null, "https://tix.africa/discover/theunexpectedchristmas", null,
                "A Christmas show by the singer Waje on Sunday 20 December 2026. Check the start time on the ticket page."),

            new("SPINALL's Èkó Groove", WatToUtc(2026, 12, 20, 18), null, JRandleName, null,
                "J. Randle Centre, Onikan Roundabout, Lagos Island",
                "SPINALL", null, null, "Price not published",
                null, null, "https://www.jrandlecentre.com/events/",
                "DJ SPINALL's Èkó Groove at the J. Randle Centre on 20 December 2026."),

            new("Àríyá Village at J. Randle Centre", WatToUtc(2026, 12, 23, 12), WatToUtc(2027, 1, 3, 22), JRandleName, null,
                "J. Randle Centre, Onikan Roundabout, Lagos Island",
                "J. Randle Centre", null, null, "Price not published; museum entry is ₦5,000 for adults",
                null, null, "https://www.jrandlecentre.com/events/",
                "A holiday village event at the J. Randle Centre from 23 December 2026 to 3 January 2027. Check daily opening times."),

            ObisHouse(7),
            ObisHouse(14),
            ObisHouse(21),
            ObisHouse(28),

            new("The Countdown: New Year's Eve at CASA45", WatToUtc(2026, 12, 31, 22), WatToUtc(2027, 1, 1, 5), null,
                "CASA45", "35 Adeola Odeku Street, Victoria Island",
                "Lituation Events", null, null, "Prices shown only at checkout on Eventbrite",
                null, "https://www.eventbrite.co.uk/e/the-countdown-new-years-eve-tickets-2004902387010", null,
                "A New Year's Eve club night with Afrobeats and amapiano, from 10pm to 5am."),

            new("Crossover into 2027: The Liberty Church", WatToUtc(2026, 12, 31, 20), null, null,
                "Landmark Centre Annex", "Plot 2 & 3, Water Corporation Drive, Oniru, Victoria Island",
                "The Liberty Church", null, null, "Registration on Eventbrite; may be free (not confirmed)",
                null, "https://www.eventbrite.co.uk/e/crossover-into-2027-lagos-new-years-eve-celebration-tickets-2003512829807", null,
                "A New Year's Eve crossover service with worship and a midnight countdown, from 8pm, with Adeyinka Alaseyori and Judikay."),

            new("Mainland Block Party: Mission 27k", WatToUtc(2027, 1, 1, 20), WatToUtc(2027, 1, 2, 5), null,
                "Venue to be announced, Ikeja", "Ikeja, Lagos",
                "Mainland Block Party", 750_000, 300_000_000,
                "Early bird from ₦7,500; tables ₦1m-₦3m",
                null, "https://mainlandblockparty.com/event/mainland-blockparty-mission-27k/", null,
                "The Mainland Block Party's New Year's Day edition, from 8pm to 5am in Ikeja. The venue hadn't been announced on 1 December."),
        };
    }
}
