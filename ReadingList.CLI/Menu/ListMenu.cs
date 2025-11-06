using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.CLI.Menu
{
    public class ListMenu
    {
        public ListMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== Entered Profile Menu ===");
            Console.WriteLine("=== Available options ===");
            Console.WriteLine("Please input of of the following commands");
            Console.WriteLine(">list-books(lb)");
            Console.WriteLine(">list-books-finished(lbf)");
            Console.WriteLine(">list-books-unfinished(lbu)");
            Console.WriteLine(">list-top-n-books(lt)");
            Console.WriteLine(">list-books-by-author(lba)");
            Console.WriteLine(">view-stats(vs)");
            Console.WriteLine(">exit(e)");
            Console.WriteLine("=========================");
        }
    }
}
