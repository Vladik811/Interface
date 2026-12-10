using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class Player : IPlayable, IRecodable
    {
        public void Pause()
        {
            Console.WriteLine("Player nad Record is paused");
        }

        public void Play()
        {
            Console.WriteLine("Player is played");
        }

        public void Record()
        {
            Console.WriteLine("Player is record");
        }

        public void Stop()
        {
            Console.WriteLine("Player and Record is stop");
        }
    }
}
