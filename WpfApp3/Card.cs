// --- File: Card.cs ---

using System.Windows.Controls;

namespace WpfApp3
{
    public class Card
    {
        public string Content { get; }
        public bool IsMatched { get; set; }
        public bool IsFlipped { get; set; }
        public Button Button { get; set; }

        public Card(string content)
        {
            Content = content;
        }
    }
}