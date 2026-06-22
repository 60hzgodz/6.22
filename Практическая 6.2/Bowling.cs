using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RKIS_PRR_6._2
{
    public class Bowling
    {
        Random rnd = new Random();
        public string PlayBowling(int games)
        {
            games = rnd.Next(0, 5);

            switch (rnd.Next(0, 4))
            {
                case 0:
                    throw new Exception("Заклинило механизм кеглей. Какой то сломал кеглю");
                case 1:
                    throw new Exception("Дорожка временно закрыта, зажувало малыша карандаша");
                case 2:
                    throw new Exception("Ремонт");
                case 3:
                    break;

            }
            int score = games * 120;

            return "Боулинг\r\n" +
                   "Партий: " + games +
                   "\r\nОчков: " + score;
        }
    }
}
        

        
    

        
    
    
