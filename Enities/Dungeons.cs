using System;
using System.Collections.Generic;
using System.Text;

namespace Zelda_Api.Enities
{
    internal class Dungeons
    {
        public string id { get; set; }
        public string name { get; set; }
        public string description { get; set; }

        public override string ToString()
        {
            return "\nDungeon: " + name + "\n" +
                   "Description: " + description;
        }
    }
}
