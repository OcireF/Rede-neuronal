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
    static Texture2D emotes;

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
                "(6) - Tabelas comparar resultados (100x100) (35 cidades) hillClimblers + Simulated Annealing\n" +

                "\nTextes Parte 3.3 (aplicação)\n" +
                "(7) - felicidade no Bus (6 filas, 3 cadeiras por lateral) hillClimbler com reinício aleatório (left) vs Simulated Annealing (right)\n" +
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
                    Bus(6, 3);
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
        emotes = Raylib.LoadTexture(AppContext.BaseDirectory + "Assets/sentimentos.png");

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
        HillClimbingReinicioAleatorio hillClimmer4 = new HillClimbingReinicioAleatorio(double.MaxValue, 20, new HillClimbing(bus), bus);
        var anealing = new SimulatedAnnealing(bus, double.MaxValue, 80, 0.01, (t) => t * 0.9999);
        IAlgoritmoHill[] algoritmos = { hillClimmer4, anealing };

        DrawBus(numFilas, numLateral, bus, algoritmos); //int numFilas, int numLateral, Bus bus, IAlgoritmoHill[] hillClimmers
    }

    static void TesteTabelasCidades((int x, int y) size, int numCidades, int numTestes)
    {
        RotaCidades cidades = new RotaCidades(size, numCidades);

        Console.WriteLine();
        String type = "Km"; //tipo do valor a maximizar
        TesteAlgoritmo(new HillClimbing(cidades), numTestes, "hillClimbing", type, true);
        TesteAlgoritmo(new HillClimbingEstocastico(cidades), numTestes, "hillClimbing estocastico", type, true);
        TesteAlgoritmo(new HillClimbingEstocasticoUnicoSucessor(cidades), numTestes, "hillClimbing estocastico com unico Sucessor", type, true);
        TesteAlgoritmo(new HillClimbingReinicioAleatorio(0, 20, new HillClimbing(cidades), cidades), numTestes, "hillClimbing Reinicio Aleatorio", type, true);
        TesteAlgoritmo(new SimulatedAnnealing(cidades, 0, 80, 0.01, (t) => t * 0.9999), numTestes, "Simulated Annealing", type, true);
    }

    static void TesteTabelasBus(int numFilas, int numLateral, int numTestes)
    {
        Bus bus = new Bus(numFilas, numLateral);
        String type = "felicidade"; //tipo do valor a maximizar
        TesteAlgoritmo(new HillClimbingReinicioAleatorio(double.MaxValue, 20, new HillClimbing(bus), bus), numTestes, "hillClimbing Reinicio Aleatorio", type);
        TesteAlgoritmo(new SimulatedAnnealing(bus, double.MaxValue, 80, 0.01, (t) => t * 0.9999), numTestes, "Simulated Annealing", type);

        /*double[] notasHCRA = new double[numTestes];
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
            );*/
    }

    static void TesteAlgoritmo(IAlgoritmoHill agoritmo, int numTestes, String nomeAlgorimo, String type = "", bool inverter = false)
    {
        agoritmo.SuprimirPrints(); //suprimir prints internas de completar algorirtmo
        double[] notas = new double[numTestes];
        int passostotais = 0;

        Console.WriteLine("Testando " + nomeAlgorimo + " (" + numTestes + " testes)");

        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < numTestes; i++)
        {
            Console.Write(i + " ");
            int passosFeitos = agoritmo.FaserTudo(); //corre o passos todos
            passostotais += passosFeitos;
            notas[i] = agoritmo.GetValue();;//salva o valor maximo encontrados
            agoritmo.Restart();             //restar do algorimo para o procimo teste
        }

        sw.Stop();
        Console.Write("\n"); //fim dos testes

        double timeMedio = (sw.ElapsedMilliseconds) / numTestes;

        double bestValue = notas.Max();
        double valorMedio = (notas.Sum() / numTestes);

        if (inverter)
        {
            bestValue = -bestValue;
            valorMedio = -valorMedio;
        }
        int passosMedios = passostotais / numTestes;

        Console.WriteLine(
            " Melhor valor = " + bestValue + " " + type + "\n" +
            " Valor medio = " + valorMedio + " " + type + "\n" +
            " Passos medios = " + passosMedios + "\n" +
            " Tempo Medio = " + timeMedio + " ms\n"
            );

        return;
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
        (int x, int y) size = ((numFilas + 3) , numLateral * 2 + 3);
        ResizeWindow((size.x * hillClimmers.Length, size.y));
        var offsetX = (numFilas + 3);

        var pessoas = bus.pessoas;

        (int x, int y)[][] art = SetUpBusMap(size, numFilas, numLateral);
        Dictionary<int, (int x, int y)> cadeiras = setUpCadeiras(size, numFilas, numLateral);

        bool drawNumbers = false;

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
            for (int h = 0; h < hillClimmers.Length; h++)
            {
                for (int x = 0; x < size.x; x++) //desenha mapa
                {
                    for (int y = 0; y < size.y; y++)
                    {
                        //draw tile
                        Rectangle tile = new Rectangle(art[x][y].x * blockSize, art[x][y].y * blockSize, blockSize, blockSize);
                        Rectangle destino = new Rectangle((x + offsetX * h) * blockSize * zoom, y * blockSize * zoom, blockSize * zoom, blockSize * zoom);

                        Raylib.DrawTexturePro(busTileset, tile, destino, Vector2.Zero, 0f, Color.White);
                    }
                }
                var estado = hillClimmers[h].GetEstado();
                //draw pessoas
                //foreach (int idPessoa in estado)
                for (int i = 0; i < estado.Length; i++)
                {
                    int pessoaID = (int)estado[i];
                    (int x, int y) pos = cadeiras[i];
                    Pessoa pessoa = bus.pessoas[pessoaID]; //pegar a pessoa
                    Rectangle pessoaSprite = new Rectangle(48, pessoa.sexo == "M" ? 0 : 16, blockSize, blockSize);
                    Rectangle pessoaDestino = new Rectangle((pos.x + offsetX * h) * blockSize * zoom, pos.y * blockSize * zoom, blockSize * zoom, blockSize * zoom);
                    Raylib.DrawTexturePro(npcs, pessoaSprite, pessoaDestino, Vector2.Zero, 0f, Color.White);

                    /*
                    //letra
                    Rectangle letra = new Rectangle((pessoaID % 26) * blockSize, 0, blockSize / 2, blockSize / 2);//catura a letra
                    Rectangle letraDestino = new Rectangle((pos.x * blockSize + 4) * zoom, (pos.y * blockSize + 4) * zoom, (blockSize / 2) * zoom, (blockSize / 2) * zoom);
                    Raylib.DrawTexturePro(abc, letra, letraDestino, Vector2.Zero, 0f, Color.White);*/

                    int felicidade = pessoa.AvaliarCompanhia(bus.PessoasVesinhas(i, estado)); //capturar a felicidade da pessoa
                    int emote = 0; //ofset indicador 
                    if (felicidade <= -5) //sellect emote
                        emote = 0;
                    else if (felicidade < 0)
                        emote = 1;
                    else if (felicidade == 0)
                        emote = 2;
                    else if (felicidade < 5)
                        emote = 3;
                    else if (felicidade >= 5)
                        emote = 4;

                    Rectangle emoteSprite = new Rectangle(emote * blockSize, 0, blockSize, blockSize);
                    Rectangle emoteDestino = new Rectangle((pos.x + offsetX * h) * blockSize * zoom, pos.y * blockSize * zoom, blockSize * zoom, blockSize * zoom);
                    Raylib.DrawTexturePro(emotes, emoteSprite, emoteDestino, Vector2.Zero, 0f, Color.White);

                    if (drawNumbers)
                    {
                        //digit 1
                        int digit1 = pessoaID / 10; //catura o digito das desenas
                        Rectangle numberdigit1 = new Rectangle(digit1 * blockSize, 0, blockSize / 2, blockSize);
                        Rectangle numberdigit1Destino = new Rectangle(((pos.x + offsetX * h) * blockSize + 0) * zoom, (pos.y * blockSize - 1) * zoom, (blockSize / 2) * zoom, blockSize * zoom);
                        Raylib.DrawTexturePro(numbers, numberdigit1, numberdigit1Destino, Vector2.Zero, 0f, Color.White);

                        //digit 2
                        int digit2 = pessoaID - (digit1 * 10); //catura o 2 digito
                        Rectangle numberdigit2 = new Rectangle(digit2 * blockSize, 0, blockSize / 2, blockSize);
                        Rectangle numberdigit2Destino = new Rectangle(((pos.x + offsetX * h) * blockSize + 7) * zoom, (pos.y * blockSize - 1) * zoom, (blockSize / 2) * zoom, blockSize * zoom);
                        Raylib.DrawTexturePro(numbers, numberdigit2, numberdigit2Destino, Vector2.Zero, 0f, Color.White);
                    }
                }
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
            if (Raylib.IsKeyPressed(KeyboardKey.S)) //show numbers
            {
                drawNumbers = !drawNumbers;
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
        //art indexs
        (int x, int y) cantoSE = (0, 0);
        (int x, int y) cantoIE = (0, 2);
        (int x, int y) cantoSD = (4, 0);
        (int x, int y) cantoID = (4, 2);

        (int x, int y) backWall = (0, 1);
        (int x, int y) upWall = (2, 0);
        (int x, int y) downWall = (2, 2);
        (int x, int y) frontMirror = (4, 1);

        (int x, int y) rodaSE = (1, 0);
        (int x, int y) rodaIE = (1, 2);
        (int x, int y) rodaSD = (3, 0);
        (int x, int y) rodaID = (3, 2);

        (int x, int y) cadeira = (1, 1);
        (int x, int y) busfloor = (2, 1);
        (int x, int y) motorista = (3, 1);

        //setup variable
        (int x, int y)[][] art = new (int x, int y)[size.x][];
        for (int i = 0; i < size.x; i++)
        {
            art[i] = new (int x, int y)[size.y];
        }


        //back of bus
        art[0][0] = cantoSE; //canto superior esquerdo
        for(int y = 1; y < size.y-1; y++)//parede lateral esquerda
        {
            art[0][y] = backWall; 
        }
        art[0][size.y - 1] = cantoIE; //canto inferior esquerdo

        //front of bus
        art[size.x - 1][0] = cantoSD;
        for (int y = 1; y < size.y - 1; y++)//parede direita
        {
            art[size.x - 1][y] = frontMirror;
        }
        art[size.x - 1][size.y - 1] = cantoID;

        //superior do bus
        for (int x = 1; x < size.x-1; x++) //parede Superior
        {
            art[x][0] = upWall;
        }
        //inferior do bus
        for (int x = 1; x < size.x - 1; x++) //parede inferior
        {
            art[x][size.y -1] = downWall;
        }
        //4 rodas //size.y - 2
        art[1][0] = rodaSE;
        art[size.x - 2][0] = rodaSD;
        art[1][size.y - 1] = rodaIE;
        art[size.x - 2][size.y - 1] = rodaID;

        //interior do bus
        //cadeiras
        for (int x = 1; x < size.x - 2; x++) //setupCaderias
        {
            for (int y = 1; y < size.y - 1; y++)
            {
                art[x][y] = cadeira;
            }
        }
        for (int x = 2; x < size.x - 1; x++) //clear onde não tem cadeiras e é chão
        {
            art[x][numLateral + 1] = busfloor;
        }
        //parte do motorista
        art[size.x - 2][1] = motorista;
        for (int y = 2; y < size.y - 1; y++) //passagem para a saida
        {
            art[size.x - 2][y] = busfloor;
        }


        return art;
    }
    //funcao criar os lugares de cada cadeira
    static Dictionary<int, (int x, int y)> setUpCadeiras((int x, int y) size, int numFilas, int numLateral)
    {
        var cadeiras = new Dictionary<int, (int x, int y)>();
        int xStart = size.x - 3;
        int yStart = 1;
        int cadeiraIndex = 0;

        for (int f = 0; f < numFilas - 1; f++) //menos a ultima fila
        {
            for(int b = 0; b < numLateral * 2; b++)
            {
                int space = 0; //espaco entre cadeiras
                if(b >= numLateral)
                {
                    space = 1;
                }

                cadeiras.Add(cadeiraIndex, (xStart - f, yStart + space + b));
                cadeiraIndex++;
            }
        }

        //fila do fundo
        for (int b = 0; b < numLateral * 2 + 1; b++)
        {
            cadeiras.Add(cadeiraIndex, (xStart - numFilas+1, yStart + b));
            cadeiraIndex++;
        }
        return cadeiras;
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