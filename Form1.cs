namespace Tiny_Top_Down_Adventure
{
    public partial class Form1 : Form
    {
        // Load each image once. The two frames per direction show different
        // leg positions, so alternating them makes the hero look like he walks.
        private static readonly Image F1 = Properties.Resources.walkF1;
        private static readonly Image F2 = Properties.Resources.walkF2;
        private static readonly Image B1 = Properties.Resources.walkB1;
        private static readonly Image B2 = Properties.Resources.walkB2;
        private static readonly Image L1 = Properties.Resources.walkL1;
        private static readonly Image L2 = Properties.Resources.walkL2;
        private static readonly Image R1 = Properties.Resources.walkR1;
        private static readonly Image R2 = Properties.Resources.walkR2;
        private static readonly Image bush1 = Properties.Resources.bush1;

        private static readonly Image fence = Properties.Resources.fence;

        // x and y locate the hero's top left corner inside pictureBox2.
        // Fields keep their values between key presses. Start facing forwards.
        private int x = 20;
        private int y = 20;
        private Image man = F1;
        private const int StepSize = 5; // Pixels per key press.
        private readonly Rectangle bushBounds;
        struct Obstacle

        {
            public Image imageName;

            public int xLoc;

            public int yLoc;

            public int width;

            public int height;

            public Rectangle bounds;

        }

        Obstacle[] obstacles = new Obstacle[3]; //3 objects in array, fixed and can't be changed

        public Form1()
        {
            // Create the controls and connect the Paint event before using them.
            InitializeComponent();
            pictureBox2.BackgroundImage = Properties.Resources.background;
            pictureBox2.BackgroundImageLayout = ImageLayout.Tile;

            // The worksheet's x = 500 would put the bush outside this play area.
            // Subtract its size first, then split the spare space equally.
            const int bushWidth = 60;
            const int bushHeight = 40;
            int bushX = (pictureBox2.ClientSize.Width - bushWidth) / 2;
            int bushY = (pictureBox2.ClientSize.Height - bushHeight) / 2;
            bushBounds = new Rectangle(bushX, bushY, bushWidth, bushHeight);

            // Let the form receive keys before the control with keyboard focus.
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
        }

        private void pictureBox2_Paint(object? sender, PaintEventArgs e)
        {
            // Windows paints the tiled grass first. Paint can run whenever the
            // window is uncovered, so only draw here and move in KeyDown.
            e.Graphics.DrawImage(man, x, y, man.Width, man.Height);

            // Use the same rectangle for the image, red test outline and collision.
            // The outline shows which parts of the bush block the hero.
            e.Graphics.DrawImage(bush1, bushBounds);
            e.Graphics.DrawRectangle(Pens.Red, bushBounds);
            for (int i = 0; i < 3; i++)

            {
                e.Graphics.DrawImage(
                    obstacles[i].imageName, 
                    obstacles[i].xLoc, 
                    obstacles[i].yLoc, 
                    obstacles[i].width, 
                    obstacles[i].height);
            }
        }

        private bool CheckCollision()
        {
            // Each walking frame is 45 by 57 pixels. Use its actual dimensions
            // so the hero's collision rectangle matches the image on screen.
            Rectangle manBounds = new Rectangle(x, y, man.Width, man.Height);

            // IntersectsWith returns true if the rectangles overlap. Edges can
            // touch without overlapping, allowing the hero to walk alongside.
            return manBounds.IntersectsWith(bushBounds);
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            // Remember the last safe position before trying the requested step.
            int oldX = x;
            int oldY = y;

            // Screen coordinates increase rightwards and downwards, so W
            // subtracts from y. Each key also alternates its two walking frames.
            switch (e.KeyCode)
            {
                case Keys.W:
                    y -= StepSize;
                    if (man == B1)
                    {
                        man = B2;
                    }
                    else
                    {
                        man = B1;
                    }
                    break;
                case Keys.A:
                    x -= StepSize;
                    if (man == L1)
                    {
                        man = L2;
                    }
                    else
                    {
                        man = L1;
                    }
                    break;
                case Keys.S:
                    y += StepSize;
                    if (man == F1)
                    {
                        man = F2;
                    }
                    else
                    {
                        man = F1;
                    }
                    break;
                case Keys.D:
                    x += StepSize;
                    if (man == R1)
                    {
                        man = R2;
                    }
                    else
                    {
                        man = R1;
                    }
                    break;
                default:
                    return; // Ignore unrelated keys without repainting.
            }

            // Subtract the hero's size so his right edge and feet stay inside.
            // Clamp limits each coordinate to the range from zero to that edge.
            int maxX = Math.Max(0, pictureBox2.ClientSize.Width - man.Width);
            int maxY = Math.Max(0, pictureBox2.ClientSize.Height - man.Height);
            x = Math.Clamp(x, 0, maxX);
            y = Math.Clamp(y, 0, maxY);

            // All four directions reach this check. If the step would enter the
            // bush, bounce back to the saved position before drawing the frame.
            // This also lets the next key move the hero away immediately.
            if (CheckCollision())
            {
                x = oldX;
                y = oldY;
            }

            // Request a repaint to clear the previous frame and show the new one.
            pictureBox2.Invalidate();
            e.Handled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            obstacles[0] = new Obstacle
            {
                imageName = fence,
                xLoc = 500,
                yLoc = 450,
                width = 48,
                height = 22,
                bounds = new Rectangle(500, 450, 48, 22)
            };

            obstacles[1] = new  Obstacle
            {
                imageName = fence,
                xLoc = 350,
                yLoc = 400,
                width = 48,
                height = 22,
                bounds = new Rectangle(350, 400, 48, 22)
            };
            


            obstacles[2] = new Obstacle
            {
                imageName = fence,
                xLoc = 580,
                yLoc = 300,
                width = 48,
                height = 22,
                bounds = new Rectangle(580, 300, 48, 22)
            };
        }
    }
}
