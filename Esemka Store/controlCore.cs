using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Esemka_Store
{
    public static class controlCore
    {
        public static bool IsValidEmpty(Control parent)
        {
            foreach (TextBox c in parent.Controls.OfType<TextBox>())
            {
                if (c.Text == "" && c.Tag + "" != "[IGNORE]") return true;
            }


            return parent.Controls.OfType<RadioButton>().All(r => r.Checked == false);
        }
    } 
}
