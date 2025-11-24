using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace FlappyBird;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private SpriteFont font;
    private decimal score = 0;

    //For input handling
    bool mousePressed = false;

    //Game state
    bool gameOver = true;
    bool restartRequired = false;

    //List of sprites and other game objects. 
    List<Sprite> sprites;
    Player player;
    Sprite playbuttonSprite;

    
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();

    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        sprites = new();
        font = Content.Load<SpriteFont>("Fonts/gameFont"); // Load the font for the score display

        //Load the textures 
        Texture2D fbTexture = Content.Load<Texture2D>("FlappyBird");
        Texture2D paTexture = Content.Load<Texture2D>("PipeAbove");
        Texture2D pbTexture = Content.Load<Texture2D>("PipeBelow");
        Texture2D playButton = Content.Load<Texture2D>("Play");

        //Create the play button sprite
        playbuttonSprite = new Sprite(5f, playButton, new Vector2(250, 200));

        //Create the player and pipes
        player = new Player(4f, fbTexture, new Vector2(100, 200));

        sprites.Add(new Pipe(5f, paTexture, new Vector2(1000, -700)));
        sprites.Add(new Pipe(5f, pbTexture, new Vector2(1000, 250)));

        sprites.Add(new Pipe(5f, paTexture, new Vector2(1300, -600)));
        sprites.Add(new Pipe(5f, pbTexture, new Vector2(1300, 350)));

        sprites.Add(new Pipe(5f, paTexture, new Vector2(1600, -500)));
        sprites.Add(new Pipe(5f, pbTexture, new Vector2(1600, 450)));



    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        //Input: Checks that the mouse press is registered once. This is for testing only.
#region
        if (!mousePressed && Mouse.GetState().LeftButton == ButtonState.Pressed)
        {
            mousePressed = true;
            Debug.WriteLine("Left button pressed");
        }
        if (Mouse.GetState().LeftButton == ButtonState.Released)
        {
            mousePressed = false;
        }
        #endregion
        //Input: Checks for mouse press to start the game. Game starts with gameOver state == true. 
        if (playbuttonSprite.Rect.Intersects(new Rectangle(Mouse.GetState().X, Mouse.GetState().Y, 1, 1)) && mousePressed)
        {
            if(restartRequired)
            {
                foreach (var sprite in sprites)
                {
                    sprite.ResetPosition(); // Reset each sprite's position
                }
                player.ResetPosition(); // Reset the player's position
                restartRequired = false; // Reset the flag
                gameOver = false; // Reset the game over state
                score = 0; // Reset score on game over
            }
            else if (!restartRequired)
            {
            gameOver = false;
            }              

        }

        
        //If the game is over, the player/pipes cannot move.
        if (!gameOver)
        {
            //Collision check
            foreach (var sprite in sprites)
            {
                sprite.Update(gameTime);
                if (sprite.Rect.Intersects(player.Rect))
                {
                    gameOver = true;
                    restartRequired = true;                    
                }
                //Score calculation

                if (sprite.position.X == 100)
                {
                    score += 0.5m;
                }
                //Reset the pipes
                if (sprite.position.X == -200)
                {
                    sprite.position.X = 890;
                }
            }
            player.Update(gameTime);           

            base.Update(gameTime);
        }


    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp); //this override helps achieve the desired sharpness for Pixel art
        
        _spriteBatch.DrawString(font, "Score: " + (int)score, Vector2.Zero, Color.White);
        foreach (var sprite in sprites)
        {
            sprite.Draw(_spriteBatch);
        }
        player.Draw(_spriteBatch);
        if (gameOver)
        {
            playbuttonSprite.Draw(_spriteBatch);

        }

        _spriteBatch.End();


        base.Draw(gameTime);
    }
}
