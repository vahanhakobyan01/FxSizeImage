using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimplifiedImageFx_.ImageFx_
{
    public interface IEffect
    {
        string Name { get; }
        void Apply(Image image, int parameter = 0);

    }
}
