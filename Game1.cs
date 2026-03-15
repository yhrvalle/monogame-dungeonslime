using Enthalpy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Dungeon_Slime;

public class Game1 : Core
{
    private Texture2D _blackblocko;

    public Game1()
        : base("Dungeon Slime", 1280, 720, false) { }

    protected override void Initialize() // game related initialization its here
    {
        // TODO: Add your initialization logic here

        base.Initialize();
        // if there is an initialization that depends on a asset, it should be put here, because LoadContent is called after Initialize
    }

    protected override void LoadContent()
    {
        // TODO: use this.Content to load your game content here
        _blackblocko = Content.Load<Texture2D>("Images/BlackBlocko");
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
        SpriteBatch.Begin();
        SpriteBatch.Draw(_blackblocko, new Vector2(100, 100), Color.White);
        SpriteBatch.End();

        base.Draw(gameTime);
    }
}
