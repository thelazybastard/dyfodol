using Raylib_cs;

namespace Dyfodol;

enum GameState
{
    Regular,
    Boss,
    FinalBoss,
}

static class Program
{
    private const int screenWidth = 1280;
    private const int screenHeight = 720;

    private const string name = "Dyfodol";

    private static int currentLevel = 1;

    private const int maxLevels = 5;

    public static void Main()
    {
        Raylib.InitWindow(screenWidth, screenHeight, name);

        Player.Player player = new Player.Player();

        List<Enemy.Enemy> enemies = Utility.loadEnemies(currentLevel);
        
        while (!Raylib.WindowShouldClose())
        {
            Update(ref player, ref enemies);
            Draw(ref player, ref enemies);
        }

        Raylib.CloseWindow();
    }

    public static void Update(ref Player.Player player, ref List<Enemy.Enemy> enemies)
    {
        foreach (var enemy in enemies)
        {
            enemy.Update();
        }

        player.Update();
    }

    public static void Draw(ref Player.Player player, ref List<Enemy.Enemy> enemies)
    {
        Raylib.BeginDrawing();

        Raylib.ClearBackground(Color.White);

        foreach (var enemy in enemies) {
            enemy.Draw();
        }

        player.Draw();
        
        Raylib.EndDrawing();
    }
}