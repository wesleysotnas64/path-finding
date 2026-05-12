using System.Numerics;
using path_finding_bfs.Classes;

namespace path_finding_bfs.Algoritms.DFS;

public class DFS
{
    public Map Map { get; private set; }
    
    // No DFS, embora usemos uma List, ela se comporta como uma PILHA (Stack)
    // O último nó a entrar será o primeiro a ser processado (LIFO)
    public List<DFSNode> DiscoveryStack { get; private set; }
    public List<DFSNode> History { get; private set; }
    public List<Node> FinalPath { get; private set; } = new List<Node>();
    public bool Found { get; private set; } = false;

    public DFS(Map map)
    {
        Map = map;
        DiscoveryStack = new List<DFSNode>();
        History = new List<DFSNode>();
        Init();
    }

    private void Init()
    {
        Node startNode = Map.Grid[0, 0];
        startNode.IsVisited = true;
        
        // Criamos o nó inicial sem pai (null)
        DFSNode initialDFS = new DFSNode(startNode, null);
        
        DiscoveryStack.Add(initialDFS);
        History.Add(initialDFS);
    }

    public void VisitNode()
    {
        // Se a pilha esvaziar, não há mais caminhos para explorar
        if (DiscoveryStack.Count == 0 || Found) return;

        // --- A GRANDE DIFERENÇA DO DFS ---
        // Em vez de remover o índice [0] (Fila), removemos o ÚLTIMO índice (Pilha)
        // Isso faz o algoritmo "mergulhar" no vizinho mais recente descoberto
        int lastIndex = DiscoveryStack.Count - 1;
        DFSNode active = DiscoveryStack[lastIndex];
        DiscoveryStack.RemoveAt(lastIndex);

        // Limpamos o "foco" do nó anterior (opcional, para visualização)
        active.Current.IsCurrent = true;

        if (active.Current.IsFinal)
        {
            Found = true;
            ReconstruirCaminho(active);
            return;
        }

        ExplorarVizinhos(active);

        // Desativamos o foco para que o próximo nó amarelo se destaque
        //active.Current.IsCurrent = false; 
    }

    private void ExplorarVizinhos(DFSNode parentDFSNode)
    {
        int currentX = (int)parentDFSNode.Current.Index.X;
        int currentY = (int)parentDFSNode.Current.Index.Y;

        // Ordem das direções: No DFS, a ordem aqui dita a "preferência" da cobra
        Vector2[] directions = {
            new Vector2(0, -1), // Cima
            new Vector2(0, 1),  // Baixo
            new Vector2(-1, 0), // Esquerda
            new Vector2(1, 0)   // Direita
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
                    // Marcamos como visitado para não entrar em loops
                    neighbor.IsVisited = true;
                    
                    DFSNode neighborDFS = new DFSNode(neighbor, parentDFSNode.Current);
                    
                    // Adicionamos ao final da lista (Topo da Pilha)
                    DiscoveryStack.Add(neighborDFS);
                    History.Add(neighborDFS);
                }
            }
        }
    }

    private void ReconstruirCaminho(DFSNode endNode)
    {
        DFSNode? temp = endNode;

        // O processo de reconstrução é idêntico: seguimos os "Parents"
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