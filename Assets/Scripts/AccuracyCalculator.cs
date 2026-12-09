using System;
using System.Collections.Generic;
using UnityEngine;

public class AccuracyCalculator
{
    private const int ComparisonPointCount = 128;
    public static float CalculateAccuracy(List<Vector2> targetPoints, List<Vector2> drawnPoints, float maxAverageError)
    {
        // error checks if lists are empty or out of bounds
        if (targetPoints == null) throw new ArgumentNullException(nameof(targetPoints));
        if (drawnPoints == null) throw new ArgumentNullException(nameof(drawnPoints));
        if (maxAverageError <= 0f || float.IsNaN(maxAverageError) || float.IsInfinity(maxAverageError))
        {
            throw new ArgumentOutOfRangeException(nameof(maxAverageError));
        }

        if (!TryNormalize(targetPoints, out List<Vector2> normalizedTarget) ||
            !TryNormalize(drawnPoints, out List<Vector2> normalizedDrawing))
        {
            return 0f;
        }

        List<Vector2> targetSamples = Resample(normalizedTarget, ComparisonPointCount);
        List<Vector2> drawnSamples = Resample(normalizedDrawing, ComparisonPointCount);
        if (targetSamples.Count != ComparisonPointCount || drawnSamples.Count != ComparisonPointCount)
        {
            return 0f;
        }

        // finds distance between each pair of target and drawn points
        float errorSum = 0f;
        for (int i = 0; i < ComparisonPointCount; i++)
        {
            errorSum += Vector2.Distance(targetSamples[i], drawnSamples[i]);
        }
        // average error per point
        float averageError = errorSum / ComparisonPointCount;
        return Mathf.Clamp01(1f - averageError / maxAverageError) * 100f;
    }
    
    // adjusts path so that size does not affect accuracy
    private static bool TryNormalize(List<Vector2> points, out List<Vector2> normalized)
    {
        normalized = null;
        if (points.Count < 2) // not a line
        {
            return false;
        }

        Vector2 min = points[0];
        Vector2 max = points[0];
        for (int i = 1; i < points.Count; i++)
        {
            min = Vector2.Min(min, points[i]);
            max = Vector2.Max(max, points[i]);
        }

        float scale = Mathf.Max(max.x - min.x, max.y - min.y);
        if (scale <= Mathf.Epsilon)
        {
            return false;
        }
        // finds center of larger bound as base
        Vector2 center = (min + max) * 0.5f;
        normalized = new List<Vector2>(points.Count);
        // moves each point by the center, and the scale
        for (int i = 0; i < points.Count; i++)
        {
            normalized.Add((points[i] - center) / scale);
        }

        return true;
    }

    // recalculates points to be evenly spaced for drawn and target shapes
    private static List<Vector2> Resample(List<Vector2> points, int sampleCount)
    {
        var vertices = new List<Vector2>(points.Count);
        for (int i = 0; i < points.Count; i++)
        {
            if (vertices.Count == 0 || points[i] != vertices[vertices.Count - 1])
            {
                vertices.Add(points[i]);
            }
        }

        if (vertices.Count < 2)
        {
            return new List<Vector2>();
        }

        var cumulativeLengths = new List<float>(vertices.Count) { 0f };
        float totalLength = 0f;
        for (int i = 1; i < vertices.Count; i++)
        {
            totalLength += Vector2.Distance(vertices[i - 1], vertices[i]);
            cumulativeLengths.Add(totalLength);
        }

        if (totalLength <= Mathf.Epsilon)
        {
            return new List<Vector2>();
        }

        var samples = new List<Vector2>(sampleCount);
        int segmentIndex = 0;
        for (int i = 0; i < sampleCount; i++)
        {
            float distance = totalLength * i / (sampleCount - 1);
            while (segmentIndex < vertices.Count - 2 &&
                   cumulativeLengths[segmentIndex + 1] < distance)
            {
                segmentIndex++;
            }

            float segmentLength = cumulativeLengths[segmentIndex + 1] - cumulativeLengths[segmentIndex];
            float t = (distance - cumulativeLengths[segmentIndex]) / segmentLength;
            samples.Add(Vector2.Lerp(vertices[segmentIndex], vertices[segmentIndex + 1], t));
        }

        return samples;
    }
}
