using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskk
{
    internal class task1
    {
        public string CustomSubstring(string text, int startindex)
        {
            string str = "";
            for (int i = startindex; i < text.Length; i++)
            {

                str += text[i];

            }
            return str;



        }
    }
}
