using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RKIS_PRR_6._2
{
    public class Cafe
    {
        Random rnd = new Random();

        public string VisitCafe(int orders)
        {
            orders = rnd.Next(0, 11);
            
            switch (rnd.Next(1, 6))
            {
                case 0:
                    throw new Exception("Кухня сгорела. Сегодня угольки");
                case 1:
                    throw new Exception("Закончились продукты. Будет диета");
                case 2:
                    throw new Exception("Шеф в запое");
                    case 3:
                    throw new Exception("Кафе забронированно");
                     case 4:
                    throw new Exception("Грузовик с продуктами навернулся, закрыты");
                    case 5:
                    break;
            }

                   int sum = orders * 250;
            return "Кафе\r\n" +
                   "Заказов: " + orders +
                   "\r\nСумма заказа: " + sum + " руб.";
        }
    }
}