using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace dyfodol;

enum GameState
{
    Menu,
    RegularFight,
    Boss,
    GameOver,
    Victory,
}

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _playerTexture;
    private Texture2D _bulletTexture;
    private Texture2D _rocketTexture;

    private Song _battleMusic;
    private Song _menuMusic;

    private Rectangle _startButton;

    private SpriteFont _font;

    private GameState _gameState;

    private Rectangle _screen;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        MediaPlayer.IsRepeating = true;
        if (MediaPlayer.State == MediaState.Playing) MediaPlayer.Stop();

        _gameState = GameState.Menu;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _screen = GraphicsDevice.Viewport.Bounds;

        // TODO: use this.Content to load your game content here
        _playerTexture = Content.Load<Texture2D>("player");
        _bulletTexture = Content.Load<Texture2D>("bullet");
        _rocketTexture = Content.Load<Texture2D>("rocket");

        _battleMusic = Content.Load<Song>("battle_music");
        _menuMusic = Content.Load<Song>("menu");

        Point buttonSize = new Point(200, 100);
        _startButton = new Rectangle(new Point((_screen.Width / 2) - buttonSize.X, _screen.Height / 3), buttonSize);
        
        MediaPlayer.Play(_menuMusic);
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin();

        switch (_gameState)
        {
            case GameState.Menu:
            break;
            case GameState.RegularFight:
            break;
            case GameState.Boss:
            break;
            case GameState.GameOver:
            break;
            case GameState.Victory:
            break;
                
        }

        base.Draw(gameTime);
    }
}
