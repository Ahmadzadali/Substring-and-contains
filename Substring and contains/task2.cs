using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskk
{
    internal class task2
    {

        public bool CustomContains(string text1, string target)
        {
            for (int i = 0; i < text1.Length; i++)
            {
                for (int j = 0; j < target.Length; j++)
                {
                    if (text1[i] == target[j])
                    {
                        return true;
                    }
                }


            }
            return false;
        }
    }
}
