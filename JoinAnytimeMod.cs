using Harmony;
using JoinAnytime.Enums;
using MelonLoader;

[assembly: MelonInfo(typeof(JoinAnytime.JoinAnytimeMod), "JoinAnytime", "0.1.0", "Shlygly", null)]
[assembly: MelonGame("ReLUGames", "MIMESIS")]
[assembly: MelonColor(255, 0, 128, 255)]

namespace JoinAnytime
{
    public class JoinAnytimeMod : MelonMod
    {
        public static JoinAnytimeMod Instance { get; private set; }
        public static LateJoinRedirectState RedirectState = LateJoinRedirectState.None;
        public static string PendingSceneName = "";

        public override void OnInitializeMelon()
        {
            Instance = this;

            LoggerInstance.Msg("Reading settings...");
            Preferences.Init();

            foreach ((bool allowed, string label) in new[] {
                (Preferences.AllowPreGame.Value, "pre-game tramway"),
                (Preferences.AllowOnPlaying.Value, "dungeon"),
                (Preferences.AllowEndGame.Value, "end game tramway"),
                (Preferences.AllowDeathMatch.Value, "final deathmatch")
            })
                if (allowed)
                    LoggerInstance.Msg($"Players are allowed to join during {label}.");
                else
                    LoggerInstance.Msg($"Players won't be able to join during {label}.");

            LoggerInstance.Msg("Initialized !");
        }

        public static void Log(string message)
        {
            if (Preferences.Verbose.Value)
                Instance.LoggerInstance.Msg(message);
        }
    }
}