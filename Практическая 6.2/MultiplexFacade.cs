using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Практическая_6._2;

namespace RKIS_PRR_6._2
{
    public class MultiplexFacade
    {
        private Cinema cinema = new Cinema();
        private Cafe cafe = new Cafe();
        private Bowling bowling = new Bowling();
        private KidsArea kidsArea = new KidsArea();
        public string GetCinemaInfo()
        {
            try
            {
                return cinema.WatchMovie(3);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string GetCafeInfo()
        {
            try
            {
                return cafe.VisitCafe(2);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string GetBowlingInfo()
        {
            try
            {
                return bowling.PlayBowling(2);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string GetKidsAreaInfo()
        {
            try
            {
                return kidsArea.VisitKidsArea(4);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}





