using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamTool
{
    public static class Globals
    {
        public static uint AppId = 0;
        public static string GameName = "";

        public static void PrintLogo()
        {
            string text = @"
 ____  _                         _   _                      
/ ___|| |_ ___  __ _ _ __ ___   | | | | ___  _   _ _ __ ___ 
\___ \| __/ _ \/ _` | '_ ` _ \  | |_| |/ _ \| | | | '__/ __|
 ___) | ||  __/ (_| | | | | | | |  _  | (_) | |_| | |  \__ \
|____/ \__\___|\__,_|_| |_| |_| |_| |_|\___/ \__,_|_|  |___/
|  ___|_ _ _ __ _ __ ___   ___ _ __                         
| |_ / _` | '__| '_ ` _ \ / _ \ '__|                        
|  _| (_| | |  | | | | | |  __/ |                           
|_|  \__,_|_|  |_| |_| |_|\___|_|    Developer (discord): smirkzyy";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
