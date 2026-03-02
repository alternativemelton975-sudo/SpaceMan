using System;
using System.Collections.Generic;
using System.Linq;

class SpaceManGame
{
    private static readonly string[] Words = new[]
    {
        "SPACESHIP", "ASTRONAUT", "SATELLITE", "ASTEROID", "GALAXY",
        "COSMONAUT", "NEBULA", "PLANET", "SHUTTLE", "METEOR",
        "ORBIT", "TELESCOPE", "ROCKET", "ALIEN", "GRAVITY",
        "LUNAR", "SOLAR", "COMET", "ECLIPSE", "LUNAR"
    };

    private string word;
    private HashSet<char> guessedLetters;
    private HashSet<char> wrongLetters;
    private int maxWrongGuesses;
    private int wrongGuessCount;
    private bool gameOver;
    private bool wonGame;

    public SpaceManGame()
    {
        word = Words[new Random().Next(Words.Length)];
        guessedLetters = new HashSet<char>();
        wrongLetters = new HashSet<char>();
        maxWrongGuesses = 7;
        wrongGuessCount = 0;
        gameOver = false;
        wonGame = false;
    }

    public void Play()
    {
        Console.Clear();
        Console.WriteLine("🚀 ═══════════════════════════════════════════════════════ 🚀");
        Console.WriteLine("        WELCOME TO THE SPACEMAN WORD GUESSING GAME        ");
        Console.WriteLine("🚀 ═══════════════════════════════════════════════════════ 🚀");
        Console.WriteLine();

        while (!gameOver)
        {
            DisplaySpaceMan();
            DisplayWord();
            DisplayGuessedLetters();
            Console.WriteLine($"\n🔴 Wrong guesses remaining: {maxWrongGuesses - wrongGuessCount}/{maxWrongGuesses}");
            
            if (wrongGuessCount >= maxWrongGuesses)
            {
                gameOver = true;
                wonGame = false;
                break;
            }

            if (IsWordComplete())
            {
                gameOver = true;
                wonGame = true;
                break;
            }

            Console.Write("\n👨‍🚀 Guess a letter: ");
            string input = Console.ReadLine()?.ToUpper() ?? "";

            if (string.IsNullOrWhiteSpace(input) || input.Length != 1 || !char.IsLetter(input[0]))
            {
                Console.WriteLine("❌ Please enter a single letter.");
                System.Threading.Thread.Sleep(1500);
                Console.Clear();
                continue;
            }

            char letter = input[0];

            if (guessedLetters.Contains(letter) || wrongLetters.Contains(letter))
            {
                Console.WriteLine($"⚠️  You already guessed '{letter}'!");
                System.Threading.Thread.Sleep(1500);
            }
            else if (word.Contains(letter))
            {
                guessedLetters.Add(letter);
                Console.WriteLine($"✅ Correct! '{letter}' is in the word!");
                System.Threading.Thread.Sleep(1500);
            }
            else
            {
                wrongLetters.Add(letter);
                wrongGuessCount++;
                Console.WriteLine($"❌ Sorry! '{letter}' is not in the word!");
                System.Threading.Thread.Sleep(1500);
            }

            Console.Clear();
        }

        DisplayGameEnd();
    }

    private bool IsWordComplete()
    {
        return word.All(letter => guessedLetters.Contains(letter));
    }

    private void DisplaySpaceMan()
    {
        string[] stages = new[]
        {
            // Stage 0 - Safe
            "  🚀",
            
            // Stage 1 - Head
            "  👤\n  🚀",
            
            // Stage 2 - Body
            "   👤\n  /🚀",
            
            // Stage 3 - Left Arm
            "   👤\n  /🚀\\",
            
            // Stage 4 - Right Arm (already in 3, so left leg now)
            "   👤\n  /|🚀",
            
            // Stage 5 - Left Leg
            "   👤\n  /|🚀\\\n  /",
            
            // Stage 6 - Right Leg (Dead!)
            "   👤\n  /|🚀\\\n  / \\",
            
            // Stage 7 - Extra (Show text)
            "   👤\n  /|🚀\\\n  / \\\n💀 MISSION FAILED!"
        };

        if (wrongGuessCount < stages.Length)
            Console.WriteLine(stages[wrongGuessCount]);
    }

    private void DisplayWord()
    {
        Console.Write("\n📍 Word: ");
        foreach (char letter in word)
        {
            if (guessedLetters.Contains(letter))
                Console.Write(letter + " ");
            else
                Console.Write("_ ");
        }
        Console.WriteLine();
    }

    private void DisplayGuessedLetters()
    {
        if (guessedLetters.Count > 0)
        {
            Console.Write("✅ Correct letters: ");
            Console.WriteLine(string.Join(", ", guessedLetters.OrderBy(c => c)));
        }

        if (wrongLetters.Count > 0)
        {
            Console.Write("❌ Wrong letters: ");
            Console.WriteLine(string.Join(", ", wrongLetters.OrderBy(c => c)));
        }
    }

    private void DisplayGameEnd()
    {
        Console.Clear();
        if (wonGame)
        {
            Console.WriteLine("🌟 ═══════════════════════════════════════════════════════ 🌟");
            Console.WriteLine("              🎉 MISSION ACCOMPLISHED! 🎉              ");
            Console.WriteLine("          You successfully saved the spaceship!          ");
            Console.WriteLine("🌟 ═══════════════════════════════════════════════════════ 🌟");
            Console.WriteLine();
            Console.WriteLine($"The word was: {word}");
            Console.WriteLine($"Wrong guesses: {wrongGuessCount}/{maxWrongGuesses}");
        }
        else
        {
            Console.WriteLine("💀 ═══════════════════════════════════════════════════════ 💀");
            Console.WriteLine("           GAME OVER - MISSION FAILED                   ");
            Console.WriteLine("         The spaceship was lost in space...              ");
            Console.WriteLine("💀 ═══════════════════════════════════════════════════════ 💀");
            Console.WriteLine();
            Console.WriteLine($"The word was: {word}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static void Main()
    {
        SpaceManGame game = new SpaceManGame();
        game.Play();
    }
}
