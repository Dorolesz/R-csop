using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace R_csop
{
    public class FreddyDChannel
    {
        private string channelName;
        private List<Game> games;
        private List<Episode> episodes;

        public FreddyDChannel(string channelName, string gamesFile, string episodesFile)
        {
            this.channelName = channelName;
            this.games = new List<Game>();
            this.episodes = new List<Episode>();

            string[] gameLines = File.ReadAllLines(gamesFile);
            for (int i = 1; i < gameLines.Length; i++)
            {
                games.Add(new Game(gameLines[i]));
            }

            string[] episoeLines = File.ReadAllLines(episodesFile);
            for (int i = 1; i < episoeLines.Length; i++)
            {
                string[] data = episoeLines[i].Split(';');

                episodes.Add(new Episode(
                    int.Parse(data[0]),
                    data[1],
                    data[2],
                    int.Parse(data[3]),
                    int.Parse(data[4]),
                    int.Parse(data[5]),
                    int.Parse(data[6])
                    ));
            }
        }

        
        public bool HasGameWithAtLeastTwoEpisodes()
        {
            foreach (Game item in games)
            {
                int count = 0;

                foreach (Episode item1 in episodes)
                {
                    if (item.Id == item1.GameId)
                    {
                        count++;
                    }
                }
                if (count >= 2)
                {
                    return true;
                }
            }
            return false;
        }

        public int CalculateTotalBugIndex()
        {
            double totalBugIndex = 0;

            foreach (Game item in games)
            {
                totalBugIndex += item.BugIndex();
            }

            return (int)totalBugIndex;
        }

        public bool HasHighlyDislikedEpisode()
        {
            foreach (Episode item in episodes)
            {
                return true;
            }
            return false;
        }

        public Game[] GetOldUnbelievableGames
        {
            get
            {
                foreach (Game item in games)
                {
                    
                }
                return games.ToArray();
            }
        }

        public void VisualizeBugLevels()
        {
            int playable = 0;
            int buggy = 0;
            int broken = 0;
            int unbelievable = 0;

            foreach (Game item in games)
            {
                if (item.BugLevel == BugLevel.Playable)
                {
                    playable++;
                }
                if (item.BugLevel == BugLevel.Buggy)
                {
                    buggy++;
                }
                if (item.BugLevel == BugLevel.Broken)
                {
                    broken++;
                }
                if (item.BugLevel == BugLevel.Unbelievable)
                {
                    unbelievable++;
                }
            }

            Console.WriteLine("Hibaszintek megoszlása:\n");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Playable " + new string('#', playable) + " " + playable + " db");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Buggy " + new string('#', buggy) + " " + buggy + " db");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Broken " + new string('#', broken) + " " + broken + " db");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Unbelievable " + new string('#', unbelievable) + " " + unbelievable + " db");
            Console.ResetColor();
        }
    }
}
