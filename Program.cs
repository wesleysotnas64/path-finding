using System.Numerics;
using path_finding_bfs.Algoritms.BFS;
using path_finding_bfs.Algoritms.DFS;
using path_finding_bfs.Classes;
using Raylib_cs;

// Janela larga para caber os dois
const int mapWidth = 800;
const int screenWidth = 1600; 
const int screenHeight = 800;
const float nodeSize = 40f;

Raylib.InitWindow(screenWidth, screenHeight, "Comparativo: BFS (Esquerda) vs DFS (Direita)");
Raylib.SetTargetFPS(60);

int cols = mapWidth / (int)nodeSize;
int rows = screenHeight / (int)nodeSize;

// Cria o mapa original e uma cópia IDÊNTICA em obstáculos
Map mapBFS = new Map(cols, rows, nodeSize);
Map mapDFS = new Map(mapBFS); 

BFS bfs = new BFS(mapBFS);
DFS dfs = new DFS(mapDFS);

int deltaTime = 0;

while (!Raylib.WindowShouldClose())
{
    deltaTime++;
    if (deltaTime >= 0) // Velocidade do passo
    {
        deltaTime = 0;
        bfs.VisitNode();
        dfs.VisitNode();
    }
    
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    // --- Desenha BFS (Lado Esquerdo) ---
    mapBFS.Draw();
    Raylib.DrawText("BFS - Busca em Largura", 20, 20, 20, Color.White);

    // --- Desenha DFS (Lado Direito com deslocamento de 800px) ---
    // Precisamos transladar o desenho para a direita
    Raylib.BeginScissorMode(800, 0, 800, 800); // Garante que nada vaze
    
    // Pequeno truque: como o Draw do Node usa posições absolutas, 
    // você pode adicionar um parâmetro de offset no seu Map.Draw(int offsetX)
    // Ou simplesmente mover a câmera se estiver usando Camera2D.
    // Para simplificar agora, vamos ajustar o Draw do Map:
    DrawMapWithOffset(mapDFS, 800);
    
    Raylib.EndScissorMode();
    
    Raylib.DrawText("DFS - Busca em Profundidade", 820, 20, 20, Color.White);
    Raylib.DrawLine(800, 0, 800, 800, Color.White); // Linha divisória

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

// Função auxiliar apenas para o comparativo
void DrawMapWithOffset(Map map, int offsetX)
{
    // Criamos a câmera configurando o Offset e o Target
    Camera2D camera = new Camera2D();
    camera.Offset = new Vector2(offsetX, 0); // Onde na TELA o desenho começa
    camera.Target = new Vector2(0, 0);       // Qual ponto do MUNDO a câmera olha
    camera.Rotation = 0.0f;
    camera.Zoom = 1.0f;

    Raylib.BeginMode2D(camera);
    map.Draw();
    Raylib.EndMode2D();
}