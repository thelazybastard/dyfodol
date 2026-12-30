using System.Reflection.Metadata;
using Raylib_cs;

namespace Dyfodol;

static class Program
{
    private const int screenWidth = 1280;
    private const int screenHeight = 720;

    private const string name = "Dyfodol";

    public static void Main()
    {
        Raylib.InitWindow(screenWidth, screenHeight, name);
        
        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw();
        }

        Raylib.CloseWindow();
    }

    public static void Update()
    {
        
    }

    public static void Draw()
    {
        Raylib.BeginDrawing();

        Raylib.ClearBackground(Color.White);


        
        Raylib.EndDrawing();
    }
}