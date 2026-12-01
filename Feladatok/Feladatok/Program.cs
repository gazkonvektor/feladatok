using Collections;

namespace Feladatok
{
    internal class Program
    {
       static void Main(string[] args)
        {
            /* 1. Filmek hosszát tároló lista
              * - hozz létre egy filmek hosszát (percben) tároló listát az alábbi film hosszakkal:
              *      89, 125, 215, 102, 378, 101, 101, 86, 97, 187
              * - írd ki konzolra az összes filmhosszat a listából
              

            List<int> filmHosszak = new List<int> { 89, 125, 215, 102, 378, 101, 101, 86, 97, 187 };

            Console.WriteLine($"A filmek hossza a listában: {filmHosszak}");

            //2. írd ki, hogy hány 'film' van a lsitában

            Console.WriteLine(filmHosszak.Count);

            //3. írd ki, hogy van-e 101 hosszú film a listában

            Console.WriteLine(filmHosszak.Contains(101));

            //4. töröld ki a 101 hosszú filmet a listából és ezután írd ki újra a lista tartalmát és hogy jelenleg hány film van a listában

            filmHosszak.Remove(101);
            Console.WriteLine($"A filmek hossza a listában: {filmHosszak}");
            Console.WriteLine($"A filmek száma a listában: {filmHosszak.Count}");



            //5. illeszd be a 2. helyre a '123' számot

            filmHosszak.Insert(1, 123);


            //6. keresd meg a '123' hosszú film indexét a listában és irasd ki a konzolra

            Console.WriteLine(filmHosszak.IndexOf(123));

            //7. amit a 6-os feladatban kaptál indexet: töröld ki a számot ezen az indexen


            filmHosszak.RemoveAt(filmHosszak.IndexOf(123));


            //8. irasd ki a listában lévő elemeket

            Console.WriteLine($"A filmek hossza a listában: {string.Join(", ", filmHosszak)}");

            //9. fordítsd meg a listában lévő elemek sorrendjét és írasd ki a konzolra újra a lista elemeit

            filmHosszak.Reverse();
            Console.WriteLine(filmHosszak);

            //10. rendezd növekvő sorrendbe a lista elemeit, és írd ki őkat a konzolra

            filmHosszak.Sort();
            Console.WriteLine($"A filmek hossza a listában: {filmHosszak}");


            Director jackson = new Director() { Name = "Jackson" };
            Director kurosawa = new Director() { Name = "Kurosawa" };
            Director scott = new Director() { Name = "Scott" };

            Movie abc = new Movie() { Title = "abc", Length = 123, Directo = jackson };
            Movie abcd = new Movie() { Title = "abcd", Length = 230, Directo = jackson };
            Movie samurai = new Movie() { Title = "samurai", Length = 89, Directo = kurosawa };
            Movie alien = new Movie() { Title = "alien", Length = 117, Directo = scott };
            Movie runner = new Movie() { Title = "runner", Length = 117, Directo = scott };

            List<Movie> movies = new List<Movie>() { abc, abcd, samurai, alien, runner };

            foreach (var movie in  movies)
            {
                Console.WriteLine(movie.Title);
            }

            int filmdb = movies.Count;
            Console.WriteLine(filmdb);
        */

        }
    }
}
