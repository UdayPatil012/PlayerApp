using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerApp
{
    internal class Player
    {
        private readonly int ID;
        private readonly string Name;
        private readonly int Age;
        public Player(int id, string name, int age)
        {
            this.ID = id;
            this.Name = name;
            this.Age = age;
        }

        public Player(int id, string name)
        {
            this.ID = id;
            this.Name = name;
            this.Age = 0;
        }

        public int GetId()
        {
            return ID;
        }

        public string GetName()
        {
            return Name;
        }

        public int GetAge()
        {
            return Age;
        }

        public Player WhoIsElder(Player other)
        {
        if (this.Age > other.Age)
            {
                return this;
            }
        else
            {
                return other;
            }
        }
    }
}
