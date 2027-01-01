using System.Dynamic;
using System.Numerics;
using Raylib_cs;

namespace Dyfodol.Player;

class Player
{
    private int health = 100;

    private bool specialCooldown = false;
    private int specialCooldownLength = 10;


    private int attackCooldownLength = 2;
    private bool attackCooldown = true;


    private bool heavyCooldown = false;
    private int heavyCooldownLength = 5; // in miliseconds

    private Texture2D playerTexture = Raylib.LoadTexture(Path.Join("textures", "player.png"));
    private Rectangle collisionShape;

    private int movementSpeed = 300;

    private bool canDash = true;
    private double dashStarted = 0.0;
    private double dashCooldownLength = 5;
    private int dashSpeed = 10000000;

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
        bool dash = Raylib.IsKeyDown(KeyboardKey.Space);

        if (!(keyRight && keyLeft)) direction.X = 0;
        if (!(keyRight && keyLeft)) direction.Y = 0;

        if (keyRight) direction.X = 1;
        if (keyLeft) direction.X = -1;
        if (keyUp) direction.Y = -1;
        if (keyDown) direction.Y = 1;

        int speed;
        if (dash && canDash)
        {
            
            canDash = false;
            speed = dashSpeed;
            dashStarted = Raylib.GetTime();
        }
        else
        {
            speed = movementSpeed;
        }


        if (Raylib.GetTime() - dashStarted > dashCooldownLength) canDash = true;
        position +=  speed * Raymath.Vector2Normalize(direction) * deltaTime;
    }

    public void DepleteHealth()
    {
        health -= 10;
    }
}