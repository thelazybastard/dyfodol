using Raylib_cs;

namespace Dyfodol.Utility;

static class Utility
{
//     static List<Texture2D> frameLoader(string spritesheet)
//     {
        
//     }

//     static Texture2D backgroundLoader()
//     {
        
//     }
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