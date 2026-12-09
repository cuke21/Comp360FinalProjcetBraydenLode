using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using Unity.VisualScripting;

public class Draw : MonoBehaviour
{
    public InputHandler inputHandler;
    private Camera main_camera;
    public GameObject brush;
    public DrawingShape targetShape;
    
    // stores scores drawn for current round
    public List<float> roundScores = new List<float>();
    
    // how forgiving the shape comparison is
    [Min(0.001f)] public float accuracyThreshold = 0.5f;
    // reference for score calculation and drawing time
    [Min(0.001f)] public float targetDurationSeconds = 5f;
    // base score before accuracy calculation
    [Min(0f)] public float maxScore = 100f;

    public LineRenderer currentLineRenderer;
    private float strokeStartTime;
    private bool drawingEnabled;
    private bool waitForInputRelease;

    private Vector2 lastPos;

    public float LastAccuracy { get; private set; }
    public float LastScore { get; private set; }
    public float LastElapsedSeconds { get; private set; }

    private void Awake()
    {
        main_camera = Camera.main;
        if (inputHandler == null)
        {
            Debug.LogError("Draw requires an InputHandler reference.", this);
        }

        if (brush == null || brush.GetComponent<LineRenderer>() == null)
        {
            Debug.LogError("Draw requires a brush prefab with a LineRenderer.", this);
        }
    }

    private void Update()
    {
        if (waitForInputRelease)
        {
            if (inputHandler != null &&
                inputHandler.clickAction != null &&
                inputHandler.clickAction.IsPressed())
            {
                return;
            }

            waitForInputRelease = false;
        }

        // times when drawing might stop
        if (!drawingEnabled ||
            inputHandler == null ||
            inputHandler.clickAction == null ||
            !inputHandler.CanDraw ||
            !inputHandler.clickAction.IsPressed() ||
            inputHandler.ActivePointer == null)
        {
            if (currentLineRenderer != null)
            {
                CompleteStroke();
            }

            return;
        }

        Vector2 pointerPosition = inputHandler.ActivePointer.position.ReadValue();
        Vector3 screenPosition = new Vector3(
            pointerPosition.x,
            pointerPosition.y,
            -main_camera.transform.position.z);
        Vector2 worldPosition = main_camera.ScreenToWorldPoint(screenPosition);
        
        // creating new brush stroke if not already drawing
        if (currentLineRenderer == null)
        {
            CreateBrush(worldPosition);
            lastPos = worldPosition;
            strokeStartTime = Time.time;
        }
        // only places point if mouse has moved since last frame
        else if (worldPosition != lastPos)
        {
            AddPoint(worldPosition);
            lastPos = worldPosition;
        }
    }


    private void CreateBrush(Vector2 worldPosition)
    {
        GameObject brushInstance = Instantiate(brush);
        currentLineRenderer = brushInstance.GetComponent<LineRenderer>();
        if (currentLineRenderer == null)
        {
            Destroy(brushInstance);
            Debug.LogError("The brush must contain a LineRenderer.", this);
            return;
        }

        currentLineRenderer.SetPosition(0, worldPosition);
        currentLineRenderer.SetPosition(1, worldPosition);
    }

    // add point to existing brush stroke
    private void AddPoint(Vector2 pointPos)
    {
        currentLineRenderer.positionCount++;
        int positionIndex = currentLineRenderer.positionCount - 1;
        currentLineRenderer.SetPosition(positionIndex, pointPos);
    }

    // complete current brush stroke
    private void CompleteStroke()
    {
        LineRenderer completedLine = currentLineRenderer;
        if (completedLine == null)
        {
            return;
        }

        // preparing points to be stored
        currentLineRenderer = null;
        Vector3[] positions = new Vector3[completedLine.positionCount];
        int positionCount = completedLine.GetPositions(positions);
        var drawnPoints = new List<Vector2>(positionCount);

        // storing drawn positions in drawnPoints for accuracy to be calculated
        for (int i = 0; i < positionCount; i++)
        {
            drawnPoints.Add(positions[i]);
        }

        // calls method to calculate accuracy based on shape and points drawn
        LastAccuracy = AccuracyCalculator.CalculateAccuracy(
            ShapeGenerator.GetTemplatePoints(targetShape), // finds points from ShapeGenerator enum entry
            drawnPoints,
            accuracyThreshold);

        LastElapsedSeconds = Mathf.Max(Time.time - strokeStartTime, 0.001f); // time since starting stroke
        // ease in and out speed score
        float speedBaseScore = maxScore * (Mathf.Cos(Mathf.PI * LastElapsedSeconds / targetDurationSeconds) + 1 ) / 2;
        LastScore = speedBaseScore * (LastAccuracy / 100f); // speed and accuracy
        roundScores.Add(LastScore); // stores scores for current round, if multiple attempts made in same round
        Debug.Log(
            $"{targetShape}: accuracy {LastAccuracy:F1}%, time {LastElapsedSeconds:F2}s, score {LastScore:F1}",
            this);

        StartCoroutine(FadeAndDestroy(completedLine));
    }

    // checks if drawing is allowed
    // set true in Main by the start of a round and false by StopDrawing()
    public void SetDrawingEnabled(bool enabled)
    {
        if (drawingEnabled && !enabled)
        {
            StopDrawing();
            return;
        }

        if (!drawingEnabled && enabled &&
            inputHandler != null &&
            inputHandler.clickAction != null &&
            inputHandler.clickAction.IsPressed())
        {
            waitForInputRelease = true;
        }

        drawingEnabled = enabled;
    }

    public void StopDrawing()
    {
        drawingEnabled = false;
        if (inputHandler != null &&
            inputHandler.clickAction != null &&
            inputHandler.clickAction.IsPressed())
        {
            waitForInputRelease = true;
        }

        if (currentLineRenderer != null)
        {
            CompleteStroke();
        }
    }

    private IEnumerator FadeAndDestroy(LineRenderer line)
    {
        const float fadeDuration = 0.6f;
        Gradient gradient = line.colorGradient;
        GradientColorKey[] colorKeys = gradient.colorKeys;
        GradientAlphaKey[] originalAlphaKeys = gradient.alphaKeys;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            float alphaMultiplier = 1f - elapsed / fadeDuration;
            var fadedAlphaKeys = new GradientAlphaKey[originalAlphaKeys.Length];
            for (int i = 0; i < originalAlphaKeys.Length; i++)
            {
                fadedAlphaKeys[i] = new GradientAlphaKey(
                    originalAlphaKeys[i].alpha * alphaMultiplier,
                    originalAlphaKeys[i].time);
            }

            gradient.SetKeys(colorKeys, fadedAlphaKeys);
            line.colorGradient = gradient;
            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(line.gameObject);
    }

    private void OnValidate()
    {
        accuracyThreshold = Mathf.Max(accuracyThreshold, 0.001f);
        targetDurationSeconds = Mathf.Max(targetDurationSeconds, 0.001f);
        maxScore = Mathf.Max(maxScore, 0f);
    }
}
