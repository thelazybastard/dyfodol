using Raylib_cs;
using Dyfodol.Player;
using Dyfodol.Enemy;

namespace Dyfodol;

static class Program
{
    private const int screenWidth = 1280;
    private const int screenHeight = 720;

    private const string name = "Dyfodol";

    public static void Main()
    {
        Raylib.InitWindow(screenWidth, screenHeight, name);

        Player.Player player = new Player.Player();
        
        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw(ref player);
        }

        Raylib.CloseWindow();
    }

    public static void Update()
    {
        
    }

    public static void Draw(ref Player.Player player)
    {
        Raylib.BeginDrawing();

        Raylib.ClearBackground(Color.White);

        player.Draw();
        
        Raylib.EndDrawing();
    }
}