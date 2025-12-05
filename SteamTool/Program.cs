namespace SteamTool;

public class Program
{
    public static async Task Main(string[] args)
    {
        try
        {
            Console.Title = "Steam Hours Farmer";
            Globals.PrintLogo();

            Console.Write("[*] Enter the SteamApp ID for the game you want to farm hours on (e.g. 381210 for DbD): ");
            if (uint.TryParse(Console.ReadLine(), out uint appId))
            {
                Globals.AppId = appId;
                FileCreation.CreateFile(appId);
            }
            else
            {
                Console.WriteLine("[!] Invalid SteamApp Id. Please enter a valid unsigned integer. Press any key to continue . . .");
                Console.ReadKey();
                return;
            }
            await Steamworks.GetAppNameFromSteamStore(Globals.AppId);

            if (!string.IsNullOrEmpty(Globals.GameName))
            {
                Console.WriteLine($"[+] Detected Game: {Globals.GameName}");
            }
            else
            {
                Console.WriteLine("[!] Failed to retrieve the app name. Press any key to continue . . .");
                Console.ReadKey();
                return;
            }
            Steamworks.InitializeSteam();

            Console.WriteLine();
            Timer.Start();

            Console.WriteLine();
            Console.WriteLine();

            Thread timerThread = new Thread(() =>
            {
                try
                {
                    int timerLinePosition = Console.CursorTop - 1;
                    while (true)
                    {
                        Console.SetCursorPosition(0, timerLinePosition);
                        Console.WriteLine($"[*] {Timer.GetElapsedTime()}".PadRight(Console.WindowWidth - 1));
                        Thread.Sleep(1000);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[!] Timer thread error: {ex.Message}. Press any key to continue . . .");
                    Console.ReadKey();
                }
            });
            timerThread.IsBackground = true;
            timerThread.Start();

            Console.Write("[*] Press any key to stop farming hours . . .");
            Console.ReadKey();

            Steamworks.Shutdown();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[!] An unexpected error occurred: {ex.Message}");
            Console.WriteLine($"[!] Stack Trace: {ex.StackTrace}");
            Console.Write("[*] Press any key to exit . . .");
            Console.ReadKey();
        }
    }
}
