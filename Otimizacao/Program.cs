using RaciocinioAutomatico;
using RaciocinioAutomatico.Ambientes;
using RaciocinioAutomatico.Ambientes.Obj;
using RaciocinioAutomatico.Ambients;
using RaciocinioAutomatico.Extras;
using RaciocinioAutomatico.Interfaces;
using Raylib_cs;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
class Program
{
    static float[] timer = { 0.001f, 0.05f, 0.1f, 0.5f }; //timer da velociade de atualização do player
    static int timerIndex = 1; //default speed "0.05f"
    static float acumulador = 0; //acumulador para contar o tempo passado
    static int frameSkiper = 1;

    //window stuff
    static int blockSize = 16;
    static int zoom = 1;
    //texturas
    static Texture2D tileset;// = Raylib.LoadTexture("Assets/Floor_TileSet.png");
    static Texture2D npcs;// = Raylib.LoadTexture("Assets/NPC.png");
    static Texture2D numbers;// = Raylib.LoadTexture("Assets/Numbers.png");
    static Texture2D abc;// = Raylib.LoadTexture("Assets/abc.png");
    static Texture2D busTileset;// = Raylib.LoadTexture("Assets/tileset bus.png");

    static void Main(string[] args)
    {
        int test = 0;
        while (test != 99)
        {
            test = 0;

            Console.WriteLine(
                "\nTextes Parte 3.1\n" +
                "(1) - Big hill  ( 25x25 ) hillClimblers + Simulated Annealing\n" +
                "(2) - Maximos Locais ( 50x50 ) hillClimblers + Simulated Annealing\n" +
                "(3) - Damas ( 8x8 )  hillClimbler com reinício aleatório\n" +

                "\nTextes Parte 3.2\n" +
                "(4) - zonas Planas ( 150x50 ) hillClimblers + Simulated Annealing\n" +
                "(5) - Rota cidades ( 40x20 ) (15 cidades) hillClimbler com reinício aleatório (green) vs Simulated Annealing (orage)\n" +
                "(6) - Tabelas comparar resultados (100x100) (35 cidades) hillClimbler com reinício aleatório vs Simulated Annealing\n" +

                "\nTextes Parte 3.3 (pograma)\n" +
                "(7) - felicidade no Bus (4 filas, 3 cadeiras por lateral) hillClimbler com reinício aleatório\n" +
                "(8) - felicidade no bus Tabelas (5 filas, 4 cadeiras por lateral) hillClimbler com reinício aleatório vs Simulated Annealing\n" +

                "\nBotões:\n" +
                " N - recomeçar os algoritmos\n" +
                " UP - speed up\n" +
                " DOWN - speed down\n" +

                "\nPara os montes:\n" +
                " Vermelho = hillClimbler normal\n" +
                " Azul = hillClimbler estocastico\n" +
                " Roxo = hillClimbler estocastico com um unico sucessor\n" +
                " Verde = hillClimbler com reinício aleatório\n" +
                " Star = Simulated Annealing\n"
                );
            Console.Write("Choice: ");
            test = Convert.ToInt32(Console.ReadLine());
            switch (test)
            {
                case 1:
                    SetupWindow();
                    smallHill((25, 25));
                    break;
                case 2:
                    SetupWindow();
                    maximosLocais((50, 50));
                    break;
                case 3:
                    SetupWindow();
                    DamasConflitos((8,8));
                    break;
                case 4:
                    SetupWindow();
                    zonasPlanas((100, 50));
                    break;
                case 5:
                    SetupWindow();
                    Cidades((40, 20), 15);
                    break;
                case 6:
                    TesteTabelasCidades((100, 100), 35, 20);
                    break;
                case 7:
                    SetupWindow();
                    Bus(5, 2);
                    break;
                case 8:
                    TesteTabelasBus(5, 4, 20);
                    break;
            }
        }
    }

    static void SetupWindow()
    {
        Raylib.SetConfigFlags(ConfigFlags.HiddenWindow); //inddenWindow, enquanto faz setup do zoom
        Raylib.InitWindow(800, 600, "App"); // tamanho temporario
        Raylib.SetTargetFPS(60);

        //init tileset
        tileset = Raylib.LoadTexture(AppContext.BaseDirectory + "Assets/Floor_TileSet.png");
        npcs = Raylib.LoadTexture(AppContext.BaseDirectory + "Assets/NPC.png");
        numbers = Raylib.LoadTexture(AppContext.BaseDirectory + "Assets/Numbers.png");
        abc = Raylib.LoadTexture(AppContext.BaseDirectory + "Assets/abc.png");
        busTileset = Raylib.LoadTexture(AppContext.BaseDirectory + "Assets/Bus_Tileset.png");

        Raylib.SetTextureFilter(tileset, TextureFilter.Point); // para a pixel art nao ficar borrada
    }
    static void ResizeWindow((int x, int y) size)
    {
        //set Max Zoom
        int monitor = Raylib.GetCurrentMonitor();
        int maxW = (int)(Raylib.GetMonitorWidth(monitor) * 0.9); //margem para as bordas laterais
        int maxH = (int)(Raylib.GetMonitorHeight(monitor) * 0.85); //margem para o titulo e borda 

        zoom = Math.Max(1, Math.Min( //captura o zoom maximo
            maxW / (size.x * blockSize), //max zoom vertical
            maxH / (size.y * blockSize))); //max zoom horizontal

        //resize para o maior zoom
        int monitorW = size.x * blockSize * zoom;
        int monitorH = size.y * blockSize * zoom;
        Raylib.SetWindowSize(monitorW, monitorH);

        //centrar a janela do labirinto
        Raylib.SetWindowPosition(
            (Raylib.GetMonitorWidth(monitor) - monitorW) / 2,
            (Raylib.GetMonitorHeight(monitor) - monitorH) / 2);

        Raylib.ClearWindowState(ConfigFlags.HiddenWindow);
    }

    static void smallHill((int x , int y) size)
    {
        Montes monte = new Montes(size.x, size.y);
        
        List<double[]> objs = new List<double[]>(); 
        objs.Add(new double[] { size.x/2, size.y/2}); //midle

        //setup montes usando frente de onda
        FrenteDeOnda frenteDeOnda = new FrenteDeOnda(255, 0.9);
        monte.FrenteOndaSetup(frenteDeOnda, objs);

        /*HillClimbing hillClimmer = new HillClimbing(monte);
        var algoritmos = new HillClimbing[1] { hillClimmer };*/
        IAlgoritmoHill[] algoritmos = GetHillClibers(monte,255);

        DrawHills(size, monte, algoritmos);
    }

    static void maximosLocais((int x, int y) size)
    {
        Montes monte = new Montes(size.x, size.y);

        //Maximo global
        {
            List<double[]> objs = new List<double[]>();
            objs.Add(new double[] { size.x / 4, size.y / 4 }); //esquerda topo

            //setup montes usando frente de onda
            FrenteDeOnda frenteDeOnda = new FrenteDeOnda(255, 0.9); //Maximo global
            monte.FrenteOndaSetup(frenteDeOnda, objs);
        }
        //Maximos Locais
        {
            List<double[]> objs = new List<double[]>();
            objs.Add(new double[] { size.x * 3 / 4, size.y     / 4 }); //direita topo
            objs.Add(new double[] { size.x     / 4, size.y * 3 / 4 }); //esquerda baixo
            objs.Add(new double[] { size.x * 3 / 4, size.y * 3 / 4 }); //direita baixo

            FrenteDeOnda frenteDeOnda = new FrenteDeOnda(150, 0.9); //init maximos locais
            monte.FrenteOndaSetup(frenteDeOnda, objs);
        }

        /*HillClimbing hillClimmer = new HillClimbing(monte);
        var algoritmos = new HillClimbing[1] { hillClimmer };*/
        IAlgoritmoHill[] algoritmos = GetHillClibers(monte,255);

        DrawHills(size, monte, algoritmos); //desenhar a simulação
    }

    static void zonasPlanas((int x, int y) size)
    {
        Montes monte = new Montes(size.x, size.y);


        { //maximo global
            List<double[]> objs = new List<double[]>();
            objs.Add(new double[] { size.x * 3 / 4, size.y * 3 / 4 }); //esquerda topo

            //setup montes usando frente de onda
            FrenteDeOnda frenteDeOnda = new FrenteDeOnda(255, 0.8, 10); //Maximo global
            monte.FrenteOndaSetup(frenteDeOnda, objs);
        }

        { //maximo local 1
            List<double[]> objs = new List<double[]>();
            objs.Add(new double[] { size.x / 2, size.y / 4 });

            //setup montes usando frente de onda
            FrenteDeOnda frenteDeOnda = new FrenteDeOnda(120, 0.8, 10); //Maximo local
            monte.FrenteOndaSetup(frenteDeOnda, objs);
        }

        { //maximo local 2
            List<double[]> objs = new List<double[]>();
            objs.Add(new double[] { size.x / 4, size.y * 3 / 4 });

            //setup montes usando frente de onda
            FrenteDeOnda frenteDeOnda = new FrenteDeOnda(80, 0.8, 10); //Maximo local
            monte.FrenteOndaSetup(frenteDeOnda, objs);
        }

        timerIndex = 0;     //max speed
        frameSkiper = 5;    //skip 5 frames para acelarar o visual

        IAlgoritmoHill[] algoritmos = GetHillClibers(monte, 255);

        DrawHills(size, monte, algoritmos); //desenhar a simulação
    }

    static void DamasConflitos((int x, int y) size)
    {
        Damas damas = new Damas(size.x, size.y);
        int objetivo = 0; //numero de conflitos que queremos atingir
        int numeroReinicios = 30; //numero de reinicios aleatorios que queremos fazer
        IAlgoritmoHill hillclimbmer = new HillClimbingReinicioAleatorio(objetivo, numeroReinicios, new HillClimbing(damas), damas);

        DrawDamas(size, damas, hillclimbmer); //desenhar a simulação
    }

    static void Cidades((int x, int y) size, int numCidades)
    {
        RotaCidades cidades = new RotaCidades(size, numCidades);
        SimulatedAnnealing annealing = new SimulatedAnnealing(cidades, 0, 80, 0.1, (t) => t * 0.9999);
        HillClimbingReinicioAleatorio hillClimmer4 = new HillClimbingReinicioAleatorio(0, 20, new HillClimbing(cidades), cidades);
        IAlgoritmoHill[] algoritmos = { hillClimmer4 , annealing };
        Color[] cores = {Color.Green, Color.Orange };

        //aumentar o speed do calculo
        timerIndex = 0;     //max speed
        frameSkiper = 10;    //skip 10 frames para acelarar o visual

        DrawCidades(size, cidades, algoritmos, cores);
    }

    static void Bus(int numFilas, int numLateral)
    {
        Bus bus = new Bus(numFilas, numLateral);
        HillClimbingReinicioAleatorio hillClimmer4 = new HillClimbingReinicioAleatorio(0, 20, new HillClimbing(bus), bus);
        IAlgoritmoHill[] algoritmos = { hillClimmer4 };

        DrawBus(numFilas, numLateral, bus, algoritmos); //int numFilas, int numLateral, Bus bus, IAlgoritmoHill[] hillClimmers
    }

    static void TesteTabelasCidades((int x, int y) size, int numCidades, int numTestes)
    {
        RotaCidades cidades = new RotaCidades(size, numCidades);

        Console.WriteLine();

        TesteAlgoritmo(new HillClimbing(cidades), numTestes, "hill Climming", true);
        TesteAlgoritmo(new HillClimbingEstocastico(cidades), numTestes, "hill Climmer estocastico", true);
        TesteAlgoritmo(new HillClimbingEstocasticoUnicoSucessor(cidades), numTestes, "hill Climmer estocastico com unico Sucessor", true);
        TesteAlgoritmo(new HillClimbingReinicioAleatorio(0, 20, new HillClimbing(cidades), cidades), numTestes, "hill Climmer Reinicio Aleatorio", true);
        TesteAlgoritmo(new SimulatedAnnealing(cidades, 0, 80, 0.01, (t) => t * 0.9999), numTestes, "Simulated Annealing", true);


        /*double[] notasHC = //new double[numTestes];
        double[] notasHCE = //new double[numTestes];
        double[] notasHCEuS = //new double[numTestes];
        double[] notasHCRA = new //double[numTestes];
        double[] notasAnnealing = //new double[numTestes];

        for (int i = 0; i < numTestes; i++)
        {
            //hill Climmer
            HillClimbing hillClimmer = new HillClimbing(cidades);
            hillClimmer.FaserTudo();
            notasHC[i] = -hillClimmer.GetValorEstado();
            sw.Stop();

            //hill Climmer estocastico
            HillClimbingEstocastico hillClimmerE = new HillClimbingEstocastico(cidades);
            hillClimmerE.FaserTudo();
            notasHCE[i] = -hillClimmerE.GetValorEstado();

            //hill Climmer estocastico
            HillClimbingEstocasticoUnicoSucessor hillClimmerEuS = new HillClimbingEstocasticoUnicoSucessor(cidades);
            hillClimmerEuS.FaserTudo();
            notasHCEuS[i] = -hillClimmerEuS.GetValorEstado();

            //hill Climmer Reinicio Aleatorio
            HillClimbingReinicioAleatorio hillClimmerRA = new HillClimbingReinicioAleatorio(0, 20, new HillClimbing(cidades), cidades);
            hillClimmerRA.FaserTudo();
            notasHCRA[i] = -hillClimmerRA.GetMelhorValor();

            //Simulated Annealing
            SimulatedAnnealing annealing = new SimulatedAnnealing(cidades, 0, 80, 0.01, (t) => t * 0.9999);
            annealing.FaserTudo();
            notasAnnealing[i] = -annealing.GetMelhorValor();
        }*/


        /*Console.WriteLine(
            "hillClimming\n" +
            " distancia minima = " + notasHC.Min() + "\n" +
            " distancia media = " + (notasHC.Sum() / numTestes) + "\n"
            );

        Console.WriteLine(
            "hill Climmer Estocastico\n" +
            " distancia minima = " + notasHCE.Min() + "\n" +
            " distancia media = " + (notasHCE.Sum() / numTestes) + "\n"
            );

        Console.WriteLine(
            "hill Climmer Estocastico unico sucessor\n" +
            " distancia minima = " + notasHCEuS.Min() + "\n" +
            " distancia media = " + (notasHCEuS.Sum() / numTestes) + "\n"
            );

        Console.WriteLine(
            "HillClimbing Reinicio Aleatorio\n" +
            " distancia minima = " + notasHCRA.Min() + "\n" +
            " distancia media = " + (notasHCRA.Sum() / numTestes) + "\n"
            );
        Console.WriteLine(
            "Simulated Annealing\n" +
            " distancia minima = " + notasAnnealing.Min() + "\n" +
            " distancia media = " + (notasAnnealing.Sum() / numTestes) + "\n"
            );*/
    }

    static void TesteAlgoritmo(IAlgoritmoHill agoritmo, int numTestes, String nomeAlgorimo, bool inverter = false)
    {
        agoritmo.SuprimirPrints(); //suprimir prints internas de completar algorirtmo
        double[] notas = new double[numTestes];
        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < numTestes; i++)
        {
            agoritmo.FaserTudo();           //corre o passos todos
            notas[i] = agoritmo.GetValue();;//salva o valor maximo encontrado
            agoritmo.Restart();             //restar do algorimo para o procimo passo
        }

        sw.Stop();
        double timeMedio = (sw.ElapsedMilliseconds) / numTestes;

        double bestValue = notas.Max();
        double valorMedio = (notas.Sum() / numTestes);

        if (inverter)
        {
            bestValue = -bestValue;
            valorMedio = -valorMedio;
        }

        Console.WriteLine(
            nomeAlgorimo + "\n" +
            " Melhor valor  = " + bestValue + "\n" +
            " Valor medio = " + valorMedio + "\n" +
            " Tempo Medio = " + timeMedio + " ms\n"
            );

        return;
    }


    static void TesteTabelasBus(int numFilas, int numLateral, int numTestes)
    {
        Bus bus = new Bus(numFilas, numLateral);
        double[] notasHCRA = new double[numTestes];
        double[] notasAnnealing = new double[numTestes];

        for (int i = 0; i < numTestes; i++)
        {
            HillClimbingReinicioAleatorio hillClimmerRA = new HillClimbingReinicioAleatorio(0, 20, new HillClimbing(bus), bus);
            hillClimmerRA.FaserTudo();
            notasHCRA[i] = hillClimmerRA.GetMelhorValor();

            SimulatedAnnealing annealing = new SimulatedAnnealing(bus, double.MaxValue, 80, 0.01, (t) => t * 0.9999);
            annealing.FaserTudo();
            notasAnnealing[i] = annealing.GetMelhorValor();
        }
        Console.WriteLine();
        Console.WriteLine(
            "HillClimbing Reinicio Aleatorio\n" +
            " felicidade Maxima = " + notasHCRA.Max() + "\n" +
            " felicidade media = " + (notasHCRA.Sum() / numTestes) + "\n"
            );
        Console.WriteLine(
            "Simulated Annealing\n" +
            " felicidade Maxima = " + notasAnnealing.Max() + "\n" +
            " felicidade media = " + (notasAnnealing.Sum() / numTestes) + "\n"
            );
    }

    static IAlgoritmoHill[] GetHillClibers(IProblema problema, double valorAlvo)
    {
        HillClimbing hillClimmer1 = new HillClimbing(problema);
        HillClimbingEstocastico hillClimmer2 = new HillClimbingEstocastico(problema);
        HillClimbingEstocasticoUnicoSucessor hillClimmer3 = new HillClimbingEstocasticoUnicoSucessor(problema);
        HillClimbingReinicioAleatorio hillClimmer4 = new HillClimbingReinicioAleatorio(valorAlvo, 20, new HillClimbing(problema), problema);
        SimulatedAnnealing annealing = new SimulatedAnnealing(problema, valorAlvo, 100, 1, (t) => t * 0.999);
        var hillClimmers = new IAlgoritmoHill[] { hillClimmer1, hillClimmer2, hillClimmer3 , hillClimmer4 , annealing };

        return hillClimmers;
    }

    static void DrawHills((int x, int y) size, Montes monte, IAlgoritmoHill[] hillClimmers)
    {
        ResizeWindow(size);
        while (!Raylib.WindowShouldClose())
        {
            acumulador += Raylib.GetFrameTime();

            if (acumulador >= timer[timerIndex]) //para controlar a velocidade de update do player nos estados
            {
                acumulador -= timer[timerIndex];
                for (int i = 0; i < frameSkiper; i++)
                {
                    foreach (IAlgoritmoHill hc in hillClimmers)
                    {
                        hc.FaserPasso();
                    }
                }
            }


            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            for (int x = 0; x < size.x; x++) //desenha mapa
            {
                for (int y = 0; y < size.y; y++)
                {
                    //draw tile
                    double tileValue = monte.GetData(x, y);
                    Rectangle tile = new Rectangle(0, 0, blockSize, blockSize);
                    Rectangle destino = new Rectangle(x * blockSize * zoom, y * blockSize * zoom, blockSize * zoom, blockSize * zoom);

                    //Color cor = Color.Lerp(Color.Red, Color.Green,(float) tileValue / 255);

                    float t = MathF.Pow((float)(tileValue / 255.0), 0.5f);
                    Color cor = Gradiente(t);

                    Raylib.DrawTexturePro(tileset, tile, destino, Vector2.Zero, 0f, cor);
                }
            }

            //draw Player (sempre em cima de tudo o resto)
            for (int i = 0; i < hillClimmers.Length; i++) //draw hillClimbers
            {
                var player = hillClimmers[i].GetEstado();
                Rectangle playerSprite = new Rectangle(0, ((i % hillClimmers.Length)) * 16, blockSize , blockSize);
                Rectangle playerDestino = new Rectangle((int)player[0] * blockSize * zoom, (int)player[1] * blockSize * zoom, blockSize * zoom, blockSize * zoom);
                Raylib.DrawTexturePro(npcs, playerSprite, playerDestino, Vector2.Zero, 0f, Color.White);
            }


            Raylib.EndDrawing();

            //keys
            if (Raylib.IsKeyPressed(KeyboardKey.N)) //reniciar os hillClibers
            {
                Console.WriteLine("\nreset Algoritmos");
                foreach (IAlgoritmoHill hc in hillClimmers)
                {
                    hc.Restart();
                }
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Up))
            {
                updateSpeed(1);
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Down))
            {
                updateSpeed(-1);
            }
        }
        Raylib.CloseWindow();
    }

    static void DrawDamas((int x, int y) size, Damas damas, IAlgoritmoHill hillClimmer)
    {
        ResizeWindow(size);
        while (!Raylib.WindowShouldClose())
        {
            acumulador += Raylib.GetFrameTime();

            if (acumulador >= timer[timerIndex]) //para controlar a velocidade de update do player nos estados
            {
                acumulador -= timer[timerIndex];
                hillClimmer.FaserPasso();
            }


            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            for (int x = 0; x < size.x; x++) //desenha mapa
            {
                for (int y = 0; y < size.y; y++)
                {
                    //draw tile
                    Rectangle tile = new Rectangle(0, 0, blockSize, blockSize);
                    Rectangle destino = new Rectangle(x * blockSize * zoom, y * blockSize * zoom, blockSize * zoom, blockSize * zoom);

                    Color cor = ((x + y) % 2) == 0 ? Color.DarkGray : Color.LightGray;

                    Raylib.DrawTexturePro(tileset, tile, destino, Vector2.Zero, 0f, cor);
                }
            }

            //draw Damas 
            
            double[] player = hillClimmer.GetEstado();
            for (int i = 0; i < player.Length; i++) {
                Rectangle playerSprite = new Rectangle(16, 0, blockSize, blockSize);
                Rectangle playerDestino = new Rectangle(i * blockSize * zoom, (int)player[i] * blockSize * zoom, blockSize * zoom, blockSize * zoom);
                Raylib.DrawTexturePro(npcs, playerSprite, playerDestino, Vector2.Zero, 0f, Color.White);
            }


            Raylib.EndDrawing();

            //keys
            if (Raylib.IsKeyPressed(KeyboardKey.N)) //reniciar os hillClibers
            {
                Console.WriteLine("\nReset");
                hillClimmer.Restart();
            }
            else if(Raylib.IsKeyPressed(KeyboardKey.Up))
            {
                updateSpeed(1);
            }
            else if(Raylib.IsKeyPressed(KeyboardKey.Down))
            {
                updateSpeed(-1);
            }
        }
        Raylib.CloseWindow();
    }

    static void DrawCidades((int x, int y) size, RotaCidades rotaCidades, IAlgoritmoHill[] hillClimmers, Color[] rotasCores)
    {
        ResizeWindow(size);

        Dictionary<int,(int x ,int y)> cidades = rotaCidades.getCidades();
        List<int> keysCidades = cidades.Keys.ToList();

        while (!Raylib.WindowShouldClose())
        {
            acumulador += Raylib.GetFrameTime();

            if (acumulador >= timer[timerIndex]) //para controlar a velocidade de update do player nos estados
            {
                acumulador -= timer[timerIndex];
                for (int i = 0; i < frameSkiper; i++)
                {
                    foreach (IAlgoritmoHill hillClimmer in hillClimmers)
                    {
                        hillClimmer.FaserPasso();
                    }
                }
            }

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            for (int x = 0; x < size.x; x++) //desenha mapa
            {
                for (int y = 0; y < size.y; y++)
                {
                    //draw tile
                    Rectangle tile = new Rectangle(0, 0, blockSize, blockSize);
                    Rectangle destino = new Rectangle(x * blockSize * zoom, y * blockSize * zoom, blockSize * zoom, blockSize * zoom);

                    Raylib.DrawTexturePro(tileset, tile, destino, Vector2.Zero, 0f, Color.White);
                }
            }

            //draw ROTAS
            for (int r = 0; r < hillClimmers.Length; r++) {
                double[] rotas = hillClimmers[r].GetEstado();
                for (int i = 0; i < rotas.Length - 1; i++)
                {
                    double cidade1 = rotas[i];
                    double cidade2 = rotas[i + 1];
                    (int x, int y) c1 = cidades[(int)cidade1];
                    (int x, int y) c2 = cidades[(int)cidade2];

                    Raylib.DrawLineEx(
                        new Vector2((c1.x * blockSize + 8) * zoom, (c1.y * blockSize + 8) * zoom),
                        new Vector2((c2.x * blockSize + 8) * zoom, (c2.y * blockSize + 8) * zoom),
                        5f,
                        rotasCores[r]
                        );
                }
                //ultimo ligado com o primeiro
                double ultimacidade = rotas[rotas.Length - 1];
                double primeiracidade = rotas[0];
                (int x, int y) cu1 = cidades[(int)ultimacidade];
                (int x, int y) cp2 = cidades[(int)primeiracidade];

                Raylib.DrawLineEx(
                    new Vector2((cu1.x * blockSize + 8) * zoom, (cu1.y * blockSize + 8) * zoom),
                    new Vector2((cp2.x * blockSize + 8) * zoom, (cp2.y * blockSize + 8) * zoom),
                    5f,
                    rotasCores[r]
                );
            }

            //draw citys
            foreach (int c in keysCidades)
            {
                (int x, int y) cidade = cidades[c];
                Rectangle citySprite = new Rectangle(32, 0, blockSize, blockSize);
                Rectangle cityDestino = new Rectangle(cidade.x * blockSize * zoom, cidade.y * blockSize * zoom, blockSize * zoom, blockSize * zoom);
                Raylib.DrawTexturePro(npcs, citySprite, cityDestino, Vector2.Zero, 0f, Color.White);

                int fulldigit = c % 100; //captura ate o 99 (2 digits) 

                //digit 1
                int digit1 = fulldigit / 10; //catura o digito das desenas
                Rectangle numberdigit1 = new Rectangle(digit1 * blockSize, 0, blockSize / 2, blockSize);
                Rectangle numberdigit1Destino = new Rectangle(cidade.x * blockSize * zoom, cidade.y * blockSize * zoom, ( blockSize / 2) * zoom, blockSize * zoom);
                Raylib.DrawTexturePro(numbers, numberdigit1, numberdigit1Destino, Vector2.Zero, 0f, Color.White);

                //digit 2
                int digit2 = fulldigit - (digit1*10); //catura o 2 digito
                Rectangle numberdigit2 = new Rectangle(digit2 * blockSize, 0, blockSize / 2, blockSize);
                Rectangle numberdigit2Destino = new Rectangle((cidade.x * blockSize + 7) * zoom, cidade.y * blockSize * zoom, (blockSize / 2) * zoom, blockSize * zoom);
                Raylib.DrawTexturePro(numbers, numberdigit2, numberdigit2Destino, Vector2.Zero, 0f, Color.White);
            }

            Raylib.EndDrawing();

            //keys
            if (Raylib.IsKeyPressed(KeyboardKey.N)) //reniciar os hillClibers
            {
                Console.WriteLine("\nReset");
                rotaCidades.NewCitys(); //novas cidades
                foreach (IAlgoritmoHill hillClimmer in hillClimmers) 
                {
                    hillClimmer.Restart();
                }
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Up))
            {
                updateSpeed(1);
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Down))
            {
                updateSpeed(-1);
            }
        }
        Raylib.CloseWindow();
    }

    static void DrawBus(int numFilas, int numLateral, Bus bus, IAlgoritmoHill[] hillClimmers)
    {
        (int x, int y) size = (numFilas + 2, numLateral * 2 + 3);
        ResizeWindow(size);

        var pessoas = bus.pessoas;

        (int x, int y)[][] art = SetUpBusMap(size, numFilas, numLateral);

        //Dictionary<int, (int x, int y)> cidades = rotaCidades.getCidades();
        //List<int> keysCidades = cidades.Keys.ToList();

        while (!Raylib.WindowShouldClose())
        {
            acumulador += Raylib.GetFrameTime();

            if (acumulador >= timer[timerIndex]) //para controlar a velocidade de update do player nos estados
            {
                acumulador -= timer[timerIndex];
                for (int i = 0; i < frameSkiper; i++)
                {
                    foreach (IAlgoritmoHill hillClimmer in hillClimmers)
                    {
                        hillClimmer.FaserPasso();
                    }
                }
            }

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            for (int x = 0; x < size.x; x++) //desenha mapa
            {
                for (int y = 0; y < size.y; y++)
                {
                    //draw tile
                    Rectangle tile = new Rectangle(art[x][y].x * blockSize, art[x][y].y * blockSize, blockSize, blockSize);
                    Rectangle destino = new Rectangle(x * blockSize * zoom, y * blockSize * zoom, blockSize * zoom, blockSize * zoom);

                    Raylib.DrawTexturePro(busTileset, tile, destino, Vector2.Zero, 0f, Color.White);
                }
            }
            var estado = hillClimmers[0].GetEstado();
            //draw pessoas
            foreach (int idPessoa in estado)
            {
                Pessoa pessoa = bus.pessoas[idPessoa]; //pegar a pessoa
                Rectangle pessoaSprite = new Rectangle(32, 0, blockSize, blockSize);
                Rectangle pessoaDestino = new Rectangle(pessoa.id * blockSize * zoom, pessoa.id * blockSize * zoom, blockSize * zoom, blockSize * zoom);
                Raylib.DrawTexturePro(npcs, pessoaSprite, pessoaDestino, Vector2.Zero, 0f, Color.White);

                int id = pessoa.id;
                Rectangle numberdigit1 = new Rectangle(id * blockSize, 0, blockSize / 2, blockSize);
                Rectangle numberdigit1Destino = new Rectangle(pessoa.id * blockSize * zoom, pessoa.id * blockSize * zoom, (blockSize / 2) * zoom, blockSize * zoom);
                Raylib.DrawTexturePro(numbers, numberdigit1, numberdigit1Destino, Vector2.Zero, 0f, Color.White);
            }

            Raylib.EndDrawing();

            //keys
            if (Raylib.IsKeyPressed(KeyboardKey.N)) //reniciar os hillClibers
            {
                Console.WriteLine("\nReset");
                foreach (IAlgoritmoHill hillClimmer in hillClimmers)
                {
                    hillClimmer.Restart();
                }
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Up))
            {
                updateSpeed(1);
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Down))
            {
                updateSpeed(-1);
            }
        }
        Raylib.CloseWindow();
    }

    //função para criar o visual do bus
    static (int x, int y)[][] SetUpBusMap((int x, int y) size, int numFilas, int numLateral)
    {
        (int x, int y)[][] art = new (int x, int y)[size.x][];
        for (int i = 0; i < size.x; i++)
        {
            art[i] = new (int x, int y)[size.y];
        }

        for(int x = 1; x < size.x-1; x++)
        {
            for (int y = 1; y < size.y - 1; y++)
            {
                art[x][y] = (1, 1);
            }
        }

        for (int x = 2; x < size.x - 1; x++)
        {
            art[x][numLateral + 1] = (2, 2);
        }


        art[0][0] = (0, 0); //canto superior esquerdo
        for(int y = 1; y < size.y-1; y++)//parede lateral esquerda
        {
            art[0][y] = (0, 1); 
        }
        art[0][size.y - 1] = (0, 4); //canto superior esquerdo

        for(int x = 1; x < size.x-1; x++) //parede Superior
        {
            art[x][0] = (1, 0);   
        }
        art[size.x - 1][0] = (3, 0); //curva do vidro 1 cima
        art[size.x - 1][1] = (3, 1); //curva do vidro 2 cima
        art[size.x - 1][2] = (3, 2); //condutor

        for (int y = 3; y < size.y - 2; y++)//parede direita
        {
            art[size.x - 1][y] = (4, 2);
        }

        for (int x = 1; x < size.x - 1; x++) //parede inferior
        {
            art[x][size.y -1] = (1, 4);
        }
        art[size.x - 1][size.y - 2] = (3, 3); //curva do vidro 1 cima
        art[size.x - 1][size.y - 1] = (3, 4); //curva do vidro 2 cima

        return art;
    }

    //função para ajudar a criar o gradiente de verde->amarelo->vermelho, feita com ajuda da AI
    static Color Gradiente(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        if (t < 0.5f)
            return Color.Lerp(Color.Red, Color.Yellow, t * 2f);       // 0 → 0.5: vermelho → amarelo
        else
            return Color.Lerp(Color.Yellow, Color.Green, (t - 0.5f) * 2f); // 0.5 → 1: amarelo → verde
    }

    static void updateSpeed(int update)
    {
        if (update >= 1) //aumentar velocidade
        {
            if (timerIndex == 0) //velociade maxima
            {
                frameSkiper++; //frame Skip
                return;
            }
            else
            {
                acumulador = 0;//reset acumulador
                timerIndex += -1; //aumenta
            }
        }
        else //diminuir
        {
            if(frameSkiper > 1) //resetFrameSkiper
            {
                frameSkiper = 1;
            }

            if (timerIndex == timer.Length - 1) //velociade minima
            {
                return;
            }
            else
            {
                acumulador = 0; //reset acumulador
                timerIndex += 1; //diminui
            }
        }
    }
}