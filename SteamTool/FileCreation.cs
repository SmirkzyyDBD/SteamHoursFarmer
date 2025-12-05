namespace SteamTool;

internal class FileCreation
{
    public static void CreateFile(uint appId)
    {
        try
        {
            string fileName = "steam_appid.txt";

            using (StreamWriter writer = new StreamWriter(fileName, false))
            {
                writer.WriteLine(appId);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[!] Error creating steam_appid.txt: {ex.Message}");
        }
    }
}
