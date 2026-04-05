using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Characters;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace BirthdayReminder
{
    public class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            helper.Events.GameLoop.DayStarted += OnDayStarted;
        }

        private void OnDayStarted(object sender, DayStartedEventArgs e)
        {
            if (!Context.IsWorldReady) return;
            string currentSeason = Game1.currentSeason;
            int currentDay = Game1.dayOfMonth;
            var charactersData = Game1.content.Load<Dictionary<string, CharacterData>>("Data\\Characters");

            foreach (var entry in charactersData)
            {
                string npcName = entry.Key;
                var data = entry.Value;
                if (Game1.player.friendshipData.ContainsKey(npcName))
                {
                    if (data.BirthSeason.ToString().ToLower() == currentSeason && data.BirthDay == currentDay)
                    {
                        NPC npc = Game1.getCharacterFromName(npcName);
                        string finalName = npc != null ? npc.displayName : npcName;
                        ShowBirthdayNotification(finalName);
                    }
                }
            }
        }
        private void ShowBirthdayNotification(string name)
        {
            string message = Helper.Translation.Get("birthday-msg");
            message = message.Replace("{name}", name);

            Game1.addHUDMessage(new HUDMessage(message, 2)); 
        }
    }
}