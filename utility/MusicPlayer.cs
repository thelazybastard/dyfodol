using Raylib_cs;

namespace Dyfodol.Utility;

class MusicPlayer
{
    private Music music;

    public MusicPlayer(Music musicName) {
        music = musicName;
        Raylib.PlayMusicStream(music);
    }

    public void Update()
    {
        Raylib.UpdateMusicStream(music);
    }

    public void UpdateMusic(Music musicName)
    {
        Raylib.PauseMusicStream(music);
        music = musicName;
        Raylib.PlayMusicStream(music);
    }
}