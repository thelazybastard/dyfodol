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

    private static GameState gameState = GameState.Regular;

    private static float test = 20;

    private static Player.Player player;
    private static List<Enemy.Enemy> enemies;

    private static Dictionary<string, Music> music;
    private static Utility.MusicPlayer musicPlayer;

    public static void Main()
    {
        Raylib.InitWindow(screenWidth, screenHeight, name);
        Raylib.InitAudioDevice();

        player = new Player.Player();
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
        musicPlayer.Update();
        foreach (var enemy in enemies)
        {
            enemy.Update();
        }

        player.Update();
    }

    public static void Draw()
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