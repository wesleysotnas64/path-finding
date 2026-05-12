using System.Numerics;
using path_finding_bfs.Classes;

namespace path_finding_bfs.Algoritms.AStar;

public class AStar
{
    public Map Map { get; private set; }
    public List<ASNode> OpenList { get; private set; } // Nós a serem explorados
    public List<ASNode> History { get; private set; }  // Para reconstrução do caminho
    public List<Node> FinalPath { get; private set; } = new List<Node>();
    public bool Found { get; private set; } = false;

    private Node _targetNode;

    public AStar(Map map)
    {
        Map = map;
        OpenList = new List<ASNode>();
        History = new List<ASNode>();
        // No seu grid, o alvo é o último nó (inferior direito)
        _targetNode = Map.Grid[Map.Columns - 1, Map.Rows - 1];
        Init();
    }

    private void Init()
    {
        Node startNode = Map.Grid[0, 0];
        startNode.IsVisited = true;
        
        // No início, o custo G é 0
        startNode.GCost = 0;
        startNode.HCost = CalcularManhattan(startNode, _targetNode);
        
        ASNode initialAS = new ASNode(startNode, null);
        OpenList.Add(initialAS);
        History.Add(initialAS);
    }

    public void VisitNode()
    {
        if (OpenList.Count == 0 || Found) return;

        // --- O CORAÇÃO DO A* ---
        // Ordenamos pela menor soma (F = G + H). 
        // Se houver empate no F, o desempate é pelo menor H (mais perto do alvo)
        ASNode active = OpenList
            .OrderBy(n => n.Current.FCost)
            .ThenBy(n => n.Current.HCost)
            .First();

        OpenList.Remove(active);
        active.Current.IsCurrent = true;

        if (active.Current.IsFinal)
        {
            Found = true;
            ReconstruirCaminho(active);
            return;
        }

        ExplorarVizinhos(active);
        //active.Current.IsCurrent = false;
    }

    private void ExplorarVizinhos(ASNode parentASNode)
    {
        int currentX = (int)parentASNode.Current.Index.X;
        int currentY = (int)parentASNode.Current.Index.Y;

        Vector2[] directions = {
            new Vector2(0, -1), new Vector2(0, 1),
            new Vector2(-1, 0), new Vector2(1, 0)
        };

        foreach (var dir in directions)
        {
            int targetX = currentX + (int)dir.X;
            int targetY = currentY + (int)dir.Y;

            if (targetX >= 0 && targetX < Map.Columns && targetY >= 0 && targetY < Map.Rows)
            {
                Node neighbor = Map.Grid[targetX, targetY];

                // Se for obstáculo ou já processado com um custo menor, ignora
                if (neighbor.IsObstacle || neighbor.IsVisited) continue;

                // Custo G: Custo do pai + 1 (distância de 1 quadrado)
                float tentativeGCost = parentASNode.Current.GCost + 1;

                // Se o vizinho ainda não foi visitado:
                neighbor.IsVisited = true;
                neighbor.GCost = tentativeGCost;
                neighbor.HCost = CalcularManhattan(neighbor, _targetNode);

                ASNode neighborAS = new ASNode(neighbor, parentASNode.Current);
                OpenList.Add(neighborAS);
                History.Add(neighborAS);
            }
        }
    }

    // Heurística de Manhattan: soma das distâncias absolutas X e Y
    private float CalcularManhattan(Node a, Node b)
    {
        return Math.Abs(a.Index.X - b.Index.X) + Math.Abs(a.Index.Y - b.Index.Y);
    }

    private void ReconstruirCaminho(ASNode endNode)
    {
        ASNode? temp = endNode;
        while (temp != null)
        {
            FinalPath.Add(temp.Current);
            temp = History.Find(n => n.Current == temp.Parent);
        }

        foreach (var node in FinalPath)
        {
            node.IsPath = true;
        }
    }
}