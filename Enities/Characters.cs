using System;
using System.Collections.Generic;
using System.Text;

namespace Zelda_Api.Enities
{
    internal class Characters
    {
        public string id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string gender { get; set; }
        public string race { get; set; }

        public override string ToString()
        {
            return "\nCharacter: " + name + "\n" +
                   "Description: " + description + "\n" +
                   "Gender: " + gender + "\n" +
                   "Race: " + race;
        }
    }
}
