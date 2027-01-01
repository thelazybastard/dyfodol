using System.Numerics;
using Raylib_cs;

class Bullet
{
    private int bulletSpeed = 400;
    private Texture2D bulletTexture = Raylib.LoadTexture(Path.Join("textures", "bullet.png"));
    private Vector2 bulletPosition;
    
    public Bullet(Vector2 position) {
        bulletPosition = position;
    }

    public void Update(double deltaTime)
    {
        bulletPosition.Y += bulletSpeed * (float) deltaTime;
    }

    public void Draw(double deltaTime)
    {
        Raylib.DrawTextureRec(bulletTexture, new Rectangle(0, 0, bulletTexture.Width, bulletTexture.Height), bulletPosition, Color.White);
    }
}