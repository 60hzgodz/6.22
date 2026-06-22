using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RKIS_PRR_6._2
{
    public class KidsArea
    {
        Random rnd = new Random();

        public string VisitKidsArea(int children)
        {
            switch (rnd.Next(0, 5))
            {
                case 0:
                    throw new Exception("Взорвалось.");
                case 1:
                    throw new Exception("Cегодня выходной.");
                case 2:
                    throw new Exception("Детей стошнило.");
                case 3:
                    throw new Exception("Площадка на ремонте.");
                case 4:
                    break;
            }
            return "Детская площадка\r\n" +
           "Детей: " + children +
           "\r\nИспользовано игрушек: ";

        }
    }
}


