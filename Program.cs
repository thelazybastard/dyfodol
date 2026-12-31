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
    
    private static Player.Player? player;
    private static List<Enemy.Enemy> enemies = [];

    private static Dictionary<string, Music>? music;
    private static Utility.MusicPlayer? musicPlayer;

    public static void Main()
    {
        Raylib.InitWindow(screenWidth, screenHeight, name);
        Raylib.InitAudioDevice();

        Texture2D test = Raylib.LoadTexture(Path.Join("textures", "player.png"));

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
            Draw(test);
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
        }

        player?.Update(deltaTime);
    }

    public static void Draw(Texture2D test)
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