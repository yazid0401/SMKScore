using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Esemka_Store
{
    internal class IFrame
    {
        public static void SetBounds(Control Constraint, Control Component, float X, float Y, float Width, float Height, bool Constrained = true)
        {
            Component.SetBounds((int)(Constraint.Width * X + (Constrained ? -Width * X : 0)), (int)(Constraint.Height * Y + (Constrained ? -Height * Y : 0)), (int)Width, (int)Height);
        }
    }
}
