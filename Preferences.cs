using System;
using System.Collections.Generic;
using System.Text;
using MelonLoader;

namespace JoinAnytime
{
    public static class Preferences
    {
        public static MelonPreferences_Entry<bool> Verbose{ get; private set; }
        public static MelonPreferences_Entry<bool> AllowPreGame { get; private set; }
        public static MelonPreferences_Entry<bool> AllowOnPlaying { get; private set; }
        public static MelonPreferences_Entry<bool> AllowEndGame { get; private set; }
        public static MelonPreferences_Entry<bool> AllowDeathMatch { get; private set; }

        public static void Init()
        {
            MelonPreferences_Category category = MelonPreferences.CreateCategory("Join Anytime");

            Verbose = category.CreateEntry(
                "Verbose logging",
                false,
                "Verbose logging",
                "Activate verbose logging."
            );

            AllowPreGame = category.CreateEntry(
                "Join during pre-game",
                true,
                "Join during pre-game",
                "Activate to allow players to join during pre-game."
            );

            AllowOnPlaying = category.CreateEntry(
                "Join when playing",
                true,
                "Join when playing",
                "Activate to allow players to join during a dungeon."
            );

            AllowEndGame = category.CreateEntry(
                "Join during end game",
                true,
                "Join during end game",
                "Activate to allow players to join for the end game."
            );

            AllowDeathMatch = category.CreateEntry(
                "Join during deathmatch",
                false,
                "Join during deathmatch",
                "Activate to allow players to join for the final deathmatch."
            );
        }
    }
}
