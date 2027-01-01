using System.Net;
using Raylib_cs;

namespace Dyfodol;

enum GameState
{
    Regular,
    Boss,
    FinalBoss,
    GameOver,
}

static class Program
{
    private const int screenWidth = 1280;
    private const int screenHeight = 720;
    private const string name = "Dyfodol";

    private static int currentLevel = 1;
    private const int maxLevels = 5;
    private static GameState gameState = GameState.Regular;
    
    private static Player.Player? player;
    private static List<Enemy.Enemy> enemies = [];
    private static Dictionary<string, Music>? music;
    private static Utility.MusicPlayer? musicPlayer;

    public static void Main()
    {
        Raylib.InitWindow(screenWidth, screenHeight, name);
        Raylib.InitAudioDevice();


        player = new Player.Player();
        player.Init();
        enemies = Utility.Utility.loadEnemies(currentLevel);

        music = new Dictionary<string, Music> {
            {"battle", Raylib.LoadMusicStream(Path.Join("sounds", "battle_music.wav"))},
        };
        
        musicPlayer = new Utility.MusicPlayer(music["battle"]);
        
        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw();
        }
        
        Raylib.CloseWindow();
    }

    public static void Update()
    {
        float deltaTime = Raylib.GetFrameTime();

        musicPlayer?.Update();
        foreach (var enemy in enemies)
        {
            enemy.Update();
            if (Raylib.CheckCollisionRecs(player.ReturnCollisionShape(), enemy.ReturnCollisionShape())) {
                player.DepleteHealth();
            }
        }

        player?.Update(deltaTime);

        if (player?.Health() <= 0) {
            gameState = GameState.GameOver;
        }
    }

    public static void Draw()
    {
        Raylib.BeginDrawing();

        Raylib.ClearBackground(Color.Black);

        foreach (var enemy in enemies) {
            enemy.Draw();
        }

        player?.Draw();
        
        Raylib.EndDrawing();
    }
}