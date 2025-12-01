using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // Aici tin minte pozitia camerei
        private int eyePosX = 0, eyePosY = 0, eyePosZ = 150;

        // Vectori pentru texturi si pentru imaginile care sunt acum pe ecran
        private int[] slotTextures = new int[4];
        private int[] currentReelImages = new int[3];
        private Random rnd = new Random();

        // Variabile pentru timer si animatie
        private int cyclesLeft = 0;
        private Timer slotTimer;
        private bool showSlotMachine = true;

        public Form1()
        {
            InitializeComponent();

            // Creez timerul si setez viteza
            slotTimer = new Timer();
            slotTimer.Interval = 500;
            slotTimer.Tick += SlotTimer_Tick;

            // La inceput pun niste imagini la intamplare
            currentReelImages[0] = rnd.Next(0, 4);
            currentReelImages[1] = rnd.Next(0, 4);
            currentReelImages[2] = rnd.Next(0, 4);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Fac fundalul negru
            GL.ClearColor(Color.Black);
            GL.Enable(EnableCap.DepthTest);
            // Incarc imaginile din folder
            LoadSlotTextures();
        }

        private void glControl1_Paint(object sender, PaintEventArgs e)
        {
            // Curat ecranul ca sa pot desena din nou
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // Aici setez camera si perspectiva 3D
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, glControl1.Width / (float)glControl1.Height, 1, 1000);
            Matrix4 lookat = Matrix4.LookAt(eyePosX, eyePosY, eyePosZ, 0, 0, 0, 0, 1, 0);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspective);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref lookat);

            // Daca trebuie, desenez aparatul
            if (showSlotMachine)
            {
                DeseneazaSlotMachine();
            }

            // Afisez tot ce am desenat
            glControl1.SwapBuffers();
        }

        private void btnSpin_Click(object sender, EventArgs e)
        {
            // Daca se invarte deja, nu fac nimic
            if (slotTimer.Enabled) return;

            // Iau valoarea din casuta sau pun 20 daca nu e nimic
            if (numCycles != null)
                cyclesLeft = (int)numCycles.Value;
            else
                cyclesLeft = 20;

            // Pornesc timerul
            slotTimer.Start();
        }

        private void SlotTimer_Tick(object sender, EventArgs e)
        {
            // Schimb imaginile la intamplare
            currentReelImages[0] = rnd.Next(0, 4);
            currentReelImages[1] = rnd.Next(0, 4);
            currentReelImages[2] = rnd.Next(0, 4);

            // Ii zic sa deseneze imediat ca sa vad schimbarea
            glControl1.Refresh();

            // Verific daca am castigat chiar acum
            if (currentReelImages[0] == currentReelImages[1] &&
                currentReelImages[1] == currentReelImages[2])
            {
                // Oprim tot daca am castigat
                slotTimer.Stop();

                MessageBox.Show("JACKPOT! Ai prins combinatia din zbor!", "Victorie Instantanee");
                return;
            }

            // Daca mai am rotiri scad contorul
            if (cyclesLeft > 0)
            {
                cyclesLeft--;
            }
            else
            {
                // Daca s-a terminat timpul si nu am castigat
                slotTimer.Stop();
                MessageBox.Show("S-au terminat rotirile. Ai pierdut.", "Ghinion");
            }
        }

        private void DeseneazaSlotMachine()
        {
            // Activez texturile si transparenta
            GL.Enable(EnableCap.Texture2D);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.Color3(Color.White);

            float w = 30.0f;
            float h = 40.0f;
            float gap = 5.0f;

            // Desenez primul slot
            GL.BindTexture(TextureTarget.Texture2D, slotTextures[currentReelImages[0]]);
            DesenareQuad(-w - gap, 0, w, h);

            // Desenez al doilea slot
            GL.BindTexture(TextureTarget.Texture2D, slotTextures[currentReelImages[1]]);
            DesenareQuad(0, 0, w, h);

            // Desenez al treilea slot
            GL.BindTexture(TextureTarget.Texture2D, slotTextures[currentReelImages[2]]);
            DesenareQuad(w + gap, 0, w, h);

            // Opresc texturile
            GL.Disable(EnableCap.Texture2D);
            GL.Disable(EnableCap.Blend);
        }

        private void DesenareQuad(float xCenter, float yCenter, float w, float h)
        {
            float halfW = w / 2;
            float halfH = h / 2;

            GL.Begin(PrimitiveType.Quads);

            // Aici pun coordonatele texturii si ale patratului
            // Le-am pus invers pe Y ca sa nu apara imaginea rasturnata
            GL.TexCoord2(0.0, 0.0);
            GL.Vertex3(xCenter - halfW, yCenter + halfH, 0);

            GL.TexCoord2(0.0, 1.0);
            GL.Vertex3(xCenter - halfW, yCenter - halfH, 0);

            GL.TexCoord2(1.0, 1.0);
            GL.Vertex3(xCenter + halfW, yCenter - halfH, 0);

            GL.TexCoord2(1.0, 0.0);
            GL.Vertex3(xCenter + halfW, yCenter + halfH, 0);

            GL.End();
        }

        private void LoadSlotTextures()
        {
            // Generez id-uri pentru 4 texturi
            GL.GenTextures(4, slotTextures);
            string[] files = { "icon1.png", "icon2.png", "icon3.png", "icon4.png" };

            // Incarc fiecare fisier
            for (int i = 0; i < 4; i++)
            {
                if (System.IO.File.Exists(files[i]))
                {
                    LoadTextureFromFile(slotTextures[i], files[i]);
                }
            }
        }

        private void LoadTextureFromFile(int textureId, string filename)
        {
            // Deschid imaginea cu Bitmap
            Bitmap bmp = new Bitmap(filename);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height),
                ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            // O trimit la placa video
            GL.BindTexture(TextureTarget.Texture2D, textureId);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
                bmp.Width, bmp.Height, 0, OpenTK.Graphics.OpenGL.PixelFormat.Bgra,
                PixelType.UnsignedByte, data.Scan0);

            // Eliberez memoria
            bmp.UnlockBits(data);

            // Setez filtre ca sa se vada clar
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (float)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (float)TextureMagFilter.Linear);
        }
    }
}