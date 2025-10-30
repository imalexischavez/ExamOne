using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem1
{

    internal class FootBall_Players
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Position { get; set; }
        public string Team { get; set; }
        public int JerseyNumber { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public string Hometown { get; set; }

        public override string ToString()
        {
            return $"{LastName}, {FirstName} - {Team}";
        }

    }
}
