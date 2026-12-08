using System;
using System.Collections.Generic;
using System.Text;

namespace R_csop
{
    public class Episode
    {
        private int id;
        private string title;
        private string youtubeUrl;
        private int views;
        private int likes;
        private int dislikes;
        private int gameId;

        public Episode(int id, string title, string youtubeUrl, int views, int likes, int dislikes, int gameId)
        {
            this.id = id;
            this.title = title;
            this.youtubeUrl = youtubeUrl;
            Views = views;
            Likes = likes;
            Dislikes = dislikes;
            this.gameId = gameId;
        }

        public int Id
        {
            get { return id; }
        }
        public string Title
        {
            get { return title; }
        }
        public string YoutubeUrl
        {
            get { return youtubeUrl; }
        }
        public int Views
        {
            get { return views; }
            set
            {
                if (value < 0)
                {
                    views = 0;
                }
                else
                {
                    views = value;
                }
            }
        }
        public int Likes
        {
            get { return likes; }
            set
            {
                if (value < 0)
                {
                    likes = 0;
                }
                else
                {
                    likes = value;
                }
            }
        }
        public int Dislikes
        {
            get { return dislikes; }
            set
            {
                if (value < 0)
                {
                    dislikes = 0;
                }
                else
                {
                    dislikes = value;
                }
            }
        }
        public int GameId
        {
            get { return gameId; }
        }


    }
}
