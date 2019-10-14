using Joostit.SongConstructorLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SongConstructionTestApp
{
    class Program
    {
        static void Main(string[] args)
        {

            SongConstructor builder = new SongConstructor();

            List<string> input = new List<string>()
            {
                "testFiles\\BD_Pietje.mp3",
                "testFiles\\HappyBirthDay_Back.mp3"
            };

            string output = "HappyBirthdayPietje.mp3";

            Console.WriteLine("Combining audio files...");
            builder.MergeMp3Tracks(input, output);
            Console.WriteLine($"Done. File saved as {output}");

            Console.ReadKey();

        }
    }
}
