using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game
{
    internal class Snake
    {
        public List<int> X { get; set; }
        public List<int> Y { get; set; }

        public Snake()
        {
            X = new List<int>();
            Y = new List<int>();
        }
    }
}
