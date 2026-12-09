using System;
using System.Collections.Generic;
using UnityEngine;

// shape name references
public enum DrawingShape
{
    Square,
    Circle,
    Triangle,
    Star
}

public class ShapeGenerator
{
    private static readonly DrawingShape[] Shapes =
        (DrawingShape[])Enum.GetValues(typeof(DrawingShape));

    // randomly chooses shape from enum list
    public static DrawingShape GetRandomShape()
    {
        return Shapes[UnityEngine.Random.Range(0, Shapes.Length)];
    }

    public static List<Vector2> GetTemplatePoints(DrawingShape shape)
    {
        switch (shape)
        {
            case DrawingShape.Square:
                return new List<Vector2>
                {
                    // starts in top left, moves counter clockwise
                    new Vector2(-1f, 1f),
                    new Vector2(-1f, -1f),
                    new Vector2(1f, -1f),
                    new Vector2(1f, 1f),
                    new Vector2(-1f, 1f)
                };
            case DrawingShape.Circle:
                return CreateCircle();
            case DrawingShape.Triangle:
                return new List<Vector2>
                {
                    // starts bottom left, moves clockwise
                    new Vector2(-1f, -1f),
                    new Vector2(0f, 1f),
                    new Vector2(1f, -1f),
                    new Vector2(-1f, -1f)
                };
            case DrawingShape.Star:
                return CreateStar();
            default:
                throw new ArgumentOutOfRangeException(nameof(shape), shape, "Unsupported drawing shape.");
        }
    }

    // plots points around a circle
    private static List<Vector2> CreateCircle()
    {
        const int segmentCount = 128;
        var points = new List<Vector2>(segmentCount + 1);

        for (int i = 0; i <= segmentCount; i++)
        {
            float angle = Mathf.PI * 0.5f + 2f * Mathf.PI * i / segmentCount;
            points.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
        }

        return points;
    }

    // plots points around a circle to form a 5 point circle
    private static List<Vector2> CreateStar()
    {
        const int vertexCount = 5;
        var points = new List<Vector2>(vertexCount + 1);

        for (int i = 0; i <= vertexCount; i++)
        {
            // this formula is what made my star start with the correct point and direction 
            float angle = Mathf.PI * 0.5f + Mathf.PI * 6 * (i+4) / 5f;
            float radius = 1f;
            points.Add(new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius));
        }

        return points;
    }
}

