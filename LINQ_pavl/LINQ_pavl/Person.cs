using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_pavl
{
    internal class Person
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public int Age { get; set; }
        public int Weight { get; set; }

        public string FullName
        {
            get { return $"{LastName} {FirstName} {Patronymic}"; }
        }
    }
}
