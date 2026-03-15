using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Dungeon_Slime;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics; // class to interact with the graphics card
    private SpriteBatch _spriteBatch; // 2D rendering

    public Game1() // put core systems initialization here
    {
        /* this initialize and manage the graphics device, it handle tasks like screen res, toggling between fullscreen and windowed mode, and managing the GraphicsDevice class, which is a interface between the game and the GPU
          */
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize() // game related initialization its here
    {
        // TODO: Add your initialization logic here

        base.Initialize();
        // if there is an initialization that depends on a asset, it should be put here, because LoadContent is called after Initialize
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime) // gameTime = delta time in Unity
    {
        if (
            GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
            || Keyboard.GetState().IsKeyDown(Keys.Escape)
        )
            Exit();

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
