using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Media;
using System.Windows.Forms.VisualStyles;

namespace EarTrainer
{
    /// <summary>
    /// This class is designed to store sound info and allow it to be played
    /// <example>
    /// Usage:
    /// <code>
    /// Sound s = new Sound("C4");
    /// s.PlaySound();
    /// </code>
    /// </example>
    /// </summary>
    internal class Sound
    {

        #region Private Constants
        private static readonly double[] C_HERTZ = [16.35, 32.7, 65.4, 130.81, 261.63, 523.25, 1046.5, 2093, 4186, 9372];

        public static readonly string[] SHARP_INTERVALS = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"];
        public static readonly string[] FLAT_INTERVALS = ["C", "Db", "D", "Eb", "E", "F", "Gb", "G", "Ab", "A", "Bb", "B"];
        #endregion Private Constants

        #region Private Variables
        private int IntervalSeparation;
        private int IntervalNumber;
        private double InternalFreuency;
        #endregion Private Variables

        #region Public Variables
        public string NoteName { get; } = String.Empty;
        public double Frequency { get; } = 0;
        public double DurationInSeconds { get; set; }
        public double Volume { get; set; }
        #endregion Public Variables

        /// <summary>
        /// Constructor for the Sound Class
        /// </summary>
        /// <param name="noteName">Sounds name in scientific pitch notation</param>
        /// <param name="duration">Duration of the sound to be played in seconds</param>
        /// <param name="volume">Volume in percentage to play the sound at</param>
        /// <exception cref="ArgumentException"></exception>
        public Sound(string noteName, double duration = 2.0, double volume = 0.25)
        {
            this.NoteName = noteName;
            this.DurationInSeconds = duration;
            this.Volume = volume;
            if (noteName.Length == 0 || noteName.Length > 3)
                throw new ArgumentException("Invalid note name: " + noteName);
            GetRootC();
            GetInterval();
            CalculateFrequency();
            this.Frequency = this.InternalFreuency;
        }

        #region Init Functions
        /// <summary>
        /// Function to calculate the closest C to that note
        /// </summary>
        private void GetRootC()
        {
            this.IntervalNumber = this.NoteName[NoteName.Length - 1] - '0';
        }

        /// <summary>
        /// Function to get the number of half steps between the root C and the note
        /// </summary>
        private void GetInterval()
        {
            string temp = this.NoteName.TrimEnd(NoteName[NoteName.Length - 1]);
            string[] interval;

            if (temp.Contains("#"))
                interval = Sound.SHARP_INTERVALS;
            else
                interval = Sound.FLAT_INTERVALS;

            this.IntervalSeparation = interval.IndexOf(temp);
        }

        /// <summary>
        /// Function to calculate the frequency of the note
        /// </summary>
        private void CalculateFrequency()
        {
            double baseFrequency = Sound.C_HERTZ[this.IntervalNumber];
            this.InternalFreuency = baseFrequency * Math.Pow(2.0, (this.IntervalSeparation / 12.0));

        }
        #endregion Init Functions

        /// <summary>
        /// Function to turn the note into a stream that can be played
        /// </summary>
        public void PlaySound()
        {
            if (this is null)
                return;
            
            int sampleRate = 44100;
            int samples = (int)(sampleRate * this.DurationInSeconds);
            short amplitude = (short)(this.Volume * short.MaxValue);

            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);

            writer.Write(['R', 'I', 'F', 'F']);
            writer.Write(36 + samples * 2);
            writer.Write(['W', 'A', 'V', 'E', 'f', 'm', 't', ' ' ]);
            writer.Write(16);
            writer.Write((short)1); // PCM
            writer.Write((short)1); // Mono
            writer.Write(sampleRate);
            writer.Write(sampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16); // 16-bit
            writer.Write(new[] { 'd', 'a', 't', 'a' });
            writer.Write(samples * 2);

            for (int i = 0; i < samples; i++)
            {
                double t = (double)i / sampleRate;
                short sample = (short)(amplitude * Math.Sin(2 * Math.PI * this.Frequency * t));
                writer.Write(sample);
            }

            stream.Position = 0;
            using var player = new SoundPlayer(stream);
            player.PlaySync();

        }
    }
}
