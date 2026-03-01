using System;
using System.Collections.Generic;
using System.Text;

namespace Zelda_Api.Enities
{
    internal class Items
    {
        public string id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public override string ToString()
        {
            return "\nItem: " + name + "\n" +
                   "Description: " + description;
        }
    }
}
