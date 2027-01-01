using System.Numerics;
using Raylib_cs;

namespace Dyfodol.Player;

class Bullet
{
    private int bulletSpeed = 400;
    private Texture2D bulletTexture = Raylib.LoadTexture(Path.Join("textures", "player.png"));
    private Vector2 bulletPosition;
    
    public Bullet(Vector2 position) {
        bulletPosition = position;
    }

    public void Update(double deltaTime)
    {
        bulletPosition.Y += bulletSpeed * (float) deltaTime;
    }

    public void Draw()
    {
        Raylib.DrawTextureRec(bulletTexture, new Rectangle(0, 0, bulletTexture.Width, bulletTexture.Height), bulletPosition with {Y = bulletTexture.Height / 2}, Color.White);
    }
}