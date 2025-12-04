using System;

public class Player
{

    private char _symbol;
    private int _positionX;
    private int _positionY;

    public Player(int positionX, int positionY, char symbol)
    {
        _positionX = positionX;
        _positionY = positionY;
        _symbol = symbol;
    }

    public int PositionX
    {
        get { return _positionX; }
        set { _positionX = value; }
    }

    public int PositionY
    {
        get { return _positionY; }
        set { _positionY = value; }
    }

    public char Symbol
    {
        get { return _symbol; }
        set { _symbol = value; }
    }

    public void Move(int deltaX, int deltaY)
    {
        _positionX += deltaX;
        _positionY += deltaY;
    }

    public void ChangeSymbol(char newSymbol)
    {
        _symbol = newSymbol;
    }

    public void GetPosition(out int positionX, out int positionY)
    {
        positionX = _positionX;
        positionY = _positionY;
    }
}

public class Renderer
{
    private const char EmptyCellSymbol = '.';
    private const int FieldWidth = 20;
    private const int FieldHeight = 10;

    public Renderer() {}


    public void DrawPlayer(Player player)
    {
        if (player == null)
        {
            Console.WriteLine("Ошибка: игрок не существует!");
            return;
        }

        Console.Clear();
        DrawField(player);
        DisplayPlayerInfo(player);
    }

    private void DrawField(Player player)
    {
        Console.WriteLine("=== ИГРОВОЕ ПОЛЕ ===");

        for (int y = 0; y < FieldHeight; y++)
        {
            for (int x = 0; x < FieldWidth; x++)
            {
                if (x == player.PositionX && y == player.PositionY)
                {
                    Console.Write(player.Symbol);
                }
                else
                {
                    Console.Write(EmptyCellSymbol);
                }
                Console.Write(' ');
            }
            Console.WriteLine();
        }
    }

    private void DisplayPlayerInfo(Player player)
    {
        Console.WriteLine();
        Console.WriteLine("=== ИНФОРМАЦИЯ ОБ ИГРОКЕ ===");
        Console.WriteLine($"Позиция: X={player.PositionX}, Y={player.PositionY}");
        Console.WriteLine($"Символ: '{player.Symbol}'");
        Console.WriteLine("============================");
    }

    public void DrawMultiplePlayers(params Player[] players)
    {
        if (players == null || players.Length == 0)
        {
            Console.WriteLine("Нет игроков для отрисовки!");
            return;
        }

        Console.Clear();
        Console.WriteLine("=== ИГРОВОЕ ПОЛЕ (Несколько игроков) ===");

        for (int y = 0; y < FieldHeight; y++)
        {
            for (int x = 0; x < FieldWidth; x++)
            {
                bool playerFound = false;
                char symbol = EmptyCellSymbol;

                foreach (var player in players)
                {
                    if (player != null && x == player.PositionX && y == player.PositionY)
                    {
                        symbol = player.Symbol;
                        playerFound = true;
                        break;
                    }
                }

                Console.Write(symbol);
                Console.Write(' ');
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("=== ИНФОРМАЦИЯ ОБ ИГРОКАХ ===");
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null)
            {
                Console.WriteLine($"Игрок {i + 1}: X={players[i].PositionX}, Y={players[i].PositionY}, Символ='{players[i].Symbol}'");
            }
        }
    }
}

class Program
{
    static void Main()
    {

        Player player1 = new Player(5, 3, '@');
        Player player2 = new Player(10, 7, '&');
        Player player3 = new Player(15, 2, '$');

        Renderer renderer = new Renderer();

        Console.WriteLine("Отрисовка первого игрока:");
        renderer.DrawPlayer(player1);
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();

        player1.Move(2, 1);
        Console.WriteLine("\nПосле перемещения игрока:");
        renderer.DrawPlayer(player1);
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();

        player1.ChangeSymbol('*');
        Console.WriteLine("\nПосле изменения символа игрока:");
        renderer.DrawPlayer(player1);
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();

        Console.WriteLine("\nОтрисовка нескольких игроков:");
        renderer.DrawMultiplePlayers(player1, player2, player3);
        Console.WriteLine("\nНажмите любую клавишу для завершения...");
        Console.ReadKey();
    }
}