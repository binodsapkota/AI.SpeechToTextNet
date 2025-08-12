using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Recognition;
using System.Text;
using System.Threading.Tasks;

namespace AI.SpeechToTextNet
{
    internal class Program
    {
        static void Main()
        {
            // Create a new SpeechRecognitionEngine
            SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine();

            // Load a dictation grammar
            recognizer.LoadGrammar(new DictationGrammar());

            // Set the input to the default microphone
            recognizer.SetInputToDefaultAudioDevice();

            // Attach event handlers
            recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
            recognizer.SpeechRecognitionRejected += Recognizer_SpeechRecognitionRejected;

            // Start asynchronous speech recognition
            Console.WriteLine("Say something...");
            recognizer.RecognizeAsync(RecognizeMode.Multiple);

            // Keep the application running until the user presses a key
            Console.ReadKey();
        }

        // This event handler is triggered when speech is recognized
        private static void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            Console.WriteLine("Recognized: " + e.Result.Text);
        }

        // This event handler is triggered when recognition is rejected
        private static void Recognizer_SpeechRecognitionRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            Console.WriteLine("Sorry, I didn't understand that.");
        }
    }
}
