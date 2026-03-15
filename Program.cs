using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

class Program
{
    
    static int width = 30;
    static int height = 20;
    static int playerX = 15;
    static int score = 0;
    static bool isRunning = true;
    static string logFile = "game_log.txt";

    static List<Item> items = new List<Item>();
    static Random rng = new Random();

    struct Item { public int x, y; }

    static void Main()
    {
        Console.CursorVisible = false;
        File.WriteAllText(logFile, "--- OYUN BASLADI ---\n"); 

        while (isRunning)
        {
            HandleInput();
            UpdateGame();
            Draw();

            if (score >= 10) 
            {
                WriteLog($"GAME OVER -> Final Score: {score}");
                isRunning = false;
            }

            Thread.Sleep(100); 
        }

        Console.Clear();
        Console.WriteLine($"Oyun Bitti! Toplam Skor: {score}");
        Console.WriteLine("Loglar game_log.txt dosyasına kaydedildi.");
    }

    static void HandleInput()
    {
        if (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true).Key;
            int oldX = playerX;

            if (key == ConsoleKey.LeftArrow && playerX > 0) playerX--;
            if (key == ConsoleKey.RightArrow && playerX < width - 1) playerX++;

           
            WriteLog($"INPUT -> key={key} playerX={playerX} playerY={height - 1}");
        }
    }

    static void UpdateGame()
    {
    
        if (rng.Next(0, 10) < 2)
        {
            Item newItem = new Item { x = rng.Next(0, width), y = 0 };
            items.Add(newItem);
            WriteLog($"UPDATE -> itemSpawned x={newItem.x} y={newItem.y}");
        }

        
        for (int i = 0; i < items.Count; i++)
        {
            Item item = items[i];
            item.y++; 
            items[i] = item;

            WriteLog($"UPDATE -> itemMoved x={item.x} y={item.y}");

            if (item.y == height - 1 && item.x == playerX)
            {
                score++;
                WriteLog($"COLLISION -> score={score}");
                items.RemoveAt(i);
                i--;
            }
            
            else if (item.y >= height)
            {
                items.RemoveAt(i);
                i--;
            }
        }
    }

    static void Draw()
    {
        Console.SetCursorPosition(0, 0);

        Console.WriteLine(new string('-', width + 2));

        for (int y = 0; y < height; y++)
        {
            Console.Write("|");
            for (int x = 0; x < width; x++)
            {
                if (y == height - 1 && x == playerX) Console.Write("@"); 
                else if (items.Any(it => it.x == x && it.y == y)) Console.Write("*"); 
                else Console.Write(" ");
            }
            Console.WriteLine("|");
        }

        Console.WriteLine(new string('-', width + 2));
        Console.WriteLine($"Skor: {score} | Hedef: 10");
    }

    static void WriteLog(string message)
    {
        try
        {
            File.AppendAllText(logFile, message + Environment.NewLine);
        }
        catch { /* Dosya yazma hatasını yoksay */ }
    }
}