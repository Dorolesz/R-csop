using System;
using System.Collections.Generic;
using System.Text;
using static R_csop.Program;

namespace R_csop
{
    public class Game
    {
        private int id;
        private string title;
        private string publisher;
        private DateTime releaseDate;
        private int price;
        private GameCategory category;
        private BugLevel bugLevel;

        public int Id
        {
            get { return id; }
        }
        public string Title
        {
            get { return title; }
        }
        public string Publisher
        {
            get { return publisher; }
        }
        public DateTime ReleaseDate
        {
            get { return releaseDate; }
        }
        public int Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }
        public GameCategory Category
        {
            get { return category; }
        }
        public BugLevel BugLevel
        {
            get { return bugLevel; }
        }

        public int Age
        {
            //ezt meg kell jegyezni
            get
            {
                int age = DateTime.Now.Year - ReleaseDate.Year;

                if (DateTime.Now > ReleaseDate.AddYears(age))
                {
                    age--;
                }
                return age;
            }
        }

        public Game(string line)
        {
            string[] data = line.Split(';');

            id = int.Parse(data[0]);
            title = data[1];
            publisher = data[2];
            releaseDate = DateTime.Parse(data[3]);
            //mivel megadtuk, hogy nem lehet nulla az ellenőrés lefutáasához a public mező kell !!! (Price)
            Price = int.Parse(data[4]);
            //nem Enum.Parse<EnumaName>... hanem (enumName)int.Parse...
            category = (GameCategory)int.Parse(data[5]);
            bugLevel = (BugLevel)int.Parse(data[6]);
        }

        public double BugIndex()
        {
            if (Age == 0)
            {
                return 0;
            }

            return Math.Sqrt(Price) * (int)BugLevel / Age;
        }
    }
}
