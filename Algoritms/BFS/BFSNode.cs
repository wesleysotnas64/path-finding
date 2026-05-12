
using path_finding_bfs.Classes;

namespace path_finding_bfs.Algoritms.BFS;

public class BFSNode
{
    public Node Current { get; set; }
    public Node? Parent { get; set; }

    public BFSNode(Node current, Node? parent)
    {
        Current = current;
        Parent = parent;
    }
}
