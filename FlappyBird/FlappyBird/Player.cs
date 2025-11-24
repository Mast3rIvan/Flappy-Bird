using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlappyBird
{
    class Player : Sprite
    {
        public Player(float scale, Texture2D texture, Vector2 position) : base(scale, texture, position)
        {
        }
        public override void Update(GameTime gameTime)
        {
            position.Y += 4; // Gravity effect
            
            base.Update(gameTime);
            //Input handling for the player
            if (Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                position.Y -= 8;
            }
            
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, Rect, Color.White);
        }
    }
}
