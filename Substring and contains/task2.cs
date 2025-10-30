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
            for (int i = 0; i < text1.Length-target.Length; i++)
            {
                int j;
                for (int j = 0; j < target.Length; j++)
                {
                    if (text1[i+j] != target[j])
                        break;
                }
                if(j==target.Length)
                    return true;
            }
            return false;
        }
    }
}
