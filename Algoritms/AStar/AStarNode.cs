using path_finding_bfs.Classes;

namespace path_finding_bfs.Algoritms.AStar;

public class ASNode
{
    public Node Current { get; set; }
    public Node? Parent { get; set; }

    public ASNode(Node current, Node? parent)
    {
        Current = current;
        Parent = parent;
    }
}