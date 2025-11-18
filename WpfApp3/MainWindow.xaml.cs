// --- File: MainWindow.xaml.cs ---

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        // ... (reszta pól) ...
        private int pairsCount = 8;
        private List<Card> cards = new List<Card>();
        private Card? firstFlipped = null;
        private Card? secondFlipped = null;
        private bool busy = false;

        private int moves = 0;

        private DispatcherTimer flipBackTimer = null!;
        private DispatcherTimer gameTimer = null!;
        private TimeSpan elapsed;

        public MainWindow()
        {
            InitializeComponent();
            SetupTimers();
            StartNewGame();
        }

        // ... (metody SetupTimers, GameTimer_Tick, FlipBackTimer_Tick) ...
        private void SetupTimers()
        {
            flipBackTimer = new DispatcherTimer();
            flipBackTimer.Interval = TimeSpan.FromMilliseconds(700);
            flipBackTimer.Tick += FlipBackTimer_Tick;

            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromSeconds(1);
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            elapsed = elapsed.Add(TimeSpan.FromSeconds(1));
            TimeText.Text = $"{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
        }

        private void FlipBackTimer_Tick(object? sender, EventArgs e)
        {
            flipBackTimer.Stop();
            HideNonMatching();
        }


        private void StartNewGame()
        {
            // reset
            busy = false;
            firstFlipped = null;
            secondFlipped = null;
            moves = 0;
            MovesText.Text = moves.ToString();

            elapsed = TimeSpan.Zero;
            TimeText.Text = "00:00";
            gameTimer.Stop();

            // przygotuj karty
            cards.Clear();
            BoardGrid.Children.Clear();

            // lista treści kart — użyjemy emoji/tekstów, można zastąpić obrazami
            var baseContents = GenerateContents(pairsCount);

            // utwórz listę par i przetasuj
            var pairList = new List<string>();
            foreach (var s in baseContents)
            {
                pairList.Add(s);
                pairList.Add(s);
            }

            var rnd = new Random();
            pairList = pairList.OrderBy(x => rnd.Next()).ToList();

            // ustaw grid dynamicznie
            int totalCards = pairList.Count;
            int cols = (int)Math.Ceiling(Math.Sqrt(totalCards));
            int rows = (int)Math.Ceiling((double)totalCards / cols);
            BoardGrid.Rows = rows;
            BoardGrid.Columns = cols;

            // stwórz kontrolki
            for (int i = 0; i < pairList.Count; i++)
            {
                var card = new Card(pairList[i]);
                var btn = CreateCardButton(card);
                card.Button = btn;
                cards.Add(card);
                BoardGrid.Children.Add(btn);
            }
        }

        private List<string> GenerateContents(int pairs)
        {
            // Przykładowe zawartości — emoji.
            var pool = new List<string>
            {
                "🍎","🍌","🍇","🍓","🍉","🍒","🍍","🥝",
                "🐶","🐱","🐭","🐹","🐰","🦊","🐻","🐼",
                "⚽","🏀","🏈","🎾","🎲","🎯","🎳","🎮"
            };

            if (pairs > pool.Count) pairs = pool.Count;
            return pool.Take(pairs).ToList();
        }

        private Button CreateCardButton(Card card)
        {
            var btn = new Button
            {
                Width = 100,
                Height = 100,
                Margin = new Thickness(6),
                FontSize = 36,
                Tag = card,
                Background = new SolidColorBrush(Color.FromRgb(0xEE, 0xEE, 0xEE)),
                Content = "?",
                Focusable = false
            };
            btn.Click += CardButton_Click;
            return btn;
        }

        private void CardButton_Click(object sender, RoutedEventArgs e)
        {
            if (busy) return;

            var btn = sender as Button;
            if (btn == null) return;
            var card = btn.Tag as Card;
            if (card == null) return;
            if (card.IsMatched) return;
            if (card.IsFlipped) return;

            FlipCardOpen(card);

            // Uruchom timer tylko, jeśli jest w trybie czasu I jest to pierwszy klik
            if (ModeTime.IsChecked == true && firstFlipped == null && secondFlipped == null)
            {
                // Zresetuj i uruchom timer przy pierwszym odkryciu
                elapsed = TimeSpan.Zero;
                TimeText.Text = "00:00";
                gameTimer.Start();
            }


            if (firstFlipped == null)
            {
                firstFlipped = card;
                return;
            }

            if (secondFlipped == null)
            {
                secondFlipped = card;

                moves++;
                MovesText.Text = moves.ToString();

                busy = true;

                if (firstFlipped.Content == secondFlipped.Content)
                {
                    firstFlipped.IsMatched = true;
                    secondFlipped.IsMatched = true;
                    firstFlipped = null;
                    secondFlipped = null;
                    busy = false;

                    if (cards.All(c => c.IsMatched))
                    {
                        gameTimer.Stop();
                        MessageBox.Show($"Brawo! Ukończono grę. Ruchy: {moves}. Czas: {TimeText.Text}", "Koniec gry", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    // poczekaj chwilę, a potem zakryj
                    flipBackTimer.Start();
                }
            }
        }

        private void FlipCardOpen(Card card)
        {
            card.IsFlipped = true;
            card.Button.Content = card.Content;
            card.Button.Background = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
        }

        private void HideNonMatching()
        {
            if (firstFlipped != null && secondFlipped != null)
            {
                firstFlipped.IsFlipped = false;
                secondFlipped.IsFlipped = false;
                firstFlipped.Button.Content = "?";
                secondFlipped.Button.Content = "?";
                firstFlipped.Button.Background = new SolidColorBrush(Color.FromRgb(0xEE, 0xEE, 0xEE));
                secondFlipped.Button.Background = new SolidColorBrush(Color.FromRgb(0xEE, 0xEE, 0xEE));
            }

            firstFlipped = null;
            secondFlipped = null;
            busy = false;
        }

        // HANDLERY WYMAGANE PRZEZ XAML

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }

        private void ModeChanged_Checked(object sender, RoutedEventArgs e)
        {
            // Resetuje grę po zmianie trybu, aby statystyki były czyste.
            if (ModeMoves != null)
            {
                StartNewGame();
            }
        }
    }
}