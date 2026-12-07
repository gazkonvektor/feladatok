
using MovieTheatre;

namespace Feladatok
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Movie action1 = new Movie("Action 1", 110, 2026);
            Movie action2 = new Movie("Action 2", 139, 2026);
            Movie comedy1 = new Movie("Comedy 1", 125, 2025);
            Movie comedy2 = new Movie("Comedy 2", 98, 1994);
            Movie historical1 = new Movie("Historical 1", 76, 2000);

            Cinema puskas = new Cinema("Puskas", 4);

            puskas.Movies.Add(action1);
            puskas.Movies.Add(action2);
            puskas.Movies.Add(comedy1);
            puskas.Movies.Add(comedy2);
            puskas.Movies.Add(historical1);

            Console.WriteLine(puskas.Movies.Count);

            Console.WriteLine(puskas.Movies.Contains(action1));

            Console.WriteLine(puskas.Movies[2].Title);

            Movie newMovie = new Movie("Drama 1", 120, 2024);

            puskas.Movies.Insert(2, newMovie);

            Console.WriteLine(puskas.Movies[2].Title);
            Console.WriteLine(puskas.Movies[3].Title);



            int hossz = puskas.Movies[0].Length;
            Movie leghosszabb = puskas.Movies[0];
            foreach (Movie m in puskas.Movies)
            {


               if( m.Length > hossz)
              {
                    hossz = m.Length;
                    leghosszabb = m;
                }
            }

            Console.WriteLine($"A leghosszabb film hossza {hossz}");

            int index = puskas.Movies.IndexOf(leghosszabb);


            Console.WriteLine(index);

            Console.WriteLine(leghosszabb.Title);



            //atlag

            

            int ossz = 0;
            foreach (Movie m in puskas.Movies)
            {
                ossz += m.Length;
            }
            Console.WriteLine(ossz / puskas.Movies.Count);



          /*  puskas.Screenings[1] = action1;
            puskas.Screenings[2] = action2;
            puskas.Screenings[3] = comedy1;
            puskas.Screenings[4] = comedy2;

            Console.WriteLine(puskas.Screenings.Count);

            foreach (int key in puskas.Screenings.Keys)
            {
                Console.WriteLine(key);
            }

            foreach (Movie movie in puskas.Screenings.Values)
            {
                Console.WriteLine(movie.Title);
            }

            Console.WriteLine(puskas.Screenings.ContainsKey(2));

            if (puskas.Screenings.ContainsKey(2))
            {
                Console.WriteLine(puskas.Screenings[2].Title);
            }

            foreach (var item in puskas.Screenings)
            {
                Console.WriteLine(item.Value.Title);
            }

            if (!puskas.Screenings.ContainsKey(6))
            {
                Movie adventure = new Movie("Adventure 1", 130, 2025);
                puskas.Screenings[6] = adventure;
            }

            int screeningMax = puskas.Screenings.Values.Max(m => m.Length);

            Console.WriteLine(screeningMax);

            Movie longestMovie = puskas.Screenings.Values.First(m => m.Length == screeningMax);

            Console.WriteLine(longestMovie.Title);

            Console.WriteLine(puskas.Screenings.Values.Average(m => m.Length));

            puskas.InitEmptyCinema();

            puskas.AddMovieToScreen(1, action1);
            puskas.AddMovieToScreen(2, action2);
            puskas.AddMovieToScreen(3, comedy1);
            puskas.AddMovieToScreen(4, comedy2);

            foreach (var room in puskas.ScreeningsAll)
            {
                Console.WriteLine(room.Key);

                foreach (Movie movie in room.Value)
                {
                    Console.WriteLine(movie.Title);
                }
            }*/

            Console.ReadKey();

        }
    }
}



