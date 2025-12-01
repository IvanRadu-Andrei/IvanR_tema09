using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace OpenTK_winforms_z02
{
    public partial class Form1 : Form
    {

        // Variabile pentru controlul camerei 
        private int eyePosX, eyePosY, eyePosZ;

        private Point mousePos;
        private float camDepth;

        // Stari pentru mouse
        private bool statusControlMouse2D, statusControlMouse3D, statusMouseDown;

        // Stare pentru afisarea axelor de coordonate
        private bool statusControlAxe;

        // Stari pentru iluminare 
        private bool lightON;
        private bool lightON_0;

        // Stare pentru desenarea cubului (TRIANGLES, QUADS, OFF)
        private string statusCube;

        // Stare pentru desenarea cuburilor transparente 
        private bool statusBlend = false;

        // Variabile pentru texturi
        private int[] textures = new int[2];
        private bool brick;
        private int colorTex;

        // Stari individuale pentru fiecare tip de cub texturat
        private bool statusCubeT;
        private bool statusCubeTex1;
        private bool statusCubeTex2;
        private bool statusCubeTex3;
        private bool statusPiramida; // Stare pentru piramida
        private bool statusCubeTex4;

        // Matricea de varfuri (coordonate X, Y, Z)
        private int[,] arrVertex = new int[50, 3];
        private int nVertex;

        // Lista de indici pentru cubul facut din patrate 
        private int[] arrQuadsList = new int[100];
        private int nQuadsList;

        // Lista de indici pentru cubul facut din triunghiuri
        private int[] arrTrianglesList = new int[100];
        private int nTrianglesList;

        // Numele fisierelor text cu coordonate
        private string fileVertex = "vertexList.txt";
        private string fileQList = "quadsVertexList.txt";
        private string fileTList = "trianglesVertexList.txt";
        private bool statusFiles;

        // Valorile implicite pentru lumina (ambientala, difuza, speculara, pozitie)
        private float[] valuesAmbientTemplate0 = new float[] { 0.1f, 0.1f, 0.1f, 1.0f };
        private float[] valuesDiffuseTemplate0 = new float[] { 1.0f, 1.0f, 1.0f, 1.0f };
        private float[] valuesSpecularTemplate0 = new float[] { 0.1f, 0.1f, 0.1f, 1.0f };
        private float[] valuesPositionTemplate0 = new float[] { 0.0f, 0.0f, 5.0f, 1.0f };

        // Vectori care retin valorile curente ale luminii
        private float[] valuesAmbient0 = new float[4];
        private float[] valuesDiffuse0 = new float[4];
        private float[] valuesSpecular0 = new float[4];
        private float[] valuesPosition0 = new float[4];


        // Constructorul formularului
        public Form1()
        {
            InitializeComponent();
        }

        // Se apeleaza cand se incarca formularul
        private void Form1_Load(object sender, EventArgs e)
        {
            SetupValues();
            SetupWindowGUI();
        }

        // Seteaza valorile initiale pentru camera si lumini
        private void SetupValues()
        {
            eyePosX = 100;
            eyePosY = 100;
            eyePosZ = 50;

            camDepth = 1.04f;

            setLight0Values();

            // Seteaza valorile controalelor numerice de pe interfata
            numericXeye.Value = eyePosX;
            numericYeye.Value = eyePosY;
            numericZeye.Value = eyePosZ;

            // Dezactiveaza cuburile texturate la pornire
            statusCubeTex1 = false;
            statusCubeTex2 = false;
            statusCubeTex3 = false;
            statusCubeTex4 = false;
            brick = true;
            colorTex = 0;
        }

        // Configureaza interfata grafica la pornire
        private void SetupWindowGUI()
        {
            setControlMouse2D(false);
            setControlMouse3D(false);

            numericCameraDepth.Value = (int)camDepth;

            setControlAxe(true); // Porneste axele

            setCubeStatus("OFF");
            setIlluminationStatus(false); // Opreste lumina
            setSource0Status(false);

            // Seteaza controalele pentru pozitia si culoarea luminii
            setTrackLigh0Default();
            setColorAmbientLigh0Default();
            setColorDifuseLigh0Default();
            setColorSpecularLigh0Default();
        }


        // Incarca coordonatele punctelor din fisierul text
        private void loadVertex()
        {
            try
            {
                StreamReader fileReader = new StreamReader((fileVertex));
                // Citeste cate puncte sunt
                nVertex = Convert.ToInt32(fileReader.ReadLine().Trim());
                Console.WriteLine("Vertexuri citite: " + nVertex.ToString());

                string tmpStr = "";
                string[] str = new string[3];
                // Citeste coordonatele X Y Z pentru fiecare punct
                for (int i = 0; i < nVertex; i++)
                {
                    tmpStr = fileReader.ReadLine();
                    str = tmpStr.Trim().Split(' ');
                    arrVertex[i, 0] = Convert.ToInt32(str[0].Trim());
                    arrVertex[i, 1] = Convert.ToInt32(str[1].Trim());
                    arrVertex[i, 2] = Convert.ToInt32(str[2].Trim());
                }
                fileReader.Close();

            }
            catch (Exception e)
            {
                statusFiles = false;
                MessageBox.Show("Fisierul cu informatii vertex <" + fileVertex + "> nu exista!");
            }
        }

        // Incarca lista de indici pentru patrate 
        private void loadQList()
        {
            try
            {
                StreamReader fileReader = new StreamReader(fileQList);
                int tmp;
                string line;
                nQuadsList = 0;

                // Citeste indicii pana la finalul fisierului
                while ((line = fileReader.ReadLine()) != null)
                {
                    tmp = Convert.ToInt32(line.Trim());
                    arrQuadsList[nQuadsList] = tmp;
                    nQuadsList++;
                }
                fileReader.Close();
            }
            catch (Exception e)
            {
                statusFiles = false;
                MessageBox.Show("Fisierul cu informatii vertex <" + fileQList + "> nu exista!");
            }
        }

        // Incarca lista de indici pentru triunghiuri
        private void loadTList()
        {
            try
            {
                StreamReader fileReader = new StreamReader(fileTList);
                int tmp;
                string line;
                nTrianglesList = 0;

                while ((line = fileReader.ReadLine()) != null)
                {
                    tmp = Convert.ToInt32(line.Trim());
                    arrTrianglesList[nTrianglesList] = tmp;
                    nTrianglesList++;
                }
                fileReader.Close();
            }
            catch (Exception e)
            {
                statusFiles = false;
                MessageBox.Show("Fisierul cu informatii vertex <" + fileTList + "> nu exista!");
            }
        }

        // Functii pentru controlul pozitiei camerei (X, Y, Z) din interfata
        private void numericXeye_ValueChanged(object sender, EventArgs e)
        {
            eyePosX = (int)numericXeye.Value;
            GlControl1.Invalidate(); // Redeseneaza scena
        }
        private void numericYeye_ValueChanged(object sender, EventArgs e)
        {
            eyePosY = (int)numericYeye.Value;
            GlControl1.Invalidate();
        }
        private void numericZeye_ValueChanged(object sender, EventArgs e)
        {
            eyePosZ = (int)numericZeye.Value;
            GlControl1.Invalidate();
        }
        // Controlul adancimii campului vizual
        private void numericCameraDepth_ValueChanged(object sender, EventArgs e)
        {
            camDepth = 1 + ((float)numericCameraDepth.Value) * 0.1f;
            GlControl1.Invalidate();
        }


        // Functii pentru activarea/dezactivarea controlului cu mouse-ul
        private void setControlMouse2D(bool status)
        {
            if (status == false)
            {
                statusControlMouse2D = false;
                btnMouseControl2D.Text = "2D mouse control OFF";
            }
            else
            {
                statusControlMouse2D = true;
                btnMouseControl2D.Text = "2D mouse control ON";
            }
        }
        private void setControlMouse3D(bool status)
        {
            if (status == false)
            {
                statusControlMouse3D = false;
                btnMouseControl3D.Text = "3D mouse control OFF";
            }
            else
            {
                statusControlMouse3D = true;
                btnMouseControl3D.Text = "3D mouse control ON";
            }
        }

        // Butoanele pentru activarea mouse-ului
        private void btnMouseControl2D_Click(object sender, EventArgs e)
        {
            if (statusControlMouse2D == true)
            {
                setControlMouse2D(false);
            }
            else
            {
                setControlMouse3D(false);
                setControlMouse2D(true);
            }
        }
        private void btnMouseControl3D_Click(object sender, EventArgs e)
        {
            if (statusControlMouse3D == true)
            {
                setControlMouse3D(false);
            }
            else
            {
                setControlMouse2D(false);
                setControlMouse3D(true);
            }
        }

        // Evenimente mouse pe ecranul OpenGL
        private void GlControl1_MouseMove(object sender, MouseEventArgs e)
        {
            if (statusMouseDown == true)
            {
                mousePos = new Point(e.X, e.Y);
                GlControl1.Invalidate(); 
            }
        }
        private void GlControl1_MouseDown(object sender, MouseEventArgs e)
        {
            statusMouseDown = true;
        }
        private void GlControl1_MouseUp(object sender, MouseEventArgs e)
        {
            statusMouseDown = false;
        }


        // Functie pentru activarea/dezactivarea iluminarii globale
        private void setIlluminationStatus(bool status)
        {
            if (status == false)
            {
                lightON = false;
                btnLights.Text = "Iluminare OFF";
            }
            else
            {
                lightON = true;
                btnLights.Text = "Iluminare ON";
            }
        }

        // Butonul pentru lumina
        private void btnLights_Click(object sender, EventArgs e)
        {
            if (lightON == false)
            {
                setIlluminationStatus(true);
            }
            else
            {
                setIlluminationStatus(false);
            }
            GlControl1.Invalidate();
        }

        // Afiseaza numarul maxim de lumini suportate
        private void btnLightsNo_Click(object sender, EventArgs e)
        {
            int nr = GL.GetInteger(GetPName.MaxLights);
            MessageBox.Show("Nr. maxim de lumini pentru aceasta implementare OpenGL este <" + nr.ToString() + ">.");
        }

        // Activeaza/dezactiveaza sursa de lumina 0
        private void setSource0Status(bool status)
        {
            if (status == false)
            {
                lightON_0 = false;
                btnLight0.Text = "Sursa 0 OFF";
            }
            else
            {
                lightON_0 = true;
                btnLight0.Text = "Sursa 0 ON";
            }
        }

        private void btnLight0_Click(object sender, EventArgs e)
        {
            if (lightON == true)
            {
                if (lightON_0 == false)
                {
                    setSource0Status(true);
                }
                else
                {
                    setSource0Status(false);
                }
                GlControl1.Invalidate();
            }
        }

        // Seteaza pozitia luminii 0 pe baza sliderelor
        private void setTrackLigh0Default()
        {
            trackLight0PositionX.Value = (int)valuesPosition0[0];
            trackLight0PositionY.Value = (int)valuesPosition0[1];
            trackLight0PositionZ.Value = (int)valuesPosition0[2];
        }
        private void trackLight0PositionX_Scroll(object sender, EventArgs e)
        {
            valuesPosition0[0] = trackLight0PositionX.Value;
            GlControl1.Invalidate();
        }
        private void trackLight0PositionY_Scroll(object sender, EventArgs e)
        {
            valuesPosition0[1] = trackLight0PositionY.Value;
            GlControl1.Invalidate();
        }
        private void trackLight0PositionZ_Scroll(object sender, EventArgs e)
        {
            valuesPosition0[2] = trackLight0PositionZ.Value;
            GlControl1.Invalidate();
        }

        // Seteaza culorile luminii (Ambiental, Difuz, Specular) din controale
        private void setColorAmbientLigh0Default()
        {
            numericLight0Ambient_Red.Value = (decimal)valuesAmbient0[0];
            numericLight0Ambient_Green.Value = (decimal)valuesAmbient0[1];
            numericLight0Ambient_Blue.Value = (decimal)valuesAmbient0[2];
        }
        private void numericLight0Ambient_Red_ValueChanged(object sender, EventArgs e)
        {
            valuesAmbient0[0] = (float)numericLight0Ambient_Red.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Ambient_Green_ValueChanged(object sender, EventArgs e)
        {
            valuesAmbient0[1] = (float)numericLight0Ambient_Green.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Ambient_Blue_ValueChanged(object sender, EventArgs e)
        {
            valuesAmbient0[2] = (float)numericLight0Ambient_Blue.Value / 100;
            GlControl1.Invalidate();
        }

        private void setColorDifuseLigh0Default()
        {
            numericLight0Difuse_Red.Value = (decimal)valuesDiffuse0[0];
            numericLight0Difuse_Green.Value = (decimal)valuesDiffuse0[1];
            numericLight0Difuse_Blue.Value = (decimal)valuesDiffuse0[2];
        }
        private void numericLight0Difuse_Red_ValueChanged(object sender, EventArgs e)
        {
            valuesDiffuse0[0] = (float)numericLight0Difuse_Red.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Difuse_Green_ValueChanged(object sender, EventArgs e)
        {
            valuesDiffuse0[1] = (float)numericLight0Difuse_Green.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Difuse_Blue_ValueChanged(object sender, EventArgs e)
        {
            valuesDiffuse0[2] = (float)numericLight0Difuse_Blue.Value / 100;
            GlControl1.Invalidate();
        }

        private void setColorSpecularLigh0Default()
        {
            numericLight0Specular_Red.Value = (decimal)valuesSpecular0[0];
            numericLight0Specular_Green.Value = (decimal)valuesSpecular0[1];
            numericLight0Specular_Blue.Value = (decimal)valuesSpecular0[2];
        }
        private void numericLight0Specular_Red_ValueChanged(object sender, EventArgs e)
        {
            valuesSpecular0[0] = (float)numericLight0Specular_Red.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Specular_Green_ValueChanged(object sender, EventArgs e)
        {
            valuesSpecular0[1] = (float)numericLight0Specular_Green.Value / 100;
            GlControl1.Invalidate();
        }
        private void numericLight0Specular_Blue_ValueChanged(object sender, EventArgs e)
        {
            valuesSpecular0[2] = (float)numericLight0Specular_Blue.Value / 100;
            GlControl1.Invalidate();
        }

        // Reseteaza lumina la valorile implicite
        private void setLight0Values()
        {
            for (int i = 0; i < valuesAmbientTemplate0.Length; i++)
            {
                valuesAmbient0[i] = valuesAmbientTemplate0[i];
            }
            for (int i = 0; i < valuesDiffuseTemplate0.Length; i++)
            {
                valuesDiffuse0[i] = valuesDiffuseTemplate0[i];
            }
            for (int i = 0; i < valuesPositionTemplate0.Length; i++)
            {
                valuesPosition0[i] = valuesPositionTemplate0[i];
            }
        }
        private void btnLight0Reset_Click(object sender, EventArgs e)
        {
            setLight0Values();
            setTrackLigh0Default();
            setColorAmbientLigh0Default();
            setColorDifuseLigh0Default();
            setColorSpecularLigh0Default();
            GlControl1.Invalidate();
        }

        // Controleaza afisarea axelor
        private void setControlAxe(bool status)
        {
            if (status == false)
            {
                statusControlAxe = false;
                btnShowAxes.Text = "Axe Oxyz OFF";
            }
            else
            {
                statusControlAxe = true;
                btnShowAxes.Text = "Axe Oxyz ON";
            }
        }

        private void btnShowAxes_Click(object sender, EventArgs e)
        {
            if (statusControlAxe == true)
            {
                setControlAxe(false);
            }
            else
            {
                setControlAxe(true);
            }
            GlControl1.Invalidate();
        }

        // Seteaza modul de desenare al cubului simplu
        private void setCubeStatus(string status)
        {
            if (status.Trim().ToUpper().Equals("TRIANGLES"))
            {
                statusCube = "TRIANGLES";
            }
            else if (status.Trim().ToUpper().Equals("QUADS"))
            {
                statusCube = "QUADS";
            }
            else
            {
                statusCube = "OFF";
            }
        }
        private void btnCubeQ_Click(object sender, EventArgs e)
        {
            statusFiles = true;
            loadVertex();
            loadQList();
            setCubeStatus("QUADS");
            GlControl1.Invalidate();
        }
        private void btnCubeT_Click(object sender, EventArgs e)
        {
            statusFiles = true;
            loadVertex();
            loadTList();
            setCubeStatus("TRIANGLES");
            GlControl1.Invalidate();
        }
        private void btnResetObjects_Click(object sender, EventArgs e)
        {
            setCubeStatus("OFF");
            GlControl1.Invalidate();
        }


        // Functia principala care deseneaza totul pe ecran (PAINT)
        private void GlControl1_Paint(object sender, PaintEventArgs e)
        {
            // Sterge ecranul si bufferul de adancime
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);

            // Seteaza culoarea de fundal
            GL.ClearColor(Color.Black);

            // Configureaza perspectiva si camera 3D
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView((float)camDepth, 4 / 3, 1, 10000);
            Matrix4 lookat = Matrix4.LookAt(eyePosX, eyePosY, eyePosZ, 0, 0, 0, 0, 1, 0);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            GL.LoadMatrix(ref perspective);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadIdentity();
            GL.LoadMatrix(ref lookat);
            GL.Viewport(0, 0, GlControl1.Width, GlControl1.Height);
            GL.Enable(EnableCap.DepthTest); 
            GL.DepthFunc(DepthFunction.Less);

            // Activeaza iluminarea daca e pornita
            if (lightON == true)
            {
                GL.Enable(EnableCap.Lighting);
            }
            else
            {
                GL.Disable(EnableCap.Lighting);
            }

            // Configureaza sursa de lumina 0
            GL.Light(LightName.Light0, LightParameter.Ambient, valuesAmbient0);
            GL.Light(LightName.Light0, LightParameter.Diffuse, valuesDiffuse0);
            GL.Light(LightName.Light0, LightParameter.Specular, valuesSpecular0);
            GL.Light(LightName.Light0, LightParameter.Position, valuesPosition0);

            if ((lightON == true) && (lightON_0 == true))
            {
                GL.Enable(EnableCap.Light0);
            }
            else
            {
                GL.Disable(EnableCap.Light0);
            }

            // Aplica rotatia camerei din mouse
            if (statusControlMouse2D == true)
            {
                GL.Rotate(mousePos.X, 0, 1, 0);
            }
            if (statusControlMouse3D == true)
            {
                GL.Rotate(mousePos.X, 0, 1, 1);
            }

            // Activeaza texturarea
            GL.Enable(EnableCap.Texture2D);
            GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest);
            LoadTextures();

            // Deseneaza axele daca sunt activate
            if (statusControlAxe == true)
            {
                DeseneazaAxe();
            }

            // Deseneaza cuburile simple 
            if (statusCube.ToUpper().Equals("QUADS"))
            {
                DeseneazaCubQ();
            }
            else if (statusCube.ToUpper().Equals("TRIANGLES"))
            {
                DeseneazaCubT();
            }

            // Deseneaza cuburile texturate 
            if (statusCubeTex1 == true)
            {
                DeseneazaCubQ_Tex1();
            }
            if (statusCubeTex2 == true)
            {
                DeseneazaCubQ_Tex2();
            }
            if (statusCubeTex3 == true)
            {
                DeseneazaCubT_Tex3();
            }
            if (statusCubeTex4 == true)
            {
                DeseneazaCubT_Tex4();
            }

            // Deseneaza piramida daca e activata
            if (statusPiramida == true)
            {
                DeseneazaPiramida();
            }

            // Deseneaza cuburile transparente daca sunt activate
            if (statusBlend == true)
            {
                DeseneazaCuburiCuBlending();
            }

            // Afiseaza imaginea finala (schimba bufferul)
            GlControl1.SwapBuffers();
        }


        // Deseneaza axele X Y Z cu linii colorate
        private void DeseneazaAxe()
        {
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.Red); // X - Rosu
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(75, 0, 0);
            GL.End();
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.Yellow); // Y - Galben
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, 75, 0);
            GL.End();
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.Green); // Z - Verde
            GL.Vertex3(0, 0, 0);
            GL.Vertex3(0, 0, 75);
            GL.End();
        }

        // Deseneaza cubul folosind patrate 
        private void DeseneazaCubQ()
        {
            GL.Begin(PrimitiveType.Quads);
            for (int i = 0; i < nQuadsList; i++)
            {
                // Schimba culoarea la fiecare fata
                switch (i % 4)
                {
                    case 0: GL.Color3(Color.Blue); break;
                    case 1: GL.Color3(Color.Red); break;
                    case 2: GL.Color3(Color.Green); break;
                    case 3: GL.Color3(Color.Yellow); break;
                }
                int x = arrQuadsList[i];
                GL.Vertex3(arrVertex[x, 0], arrVertex[x, 1], arrVertex[x, 2]);
            }
            GL.End();
        }

        // Deseneaza cubul folosind triunghiuri
        private void DeseneazaCubT()
        {
            GL.Begin(PrimitiveType.Triangles);
            for (int i = 0; i < nTrianglesList; i++)
            {
                switch (i % 3)
                {
                    case 0: GL.Color3(Color.Blue); break;
                    case 1: GL.Color3(Color.Red); break;
                    case 2: GL.Color3(Color.Green); break;
                }
                int x = arrTrianglesList[i];
                GL.Vertex3(arrVertex[x, 0], arrVertex[x, 1], arrVertex[x, 2]);
            }
            GL.End();
        }


        // Genereaza si incarca texturile din imagini
        private void LoadTextures()
        {
            GL.GenTextures(textures.Length, textures);
            LoadTexture(textures[0], "brickTexture.jpg");
            LoadTexture(textures[1], "OpenGLTexture.png");
        }

        private void LoadTexture(int textureId, string filename)
        {
            Bitmap bmp = new Bitmap(filename);

            // Blocheaza imaginea in memorie pentru a citi pixelii
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height),
                                                    System.Drawing.Imaging.ImageLockMode.ReadOnly,
                                                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            GL.BindTexture(TextureTarget.Texture2D, textureId);
            // Trimite pixelii catre placa video
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
                          bmp.Width, bmp.Height, 0, OpenTK.Graphics.OpenGL.PixelFormat.Bgra,
                          PixelType.UnsignedByte, data.Scan0);

            bmp.UnlockBits(data);

            // Seteaza filtre pentru calitatea texturii
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (float)TextureMinFilter.Linear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (float)TextureMagFilter.Linear);
        }

        // Selectarea texturii din interfata (caramida sau logo)
        private void rbTexture0_CheckedChanged(object sender, EventArgs e)
        {
            brick = true;
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            brick = false;
        }
        // Selectarea culorii de mixare
        private void rbColorWhite_CheckedChanged(object sender, EventArgs e)
        {
            colorTex = 0;
        }
        private void rbColorRed_CheckedChanged(object sender, EventArgs e)
        {
            colorTex = 1;
        }
        private void rbColorBlue_CheckedChanged(object sender, EventArgs e)
        {
            colorTex = 2;
        }

        // Butoane pentru activarea diferitelor moduri de texturare
        private void btnTexT_1_Click(object sender, EventArgs e)
        {
            resetTexCubes();
            loadVertex();
            loadTList();
            statusCubeTex3 = true;
            GlControl1.Invalidate();
        }

        private void btnTexT_2_Click(object sender, EventArgs e)
        {
            resetTexCubes();
            loadVertex();
            loadTList();
            statusCubeTex4 = true;
            GlControl1.Invalidate();
        }

        private void btnReset_Tex2_Click(object sender, EventArgs e)
        {
            resetTexCubes();
        }

        private void btnTexQ_1_Click(object sender, EventArgs e)
        {
            resetTexCubes();
            loadVertex();
            loadQList();
            statusCubeTex1 = true;
            GlControl1.Invalidate();
        }

        private void btnTexQ_2_Click(object sender, EventArgs e)
        {
            resetTexCubes();
            loadVertex();
            loadQList();
            statusCubeTex2 = true;
            GlControl1.Invalidate();
        }

        private void btnReset_Tex1_Click(object sender, EventArgs e)
        {
            resetTexCubes();
        }

        // Opreste toate cuburile texturate
        private void resetTexCubes()
        {
            setCubeStatus("OFF");
            statusCubeTex1 = false;
            statusCubeTex2 = false;
            statusCubeTex3 = false;
            statusCubeTex4 = false;
            GlControl1.Invalidate();
        }

        // Deseneaza cub texturat complet (100% din textura pe fiecare fata)
        private void DeseneazaCubQ_Tex1()
        {
            if (brick == true)
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[0]);
            }
            else
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[1]);
            }

            // Alege culoarea filtrului
            switch (colorTex)
            {
                case 0: GL.Color3(Color.White); break; // Alb = textura normala
                case 1: GL.Color3(Color.FromArgb(0, 255, 0, 0)); break; // Rosu
                case 2: GL.Color3(Color.FromArgb(0, 0, 0, 255)); break; // Albastru
            }

            GL.Begin(PrimitiveType.Quads);
            for (int i = 0; i < nQuadsList; i = i + 4)
            {
                GL.TexCoord2(0.0, 1.0);
                GL.Vertex3(arrVertex[arrQuadsList[i], 0], arrVertex[arrQuadsList[i], 1], arrVertex[arrQuadsList[i], 2]);
                GL.TexCoord2(1.0, 1.0);
                GL.Vertex3(arrVertex[arrQuadsList[i + 1], 0], arrVertex[arrQuadsList[i + 1], 1], arrVertex[arrQuadsList[i + 1], 2]);
                GL.TexCoord2(1.0, 0.0);
                GL.Vertex3(arrVertex[arrQuadsList[i + 2], 0], arrVertex[arrQuadsList[i + 2], 1], arrVertex[arrQuadsList[i + 2], 2]);
                GL.TexCoord2(0.0, 0.0);
                GL.Vertex3(arrVertex[arrQuadsList[i + 3], 0], arrVertex[arrQuadsList[i + 3], 1], arrVertex[arrQuadsList[i + 3], 2]);
            }
            GL.End();
        }

        // Butonul pentru activarea piramidei
        private void button1_Click(object sender, EventArgs e)
        {
            // Daca piramida e deja pornita, o oprim
            if (statusPiramida == true)
            {
                statusPiramida = false;
            }
            else
            {
                // Oprim celelalte cuburi ca sa nu se suprapuna
                statusCube = "OFF";
                statusCubeTex1 = false;
                statusCubeTex2 = false;
                statusCubeTex3 = false;
                statusCubeTex4 = false;

                // Pornim piramida
                statusPiramida = true;
            }
            GlControl1.Invalidate();
        }

        // Deseneaza cuburile transparente 
        private void DeseneazaCuburiCuBlending()
        {
            // Opresc texturarea ca sa vad culorile simple
            GL.Disable(EnableCap.Texture2D);

            // Activez amestecarea culorilor
            GL.Enable(EnableCap.Blend);
            // Setez formula standard pentru transparenta
            GL.BlendFunc(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.OneMinusSrcAlpha);

       
            GL.PushMatrix();
            GL.Translate(-5.0f, 0.0f, -10.0f);
            GL.Color3(Color.Red);
            DrawCubeGeometry();
            GL.PopMatrix();

         
            GL.PushMatrix();
            GL.Translate(5.0f, 0.0f, 10.0f);
            // Alpha = 0.6  60% vizibil, 40% transparent
            GL.Color4(0.0f, 0.0f, 1.0f, 0.6f);
            DrawCubeGeometry();
            GL.PopMatrix();

            GL.Disable(EnableCap.Blend);
            GL.Enable(EnableCap.Texture2D); // Repornesc texturarea pentru restul programului
        }

 
        private void DrawCubeGeometry()
        {
            GL.Begin(PrimitiveType.Quads);

            // Fata din fata
            GL.Normal3(0.0, 0.0, 1.0);
            GL.Vertex3(-15.0f, -15.0f, 15.0f);
            GL.Vertex3(15.0f, -15.0f, 15.0f);
            GL.Vertex3(15.0f, 15.0f, 15.0f);
            GL.Vertex3(-15.0f, 15.0f, 15.0f);

            // Fata din spate
            GL.Normal3(0.0, 0.0, -1.0);
            GL.Vertex3(-15.0f, -15.0f, -15.0f);
            GL.Vertex3(-15.0f, 15.0f, -15.0f);
            GL.Vertex3(15.0f, 15.0f, -15.0f);
            GL.Vertex3(15.0f, -15.0f, -15.0f);

            // Fata de sus
            GL.Normal3(0.0, 1.0, 0.0);
            GL.Vertex3(-15.0f, 15.0f, -15.0f);
            GL.Vertex3(-15.0f, 15.0f, 15.0f);
            GL.Vertex3(15.0f, 15.0f, 15.0f);
            GL.Vertex3(15.0f, 15.0f, -15.0f);

            // Fata de jos
            GL.Normal3(0.0, -1.0, 0.0);
            GL.Vertex3(-15.0f, -15.0f, -15.0f);
            GL.Vertex3(15.0f, -15.0f, -15.0f);
            GL.Vertex3(15.0f, -15.0f, 15.0f);
            GL.Vertex3(-15.0f, -15.0f, 15.0f);

            // Fata dreapta
            GL.Normal3(1.0, 0.0, 0.0);
            GL.Vertex3(15.0f, -15.0f, -15.0f);
            GL.Vertex3(15.0f, 15.0f, -15.0f);
            GL.Vertex3(15.0f, 15.0f, 15.0f);
            GL.Vertex3(15.0f, -15.0f, 15.0f);

            // Fata stanga
            GL.Normal3(-1.0, 0.0, 0.0);
            GL.Vertex3(-15.0f, -15.0f, -15.0f);
            GL.Vertex3(-15.0f, -15.0f, 15.0f);
            GL.Vertex3(-15.0f, 15.0f, 15.0f);
            GL.Vertex3(-15.0f, 15.0f, -15.0f);

            GL.End();
        }

        // Butonul pentru activarea blending-ului 
        private void button2_Click(object sender, EventArgs e)
        {
            if (statusBlend == true)
            {
                statusBlend = false;
            }
            else
            {
                // Opresc celelalte obiecte
                statusCube = "OFF";
                statusCubeTex1 = false;
                statusCubeTex2 = false;
                statusCubeTex3 = false;
                statusCubeTex4 = false;
                statusPiramida = false;

                statusBlend = true;
            }
            GlControl1.Invalidate();
        }

        // Deseneaza cub texturat partial (50% din textura)
        private void DeseneazaCubQ_Tex2()
        {
            if (brick == true)
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[0]);
            }
            else
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[1]);
            }

            switch (colorTex)
            {
                case 0: GL.Color3(Color.White); break;
                case 1: GL.Color3(Color.FromArgb(0, 255, 0, 0)); break;
                case 2: GL.Color3(Color.FromArgb(0, 0, 0, 255)); break;
            }

            GL.Begin(PrimitiveType.Quads);
            for (int i = 0; i < nQuadsList; i = i + 4)
            {
                // Folosesc doar jumatate din textura (0.5)
                GL.TexCoord2(0.0, 0.5);
                GL.Vertex3(arrVertex[arrQuadsList[i], 0], arrVertex[arrQuadsList[i], 1], arrVertex[arrQuadsList[i], 2]);
                GL.TexCoord2(0.5, 0.5);
                GL.Vertex3(arrVertex[arrQuadsList[i + 1], 0], arrVertex[arrQuadsList[i + 1], 1], arrVertex[arrQuadsList[i + 1], 2]);
                GL.TexCoord2(0.5, 0.0);
                GL.Vertex3(arrVertex[arrQuadsList[i + 2], 0], arrVertex[arrQuadsList[i + 2], 1], arrVertex[arrQuadsList[i + 2], 2]);
                GL.TexCoord2(0.0, 0.0);
                GL.Vertex3(arrVertex[arrQuadsList[i + 3], 0], arrVertex[arrQuadsList[i + 3], 1], arrVertex[arrQuadsList[i + 3], 2]);
            }
            GL.End();
        }

        // Deseneaza cub din triunghiuri texturat
        private void DeseneazaCubT_Tex3()
        {
            if (brick == true)
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[0]);
            }
            else
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[1]);
            }

            switch (colorTex)
            {
                case 0: GL.Color3(Color.White); break;
                case 1: GL.Color3(Color.FromArgb(0, 255, 0, 0)); break;
                case 2: GL.Color3(Color.FromArgb(0, 0, 0, 255)); break;
            }

            GL.Begin(PrimitiveType.Triangles);
            for (int i = 0; i < nTrianglesList; i = i + 6)
            {
                // Maparea texturii pe triunghiuri
                GL.TexCoord2(0.0, 0.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i], 0], arrVertex[arrTrianglesList[i], 1], arrVertex[arrTrianglesList[i], 2]);
                GL.TexCoord2(1.0, 0.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 1], 0], arrVertex[arrTrianglesList[i + 1], 1], arrVertex[arrTrianglesList[i + 1], 2]);
                GL.TexCoord2(0.0, 1.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 2], 0], arrVertex[arrTrianglesList[i + 2], 1], arrVertex[arrTrianglesList[i + 2], 2]);
                GL.TexCoord2(1.0, 0.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 3], 0], arrVertex[arrTrianglesList[i + 3], 1], arrVertex[arrTrianglesList[i + 3], 2]);
                GL.TexCoord2(0.0, 1.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 4], 0], arrVertex[arrTrianglesList[i + 4], 1], arrVertex[arrTrianglesList[i + 4], 2]);
                GL.TexCoord2(1.0, 1.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 5], 0], arrVertex[arrTrianglesList[i + 5], 1], arrVertex[arrTrianglesList[i + 5], 2]);
            }
            GL.End();
        }

        private void DeseneazaCubT_Tex4()
        {
            if (brick == true)
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[0]);
            }
            else
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[1]);
            }

            switch (colorTex)
            {
                case 0: GL.Color3(Color.White); break;
                case 1: GL.Color3(Color.FromArgb(0, 255, 0, 0)); break;
                case 2: GL.Color3(Color.FromArgb(0, 0, 0, 255)); break;
            }

            GL.Begin(PrimitiveType.Triangles);
            for (int i = 0; i < nTrianglesList; i = i + 6)
            {
                GL.TexCoord2(0.0, 0.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i], 0], arrVertex[arrTrianglesList[i], 1], arrVertex[arrTrianglesList[i], 2]);
                GL.TexCoord2(0.5, 0.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 1], 0], arrVertex[arrTrianglesList[i + 1], 1], arrVertex[arrTrianglesList[i + 1], 2]);
                GL.TexCoord2(0.0, 0.5);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 2], 0], arrVertex[arrTrianglesList[i + 2], 1], arrVertex[arrTrianglesList[i + 2], 2]);
                GL.TexCoord2(0.5, 0.0);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 3], 0], arrVertex[arrTrianglesList[i + 3], 1], arrVertex[arrTrianglesList[i + 3], 2]);
                GL.TexCoord2(0.0, 0.5);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 4], 0], arrVertex[arrTrianglesList[i + 4], 1], arrVertex[arrTrianglesList[i + 4], 2]);
                GL.TexCoord2(0.5, 0.5);
                GL.Vertex3(arrVertex[arrTrianglesList[i + 5], 0], arrVertex[arrTrianglesList[i + 5], 1], arrVertex[arrTrianglesList[i + 5], 2]);
            }
            GL.End();
        }


        // Deseneaza o piramida texturata
        private void DeseneazaPiramida()
        {
            if (brick == true)
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[0]);
            }
            else
            {
                GL.BindTexture(TextureTarget.Texture2D, textures[1]);
            }

            GL.Color3(Color.White);

            GL.Begin(PrimitiveType.Triangles);

            // Fata 1 (Fata)
            GL.Normal3(0.0, 0.5, 1.0);
            GL.TexCoord2(0.5, 1.0); GL.Vertex3(0, 50, 0);       // Varf
            GL.TexCoord2(0.0, 0.0); GL.Vertex3(-25, 0, 25);     // Stanga jos
            GL.TexCoord2(1.0, 0.0); GL.Vertex3(25, 0, 25);      // Dreapta jos

            // Fata 2 (Dreapta)
            GL.Normal3(1.0, 0.5, 0.0);
            GL.TexCoord2(0.5, 1.0); GL.Vertex3(0, 50, 0);
            GL.TexCoord2(0.0, 0.0); GL.Vertex3(25, 0, 25);
            GL.TexCoord2(1.0, 0.0); GL.Vertex3(25, 0, -25);

            // Fata 3 (Spate)
            GL.Normal3(0.0, 0.5, -1.0);
            GL.TexCoord2(0.5, 1.0); GL.Vertex3(0, 50, 0);
            GL.TexCoord2(0.0, 0.0); GL.Vertex3(25, 0, -25);
            GL.TexCoord2(1.0, 0.0); GL.Vertex3(-25, 0, -25);

            // Fata 4 (Stanga)
            GL.Normal3(-1.0, 0.5, 0.0);
            GL.TexCoord2(0.5, 1.0); GL.Vertex3(0, 50, 0);
            GL.TexCoord2(0.0, 0.0); GL.Vertex3(-25, 0, -25);
            GL.TexCoord2(1.0, 0.0); GL.Vertex3(-25, 0, 25);

            GL.End();

            // Baza piramidei
            GL.Begin(PrimitiveType.Quads);
            GL.Normal3(0.0, -1.0, 0.0);
            GL.TexCoord2(0.0, 0.0); GL.Vertex3(-25, 0, 25);
            GL.TexCoord2(1.0, 0.0); GL.Vertex3(25, 0, 25);
            GL.TexCoord2(1.0, 1.0); GL.Vertex3(25, 0, -25);
            GL.TexCoord2(0.0, 1.0); GL.Vertex3(-25, 0, -25);
            GL.End();
        }

    }
}