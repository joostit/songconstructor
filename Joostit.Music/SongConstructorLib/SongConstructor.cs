using NAudio.Lame;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Joostit.SongConstructorLib
{

    public class SongConstructor
    {

        public SongConstructor()
        {

        }


        /// <summary>
        /// Merges two or more audio files.
        /// </summary>
        /// <param name="files">The list of file paths</param>
        /// <param name="outputPath">The output file path</param>
        public void MergeMp3Tracks(IEnumerable<string> files, string outputPath)
        {

            if (files == null) throw new ArgumentNullException("files");
            if (String.IsNullOrEmpty(outputPath)) throw new ArgumentNullException("outputPath", "The outputpath is either null or an empty string");


            using (var mixer = new WaveMixerStream32
            {
                AutoStop = true
            })
            {

                foreach (var file in files)
                {

                    if (File.Exists(file))
                    {
                        // create mp3 reader object
                        var reader = new Mp3FileReader(file);

                        // create a wave stream and a channel object
                        var waveStream = WaveFormatConversionStream.CreatePcmStream(reader);
                        var channel = new WaveChannel32(waveStream)
                        {
                            //Set the volume
                            Volume = 1f
                        };

                        // add channel as an input stream to the mixer
                        mixer.AddInputStream(channel);
                    }
                    else
                    {
                        throw new FileNotFoundException("Input file not found", file);
                    }
                }


                // convert wave stream from mixer to mp3
                using (var wave32 = new Wave32To16Stream(mixer))
                {
                    using (var mp3Writer = new LameMP3FileWriter(outputPath, wave32.WaveFormat, 128))
                    {
                        wave32.CopyTo(mp3Writer);

                    }
                }

            }

        }


    }
}
