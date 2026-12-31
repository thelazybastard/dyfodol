using System.Numerics;
using Raylib_cs;

namespace Dyfodol.Player;

enum MovementState
{
    Regular,
    Dash,
}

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
    private int dashSpeed = 500;

    private Vector2 direction = new Vector2(0,0);
    private Vector2 position;
    
    private MovementState movementState = MovementState.Regular;

    public void Init()
    {
        position = new Vector2(Raylib.GetScreenWidth() / 2 - playerTexture.Width, Raylib.GetScreenHeight() / 2);
        collisionShape = new Rectangle(0,0,playerTexture.Width, playerTexture.Height);
    }

    public void Update(float deltaTime)
    {
        // TODO: FIX BROKEN NORMALIZATION ON MOVEMENT. PLAYER MOVES TWICE AS FAST ON DIAGONAL MOVEMENT
        bool keyRight = Raylib.IsKeyDown(KeyboardKey.D);
        bool keyLeft = Raylib.IsKeyDown(KeyboardKey.A);
        bool keyUp = Raylib.IsKeyDown(KeyboardKey.W);
        bool keyDown = Raylib.IsKeyDown(KeyboardKey.S);

        if (!(keyRight && keyLeft)) direction.X = 0;
        if (!(keyRight && keyLeft)) direction.Y = 0;

        direction = Raymath.Vector2Normalize(direction);

        if (keyRight) direction.X = 1;
        if (keyLeft) direction.X = -1;
        if (keyUp) direction.Y = -1;
        if (keyDown) direction.Y = 1;

        position.X += movementSpeed * deltaTime * direction.X;
        position.Y += movementSpeed * deltaTime * direction.Y;
    }

    public void Draw()
    {
        
        Raylib.DrawTextureRec(playerTexture, collisionShape, position, Color.White);
    }
}