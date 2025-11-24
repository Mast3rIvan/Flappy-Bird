using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlappyBird
{
    class Sprite
    {
        public float scale;
        public Texture2D texture;
        public Vector2 position;

        private Vector2 originalPosition; // Store the original position
        public Rectangle Rect
        {
            get
            {
                return new Rectangle(

                    (int)position.X,
                    (int)position.Y,
                    texture.Width *(int)scale,
                    texture.Height * (int)scale
                );
            }
        }

        public Sprite(float scale, Texture2D texture, Vector2 position)
        {
            this.scale = scale;
            this.texture = texture;
            this.position = position;
            this.originalPosition = position; 
        }
        public virtual void  Update(GameTime gameTime)
        {
        }
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, Rect, Color.White);
        }
        public void ResetPosition()
        {
            position = originalPosition; // Reset to the original position
        }
    }
}
