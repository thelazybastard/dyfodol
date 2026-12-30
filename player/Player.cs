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

    private List<Texture2D>? frames;
    private Texture2D frame;
    private Texture2D defaultFrame;

    private Rectangle collisionShape;

    private int movementSpeed = 300;
    private int animationSpeed = 5;
    private int dashSpeed = 500;
    
    private MovementState movementState = MovementState.Regular;

    public void Update()
    {
        
    }

    public void Draw()
    {
        
    }
}