using System.Numerics;
using Raylib_cs;

namespace Dyfodol.Player;

class Player
{
    private int health = 100;

    private bool specialCooldown = false;
    private int specialCooldownLength = 10000; // in milliseconds


    private int attackCooldownLength = 500; // in milliseconds
    private bool attackCooldown = true;


    private bool heavyCooldown = false;
    private int heavyCooldownLength = 2000; // in miliseconds

    private Texture2D playerTexture = Raylib.LoadTexture(Path.Join("textures", "player.png"));
    private Rectangle collisionShape;

    private int movementSpeed = 300;

    private Vector2 direction = new Vector2(0,0);
    private Vector2 position;
    
    public void Init()
    {
        position = new Vector2(Raylib.GetScreenWidth() / 2 - playerTexture.Width, Raylib.GetScreenHeight() / 2);
        collisionShape = new Rectangle(0,0,playerTexture.Width, playerTexture.Height);
    }

    public void Update(float deltaTime)
    {
        Input(deltaTime);
    }

    public void Draw()
    {
        
        Raylib.DrawTextureRec(playerTexture, collisionShape, position, Color.White);
    }

    private void Input(float deltaTime)
    {
        bool keyRight = Raylib.IsKeyDown(KeyboardKey.D);
        bool keyLeft = Raylib.IsKeyDown(KeyboardKey.A);
        bool keyUp = Raylib.IsKeyDown(KeyboardKey.W);
        bool keyDown = Raylib.IsKeyDown(KeyboardKey.S);
        bool dash = Raylib.IsKeyPressed(KeyboardKey.Space);

        if (!(keyRight && keyLeft)) direction.X = 0;
        if (!(keyRight && keyLeft)) direction.Y = 0;

        if (keyRight) direction.X = 1;
        if (keyLeft) direction.X = -1;
        if (keyUp) direction.Y = -1;
        if (keyDown) direction.Y = 1;

        position +=  movementSpeed * Raymath.Vector2Normalize(direction) * deltaTime;
    }
}