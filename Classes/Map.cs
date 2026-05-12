

using System.Numerics;
using Raylib_cs;

namespace path_finding_bfs.Classes;


public class Map
{
    public int Columns { get; private set; }
    public int Rows { get; private set; }
    public float NodeSize { get; private set; }
    public Node[,] Grid { get; private set; }

    public Map(int cols, int rows, float nodeSize)
    {
        Columns = cols;
        Rows = rows;
        NodeSize = nodeSize;
        Grid = new Node[cols, rows];
        
        GenerateNodes();
    }

    public Map(Map original)
    {
        Columns = original.Columns;
        Rows = original.Rows;
        NodeSize = original.NodeSize;
        Grid = new Node[Columns, Rows];

        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                Grid[x, y] = original.Grid[x, y].Clone();
            }
        }
    }

    private void GenerateNodes()
    {
        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                Vector2 centerPosition = new Vector2(
                    x * NodeSize + (NodeSize / 2),
                    y * NodeSize + (NodeSize / 2)
                );

                Grid[x, y] = new Node(
                    centerPosition, 
                    new Vector2(NodeSize - 2f, NodeSize - 2f), 
                    (x+y)%2==0?Color.LightGray:Color.DarkGray,
                    (x==0 && y==0),
                    (x==Columns-1 && y==Rows-1)
                );

                Grid[x, y].Index = new Vector2(x, y);
            }
        }
    }

    public void Draw()
    {
        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                Grid[x, y].Draw();
            }
        }
    }

    public void ResetCosts()
    {
        for (int x = 0; x < Columns; x++)
        {
            for (int y = 0; y < Rows; y++)
            {
                Grid[x, y].GCost = 0;
                Grid[x, y].HCost = 0;
                Grid[x, y].IsVisited = false;
                Grid[x, y].IsCurrent = false;
                Grid[x, y].IsPath = false;
            }
        }
    }
}