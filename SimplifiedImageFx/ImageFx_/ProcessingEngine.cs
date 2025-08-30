using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplifiedImageFx_.ImageFx_
{
    internal class ProcessingEngine
    {
        public void Run(Image image, List<(IEffect effect, int parameter)> effects)
        {
            foreach (var (effect, parameter) in effects)
            {
                effect.Apply(image, parameter);
            }
        }
    }
}
