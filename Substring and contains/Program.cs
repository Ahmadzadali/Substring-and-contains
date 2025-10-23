using System.Threading.Tasks;
using Taskk;
task1 task = new task1();
string text = "AliAhmadzada";
string n1 = task.CustomSubstring(text, 3);
Console.WriteLine(n1);

task2 task2 = new task2();
string text1 = "Bu bir custom contains methodudur";
bool n2 = task2.CustomContains(text1, "bu bir custom");
Console.WriteLine(n2);
