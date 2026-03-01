using System;
using System.Collections.Generic;
using System.Text;

namespace Zelda_Api.Enities
{
    internal class ApiResponse<T>
    {
        public List<T> Data { get; set; }
    }
}
