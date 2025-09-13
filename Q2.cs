using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Q2
    {
        private int hour; private int minute; private int second;

        public Q2()
        {
            hour = 12;
            minute = 0;
            second = 0;
        }


        public Q2(int h, int m, int s)
        {
            hour = (h >= 0 && h < 24) ? h : 0; minute = (m >= 0 && m < 60) ? m : 0; second = (s >= 0 && s < 60) ? s : 0;
        }



        public void IncrementSecond()
        {
            second++;
            if (second >= 60)
            {
                second = 0; minute++;
                if (minute >= 60)
                {
                    minute = 0; hour++;
                    if (hour >= 24)
                    {
                        hour = 0;
                    }
                }
            }
        }



        public void DisplayTime()
        {
            Console.WriteLine($"Time: {hour:D2}:{minute:D2}:{second:D2}");
        }



        public int getHour()
        {
            return hour;
        }
        public int getMinute()
        {
            return minute;
        }
        public int getSecond()
        {
            return second;
        }
    }


    class tutorial_3
    {
        static void Main(string[] args)
        {


            Q2 defaultClock = new Q2(); Console.WriteLine("Default Clock:"); defaultClock.DisplayTime();



            defaultClock.IncrementSecond(); defaultClock.DisplayTime();
            Q2 customClock = new Q2(23, 59, 59); Console.WriteLine("Custom Clock:"); customClock.DisplayTime();



            customClock.IncrementSecond(); customClock.DisplayTime();



            Console.WriteLine($"Hour: {customClock.getHour()}"); Console.WriteLine($"Minute: {customClock.getMinute()}"); Console.WriteLine($"Second: {customClock.getSecond()}");
        }

    }
}
