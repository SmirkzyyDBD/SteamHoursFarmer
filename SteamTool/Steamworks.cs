using Steamworks;
using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace SteamTool
{
    internal static class Steamworks
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public static void InitializeSteam()
        {
            try
            {
                if (!SteamAPI.IsSteamRunning())
                {
                    throw new Exception("[!] Steam client must be running");
                }

                TextWriter originalOutput = Console.Out;
                Console.SetOut(TextWriter.Null);

                try
                {
                    if (!SteamAPI.Init())
                    {
                        throw new Exception($"[!] Failed to initialize SteamAPI; ensure that you have logged into the Steam client that owns the account that owns {Globals.GameName}. Family sharing will not work.");
                    }
                }
                finally
                {
                    // Restore console output
                    Console.SetOut(originalOutput);
                }

                if (string.IsNullOrEmpty(Globals.GameName))
                {
                    throw new Exception("[!] Unable to retrieve the game name from the Steam Store API.");
                }

                if (!SteamApps.BIsSubscribedApp(new AppId_t(Globals.AppId)))
                {
                    throw new Exception($"[!] {Globals.GameName} is not installed, install it and then run this tool again.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] {ex.Message}");
                throw;
            }
        }

        public static void Shutdown()
        {
            try
            {
                SteamAPI.Shutdown();
                Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Error during Steam shutdown: {ex.Message}");
            }
        }

        public async static Task GetAppNameFromSteamStore(uint appId)
        {
            try
            {
                string url = $"https://store.steampowered.com/api/appdetails?appids={appId}";
                HttpResponseMessage response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[!] Failed to fetch app details. HTTP Status: {response.StatusCode}");
                    return;
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);

                if (doc.RootElement.TryGetProperty(appId.ToString(), out JsonElement appData))
                {
                    if (appData.TryGetProperty("success", out JsonElement successElement) && successElement.GetBoolean())
                    {
                        if (appData.TryGetProperty("data", out JsonElement dataElement) &&
                            dataElement.TryGetProperty("name", out JsonElement nameElement))
                        {
                            Globals.GameName = nameElement.GetString();
                        }
                        else
                        {
                            Console.WriteLine($"[!] Could not find 'name' field in app data for AppId: {appId}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[!] API returned success=false for AppId: {appId}");
                    }
                }
                else
                {
                    Console.WriteLine($"[!] Could not find AppId {appId} in the API response");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Exception while fetching app name: {ex.Message}");
            }
        }
    }
}
