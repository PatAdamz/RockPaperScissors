using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissors
{
    public class Player
    {
        public List<Options> Selections { get; set; }
        private Options _selection; 
        public Player(string name) 
        {
            Name = name;
            Selections = new List<Options>();
        }
        public string Name { get; set; }
        public Options Selection
        {
            get
            {
                return _selection;
            }
            set
            {
                _selection = value;
                Selections.Add(value);
            }
        }

        public Options Weakness
        {
            get 
            { 
                switch(Selection)
                {
                    case Options.Rock:
                        return Options.Paper;
                    case Options.Paper:
                        return Options.Scissors;
                    case Options.Scissors:
                        return Options.Rock;
                    default:
                        return Options.Undefined;
                }
            }
        }

    }
}
