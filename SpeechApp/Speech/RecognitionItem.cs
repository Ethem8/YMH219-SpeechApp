using System;

namespace SpeechApp.Speech
{
    /// <summary>Tanınan tek bir konuşma parçası: zaman, metin, güven skoru.</summary>
    public class RecognitionItem
    {
        public RecognitionItem(DateTime time, string text, float confidence)
        {
            Time = time;
            Text = text;
            Confidence = confidence;
        }

        public DateTime Time { get; private set; }
        public string Text { get; private set; }

        /// <summary>0-1 arası tanıma güveni.</summary>
        public float Confidence { get; private set; }

        public override string ToString()
        {
            return string.Format("[{0:HH:mm:ss}] (%{1:0}) {2}", Time, Confidence * 100, Text);
        }
    }
}
