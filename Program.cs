using System.Numerics;
using path_finding_bfs.Algoritms.BFS;
using path_finding_bfs.Algoritms.DFS;
using path_finding_bfs.Algoritms.AStar; // Adicionado A*
using path_finding_bfs.Classes;
using Raylib_cs;

// --- CONFIGURAÇÃO ---
bool isComparative = true; // Mude para false para ver apenas um algoritmo
// --------------------

const int mapWidth = 800;
const int screenHeight = 800;
const float nodeSize = 20f;

// Se for comparativo, largura dobrada. Se não, largura simples.
int screenWidth = isComparative ? mapWidth * 2 : mapWidth;

Raylib.InitWindow(screenWidth, screenHeight, isComparative ? "Comparativo: BFS vs DFS" : "Visualização Única");
Raylib.SetTargetFPS(60);

int cols = mapWidth / (int)nodeSize;
int rows = screenHeight / (int)nodeSize;

// Inicialização dos mapas
Map map1 = new Map(cols, rows, nodeSize);
AStar algo1 = new AStar(map1);

// Só inicializa o segundo se for comparativo
Map? map2 = isComparative ? new Map(map1) : null;
DFS? algo2 = (isComparative && map2 != null) ? new DFS(map2) : null;

int deltaTime = 0;

while (!Raylib.WindowShouldClose())
{
    // LÓGICA DE ATUALIZAÇÃO
    deltaTime++;
    if (deltaTime >= 0) 
    {
        deltaTime = 0;
        algo1.VisitNode();
        
        if (isComparative && algo2 != null)
        {
            algo2.VisitNode();
        }
    }
    
    // LÓGICA DE DESENHO
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    if (isComparative)
    {
        // Desenha lado esquerdo (BFS)
        map1.Draw();
        Raylib.DrawText("BFS", 20, 20, 20, Color.White);

        // Desenha lado direito (DFS)
        Raylib.BeginScissorMode(mapWidth, 0, mapWidth, screenHeight);
        DrawMapWithOffset(map2!, mapWidth);
        Raylib.EndScissorMode();

        Raylib.DrawLine(mapWidth, 0, mapWidth, screenHeight, Color.White);
        Raylib.DrawText("DFS", mapWidth + 20, 20, 20, Color.White);
    }
    else
    {
        // Desenha apenas o mapa principal ocupando a tela toda
        map1.Draw();
        Raylib.DrawText("Algoritmo Ativo", 20, 20, 20, Color.White);
    }

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

// Função auxiliar de câmera
void DrawMapWithOffset(Map map, int offsetX)
{
    Camera2D camera = new Camera2D
    {
        Offset = new Vector2(offsetX, 0),
        Target = new Vector2(0, 0),
        Rotation = 0.0f,
        Zoom = 1.0f
    };

    Raylib.BeginMode2D(camera);
    map.Draw();
    Raylib.EndMode2D();
}