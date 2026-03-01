using System;
using System.Collections.Generic;
using System.Text;

namespace Zelda_Api.Enities
{
    internal class Game
    {
        public string id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string developer { get; set; }
        public string publisher { get; set; }
        public string released_date { get; set; }

        public override string ToString()
        {
            return "\nGame: " + name + "\n" +
                   "Description: " + description + "\n" +
                   "Developer: " + developer + "\n" +
                   "Publisher: " + publisher + "\n" +
                   "Released Date: " + released_date;
        }
    }
}
