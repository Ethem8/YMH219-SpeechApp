using System;

namespace SpeechApp.Speech
{
    /// <summary>Kullanıcıya gösterilecek anlaşılır konuşma servisi hataları.</summary>
    public class SpeechAppException : Exception
    {
        public SpeechAppException(string message) : base(message)
        {
        }

        public SpeechAppException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
