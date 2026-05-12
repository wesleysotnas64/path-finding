using Raylib_cs;
using System.Numerics;

namespace path_finding_bfs.Classes;

public class Node
{
    public Vector2 Index { get; set; }
    public Vector2 Position { get; set; }
    public Vector2 Size { get; set; }
    public Color Color { get; set; }
    public bool IsObstacle { get; set; } = false;
    public bool IsInitial { get; set; } = false;
    public bool IsFinal { get; set; } = false;
    public bool IsVisited {get; set; } = false;
    public bool IsPath { get; set; } = false;
    public bool IsCurrent { get; set; } = false;

    //A*
    // Custo do início até este nó (G)
    public float GCost { get; set; }
    
    // Estimativa de custo deste nó até o final (H - Heurística)
    public float HCost { get; set; }

    // Custo Total (F = G + H)
    // Usamos uma propriedade calculada (Expression-bodied member)
    public float FCost => GCost + HCost;

    private static readonly Random _random = new Random();

    public Node(Vector2 position, Vector2 size, Color color, bool isInitial, bool isFinal)
    {
        Position = position;
        Size = size;
        Color = color;
        IsInitial = isInitial;
        IsFinal = isFinal;

        VerifyIsObstacle();
        VerifyIsInitial();
        VerifyIsFinal();
    }

    public void Draw()
    {
        Vector2 topLeft = new Vector2(
            Position.X - (Size.X / 2),
            Position.Y - (Size.Y / 2)
        );

        Color colorToDraw = Color;

        // ORDEM DE PRIORIDADE:
        if (IsPath) 
        {
            colorToDraw = Color.Yellow; // O nó que está sendo processado agora
        }
        else if (IsCurrent)
        {
            colorToDraw = Color.SkyBlue; // Cor para o caminho final (ajuste conforme preferir)
        }
        else if (IsVisited && !IsInitial && !IsFinal)
        {
            colorToDraw = Color.Blue; // Nós já explorados
        }

        Raylib.DrawRectangleV(topLeft, Size, colorToDraw);

        if (IsObstacle)
        {
            float radius = Size.X / 3.0f; 
            Raylib.DrawCircleV(Position, radius, Color.Red);
        }
    }

    private void DrawDebug(Vector2 topLeft)
    {
        string debugText = $"({(int)Position.X},{(int)Position.Y})";
        
        Raylib.DrawText(
            debugText,
            (int)topLeft.X + 2,
            (int)topLeft.Y + 2,
            10,
            Color.Red
        );
    }

    private void VerifyIsObstacle()
    {
        float threshold = 0.25f;
        float randomValue = (float)_random.NextDouble();
        if (randomValue < threshold)
        {
            IsObstacle = true;
        }
    }

    private void VerifyIsInitial()
    {
        if (IsInitial)
        {
            Color = Color.Purple;
            IsObstacle = false;
        }
    }

    private void VerifyIsFinal()
    {
        if (IsFinal)
        {
            Color = Color.Green;
            IsObstacle = false;
        }
    }

    public Node Clone()
{
    Node newNode = new Node(Position, Size, Color, IsInitial, IsFinal);
    newNode.Index = this.Index;
    newNode.IsObstacle = this.IsObstacle; // Mantém o mesmo obstáculo
    return newNode;
}
}