using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplifiedImageFx_.ImageFx_
{
    internal class ResizeEffect : IEffect
    {
        string IEffect.Name => "Grayscale";

        public void Apply(Image image, int parameter = 0)
        {
            image.History.Add("Converted to grayscale");
        }
    }
}
