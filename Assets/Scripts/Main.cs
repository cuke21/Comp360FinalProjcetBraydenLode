using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Linq;

[RequireComponent(typeof(Draw))]
public class Main : MonoBehaviour
{
    private Camera mainCamera;
    [SerializeField] private int targetFPS = 60;
    [SerializeField, Min(0.001f)] private float drawTimerDefault = 5f;
    [SerializeField] private Color shapeStartColor = Color.green;
    [SerializeField] private Color shapeMiddleColor = Color.yellow;
    [SerializeField] private Color shapeEndColor = Color.blue;

    private Draw draw;
    private LineRenderer targetPreview;
    private float drawTimer;
    public string lastShape;
    public float lastScoreMax;
    public float score;

    public float RemainingTime { get; private set; }

    private void Awake()
    {
        // set display settings
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFPS;
        mainCamera = Camera.main;
        draw = GetComponent<Draw>();
    }

    private void Start()
    {
        if (mainCamera == null)
        {
            Debug.LogError("Main requires a camera tagged MainCamera.", this);
            enabled = false;
            return;
        }

        if (draw == null || draw.brush == null)
        {
            Debug.LogError("Main requires a Draw component with a brush prefab assigned.", this);
            enabled = false;
            return;
        }

        CreateTargetPreview();
        StartRound();
    }

    private void Update()
    {
        drawTimer -= Time.deltaTime; // decrements drawing time
        RemainingTime = Mathf.Max(drawTimer, 0f);
        if (drawTimer <= 0f)
        {
            // stores info to be displayed on screen
            lastShape = draw.targetShape.ToString();
            if (draw.roundScores.Count > 0)
            {
                lastScoreMax = draw.roundScores.Max();
            }
            else
            {
                lastScoreMax = 0f;
            }
            draw.roundScores.Clear();
            score += lastScoreMax;
            draw.StopDrawing();
            StartRound();
        }
    }

    // picks a random shape, resets timers, displays target, and enables drawing
    private void StartRound()
    {
        draw.targetShape = ShapeGenerator.GetRandomShape();
        draw.targetDurationSeconds = drawTimerDefault;
        drawTimer = drawTimerDefault;
        RemainingTime = drawTimer;
        UpdateTargetPreview();
        draw.SetDrawingEnabled(true);
    }

    // sets up a game object that displays the target shape to be drawn
    private void CreateTargetPreview()
    {
        var previewObject = new GameObject("Target Shape");
        targetPreview = previewObject.AddComponent<LineRenderer>();
        LineRenderer brushRenderer = draw.brush.GetComponent<LineRenderer>();
        targetPreview.sharedMaterial = brushRenderer.sharedMaterial;
        targetPreview.useWorldSpace = true;
        targetPreview.loop = false;
        targetPreview.widthMultiplier = 0.06f;
        targetPreview.numCapVertices = 4;
        targetPreview.sortingOrder = 10;

        var gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(shapeStartColor, 0f),
                new GradientColorKey(shapeMiddleColor, 0.5f),
                new GradientColorKey(shapeEndColor, 1f)
            },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        targetPreview.colorGradient = gradient;
    }

    // updates the target shape preview to match the current target shape
    private void UpdateTargetPreview()
    {
        List<Vector2> templatePoints = ShapeGenerator.GetTemplatePoints(draw.targetShape);
        float shapeScale = Mathf.Min(
            mainCamera.orthographicSize * 0.24f,
            mainCamera.orthographicSize * mainCamera.aspect * 0.24f);
        Vector3 center = new Vector3(
            mainCamera.transform.position.x,
            mainCamera.transform.position.y,
            0f);

        targetPreview.positionCount = templatePoints.Count;
        for (int i = 0; i < templatePoints.Count; i++)
        {
            Vector2 point = templatePoints[i] * shapeScale;
            targetPreview.SetPosition(i, center + new Vector3(point.x, point.y, 0f));
        }
    }

    private void OnValidate()
    {
        drawTimerDefault = Mathf.Max(drawTimerDefault, 0.001f);
    }

    private void OnDestroy()
    {
        if (targetPreview != null)
        {
            Destroy(targetPreview.gameObject);
        }
    }
}