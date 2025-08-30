using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplifiedImageFx_.ImageFx_
{
    public class Image
    {
        public string Name { get; set; }
        public List<string> History { get; } = new List<string>();

        public Image(string name)
        {
            Name = name;
        }
    }
}
