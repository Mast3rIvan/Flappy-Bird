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
    class Pipe : Sprite
    {
        public Pipe(float scale, Texture2D texture, Vector2 position) : base(scale, texture, position)
        {
        }
        public override void Update(GameTime gameTime)
        {
            position.X -= 5;
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, Rect, Color.White);
        }
    }
}
