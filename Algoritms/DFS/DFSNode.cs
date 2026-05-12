using path_finding_bfs.Classes;

namespace path_finding_bfs.Algoritms.DFS;

public class DFSNode
{
    public Node Current { get; set; }
    public Node? Parent { get; set; }

    public DFSNode(Node current, Node? parent)
    {
        Current = current;
        Parent = parent;
    }
}