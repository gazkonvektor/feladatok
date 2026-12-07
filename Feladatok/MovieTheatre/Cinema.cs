using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class Cinema
    {

        public string Name { get; private set; }


        private int nrOfRooms;
        public int NrOfRooms
        {
            get
            {
                return nrOfRooms;
            }
            set
            {
                if (value >= 0)
                {
                    nrOfRooms = value;
                }
            }
        }

        public List<Movie> Movies { get; set; }
        public object Screenings { get; internal set; }
        public IEnumerable<object> ScreeningsAll { get; internal set; }

        public Cinema(string name, int nrOfRooms, List<Movie> movie)
        {
            Name = name; 
            NrOfRooms = nrOfRooms;
            Movies = movie;
        }

        public Cinema(string name, int nrOfRooms)
        {
            Name = name;
            NrOfRooms = nrOfRooms;
            Movies = new List<Movie>();
            
        }
       
        public void AddMovie(Movie movie)
        {
            Movies.Add(movie);
        }

        internal void AddMovieToScreen(int v, Movie action1)
        {
            throw new NotImplementedException();
        }

        internal void InitEmptyCinema()
        {
            throw new NotImplementedException();
        }
    }
}
