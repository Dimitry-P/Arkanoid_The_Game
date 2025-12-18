using System;
using SFML.Graphics;
using SFML.Window;
using SFML.System;
using System.Reflection;
using static SFML.Graphics.Text;

class Program
{
    static RenderWindow window;

    static Texture ballTexture;
    static Texture blockTexture;
    static Texture stickTexture;

    static Sprite stick;
    static Sprite[] block;
    static Sprite vacuum;

    static Ball ball;
    static Text text;

    static Clock clock = new Clock();
    static float timeDelay = 10.0f;
    static float number = 0;

    static void SetStartPosition()
    {
        int index = 0;
        for (int y = 0; y < 10; y++)
        {
            for (int x = 0; x < 10; x++)
            {
                block[index].Position = new Vector2f(x * (block[index].TextureRect.Width + 15) + 75,
                    y * (block[index].TextureRect.Height + 15) + 50);
                index++;
            }
        }
        stick.Position = new Vector2f(400, 500);
        ball.sprite.Position = new Vector2f(375, 400);
    }
    static void Main()
    {
        window = new RenderWindow(new VideoMode(800, 600), "Game");
        window.SetFramerateLimit(60);
        window.Closed += Window_Closed;

        ballTexture = new Texture("Ball.png");
        stickTexture = new Texture("Stick.png");
        blockTexture = new Texture("Block.png");

        stick = new Sprite(stickTexture);
        block = new Sprite[100];
        ball = new Ball(ballTexture);

        text = new Text();
        text.Font = new SFML.Graphics.Font("comic.ttf");
        text.FillColor = Color.White;
        text.Position = new Vector2f(300, 300);
        text.DisplayedString = "GAME OVER";

        for (int i = 0; i < block.Length; i++) block[i] = new Sprite(blockTexture);
        SetStartPosition();

        while (window.IsOpen == true)
        {
            window.Clear();
            window.DispatchEvents();

            if (number == 5)
            {
                if (clock.ElapsedTime.AsSeconds() <= timeDelay)
                {
                    for (int i = 0; i < block.Length; i++)
                    {
                        block[i].Position = new Vector2f(1000, 1000);
                        stick.Position = new Vector2f(1000, 5000);
                        ball.sprite.Position = new Vector2f(3750, 4000);
                    }
                    window.Draw(text);
                }
            }

            stick.Position = new Vector2f(Mouse.GetPosition(window).X - stick.Texture.Size.X * 0.5f, stick.Position.Y);
            window.Draw(stick);

            ball.CheckCollision(stick, "Stick");
            for (int i = 0; i < block.Length; i++)
            {
                if (ball.CheckCollision(block[i], "Block"))
                {
                    block[i].Position = new Vector2f(1000, 1000);
                    number++;
                }
            }

            if (Mouse.IsButtonPressed(Mouse.Button.Left) == true)
            {
                ball.Start(5, new Vector2f(0, -1));
            }
            ball.Move(new Vector2i(0, 0), new Vector2i(800, 600));
            for (int i = 0; i < block.Length; i++)
            {
                window.Draw(block[i]);
            }
            window.Draw(ball.sprite);
            window.Display();
        }
    }

    private static void Window_Closed(object sender, EventArgs e)
    {
        window.Close();
    }
}
