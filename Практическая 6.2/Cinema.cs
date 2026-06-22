using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace RKIS_PRR_6._2
{
    public class Cinema
    {
        Random rnd = new Random();
        public string WatchMovie(int tickets)
        {
            tickets = rnd.Next(0, 50);

            switch (rnd.Next(0, 5))
            {
                case 0:
                    throw new Exception("Кинотеатр: проектор сломался.");
                case 1:
                    throw new Exception("Cегодня выходной");
                case 2:
                    throw new Exception("Новинок нет");
                case 3:
                    throw new Exception("Кинотеатр забронирован");
                case 4:
                    break;
                
            }

            int cost = tickets * 250;
            return "Кинотеатр\r\n" +
                   "Билетов: " + tickets +
                   "\r\nСтоимость: " + cost + " руб.";
        }
    }
}









