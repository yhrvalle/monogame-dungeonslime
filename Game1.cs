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
        SpriteBatch.Draw(
            _blackblocko,
            new Vector2(Window.ClientBounds.Width * 0.5f, Window.ClientBounds.Height * 0.5f), // with origin parameter setted to the center of the texture, doesnt need to use the texture size to calculate the position.
            null, // requires and Rectangle object to "cut" the texture.
            Color.White * 0.5f, // multiplying this value changes the opacity
            MathHelper.ToRadians(45),
            new Vector2(_blackblocko.Width, _blackblocko.Height) * 0.5f, // origin parameter
            1f,
            SpriteEffects.None, // its used to flip the sprite, using the bitwise or can be flipped in both axis
            0f // layer depth
        );
        SpriteBatch.End();

        base.Draw(gameTime);
    }
}
