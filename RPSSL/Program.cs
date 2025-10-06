using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;

namespace RPSSLApp
{
    enum Shape { Rock, Paper, Scissors, Lizard, Spock }
    enum RoundResult { Tie, Player, Agent }

    internal static class Program
    {
        public static void Main(string[] args)
            => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace();
    }

    public sealed class App : Application
    {
        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                desktop.MainWindow = new MainWindow();
            base.OnFrameworkInitializationCompleted();
        }
    }

    public sealed class MainWindow : Window
    {
        static readonly Random rng = new();
        int pScore, aScore;
        const int WinningScore = 5;

        readonly TextBlock lblAgent  = new() { Text = "Agent: —" };
        readonly TextBlock lblResult = new() { Text = "—" };
        readonly TextBlock lblScore  = new() { Text = "Player 0 : 0 Agent" };

        public MainWindow()
        {
            Title = "RPSSL";
            Width = 520;
            Height = 240;

            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            AddBtn(row, "Rock",     Shape.Rock);
            AddBtn(row, "Paper",    Shape.Paper);
            AddBtn(row, "Scissors", Shape.Scissors);
            AddBtn(row, "Lizard",   Shape.Lizard);
            AddBtn(row, "Spock",    Shape.Spock);

            var btnReset = new Button { Content = "Reset" };
            btnReset.Click += (_, __) => Reset();

            var root = new StackPanel { Margin = new Thickness(12), Spacing = 8 };
            root.Children.Add(row);
            root.Children.Add(btnReset);
            root.Children.Add(lblAgent);
            root.Children.Add(lblResult);
            root.Children.Add(lblScore);
            Content = root;
        }

        void AddBtn(Panel row, string text, Shape shape)
        {
            var b = new Button { Content = text };
            b.Click += (_, __) => PlayRound(shape);
            row.Children.Add(b);
        }

        void PlayRound(Shape player)
        {
            var agent = (Shape)rng.Next(0, 5);
            lblAgent.Text = $"Agent: {agent}";

            var result = Resolve(player, agent);
            if (result == RoundResult.Player) pScore++;
            else if (result == RoundResult.Agent) aScore++;

            lblScore.Text = $"Player {pScore} : {aScore} Agent";
            lblResult.Text = result switch
            {
                RoundResult.Tie    => "Tie",
                RoundResult.Player => $"{player} beats {agent} — You win!",
                RoundResult.Agent  => $"{agent} beats {player} — Agent wins!",
                _ => "—"
            };

            if (pScore >= WinningScore || aScore >= WinningScore)
            {
                var msg = pScore >= WinningScore ? "You win!" : "Agent wins!";
                new Window
                {
                    Title = "Game",
                    Width = 220,
                    Height = 100,
                    Content = new TextBlock
                    {
                        Text = msg,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment   = VerticalAlignment.Center
                    }
                }.Show(this);
            }
        }

        static RoundResult Resolve(Shape p, Shape a)
        {
            if (p == a) return RoundResult.Tie;
            int d = ((int)a - (int)p + 5) % 5; // p2 - p1 (mod 5)
            return d switch
            {
                1 or 3 => RoundResult.Agent,
                2 or 4 => RoundResult.Player,
                _      => RoundResult.Tie
            };
        }

        void Reset()
        {
            pScore = aScore = 0;
            lblAgent.Text  = "Agent: —";
            lblResult.Text = "—";
            lblScore.Text  = "Player 0 : 0 Agent";
        }
    }
}
