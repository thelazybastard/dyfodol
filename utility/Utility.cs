using Raylib_cs;

namespace Dyfodol.Utility;

static class Utility
{    
    static List<Rectangle> frameLoader(ref Texture2D spritesheet, int row, int column)
    {
        List<Rectangle> frames = [];

        int frameWidth = spritesheet.Width / column;
        int frameHeight = spritesheet.Height / row;

        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < column; j++)
            {
                frames.Add(new Rectangle(frameWidth * j, frameHeight * i, frameWidth, frameHeight));
            }
        }

        return frames;
    }

    public static List<Enemy.Enemy> loadEnemies(int level)
    {
        List<Enemy.Enemy> enemies = [];
        for (int i = 0, max = level * 10; i < max; i++)
        {
            enemies.Add(new Enemy.Enemy());
        }

        return enemies;
    }
}