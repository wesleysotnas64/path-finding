using System.Numerics;
using path_finding_bfs.Classes;

namespace path_finding_bfs.Algoritms.BFS;

public class BFS
{
    public Map Map { get; private set; }
    public List<BFSNode> DiscoveryQueue { get; private set; }
    public List<BFSNode> History { get; private set; }
    public List<Node> FinalPath { get; private set; } = new List<Node>();
    public bool Found { get; private set; } = false;

    public BFS(Map map)
    {
        Map = map;
        DiscoveryQueue = new List<BFSNode>();
        History = new List<BFSNode>();
        Init();
    }

    private void Init()
    {
        Node startNode = Map.Grid[0, 0];
        startNode.IsVisited = true;
        BFSNode initialBFS = new BFSNode(startNode, null);
        DiscoveryQueue.Add(initialBFS);
        History.Add(initialBFS);
    }

    public void VisitNode()
    {
        if (DiscoveryQueue.Count == 0 || Found) return;

        // 1. Pega o nó e marca como o atual
        BFSNode active = DiscoveryQueue[0];
        DiscoveryQueue.RemoveAt(0);
        active.Current.IsCurrent = true; // Ativa o foco

        if (active.Current.IsFinal)
        {
            Found = true;
            ReconstruirCaminho(active);
            // Opcional: deixar o final como IsCurrent = false aqui se desejar
            return;
        }

        ExplorarVizinhos(active);

        // 2. Após processar os vizinhos, ele deixa de ser o "foco"
        //active.Current.IsCurrent = false; 
    }

    private void ExplorarVizinhos(BFSNode parentBFSNode)
    {
        int currentX = (int)parentBFSNode.Current.Index.X;
        int currentY = (int)parentBFSNode.Current.Index.Y;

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

                if (!neighbor.IsObstacle && !neighbor.IsVisited)
                {
                    neighbor.IsVisited = true;
                    BFSNode neighborBFS = new BFSNode(neighbor, parentBFSNode.Current);
                    
                    DiscoveryQueue.Add(neighborBFS);
                    History.Add(neighborBFS);
                }
            }
        }
    }

    private void ReconstruirCaminho(BFSNode endNode)
    {
        BFSNode? temp = endNode;

        while (temp != null)
        {
            FinalPath.Add(temp.Current);
            
            // Aqui está o pulo do gato: procuramos no History 
            // quem é o BFSNode cujo 'Current' é o 'Parent' do nó atual
            temp = History.Find(n => n.Current == temp.Parent);
        }

        foreach (var node in FinalPath)
        {
            node.IsPath = true;
        }
    }
}