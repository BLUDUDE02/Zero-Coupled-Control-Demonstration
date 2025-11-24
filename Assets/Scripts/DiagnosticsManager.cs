using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DiagnosticsManager : MonoBehaviour
{
    [Header("Config")]
    public Transform trackingObject;
    public int maxSampleCount = 1000000;
    public float timeStep = 0.1f;

    [Header("UI")]
    public Color trailColor = Color.teal;
    public Color botColor = Color.orange;
    public Color bgColor = Color.darkBlue;
    public TextMeshProUGUI curPosText;

    [Header("2D Graph Settings")]
    public RectTransform mapRect;
    public RectTransform coreRect;
    public LineRenderer mapLine;
    public TextMeshProUGUI maxMText;
    public TextMeshProUGUI minMText;

    [Header("Time Graph Settings")]
    public int renderWindow = 256;
    public RectTransform vertGraphRect;
    public LineRenderer vertLine;
    public TextMeshProUGUI maxVText;
    public TextMeshProUGUI minVText;

    //private variables
    private List<(Vector3, Vector3)> positionList = new List<(Vector3, Vector3)>();
    private float time = 0;
    private float maxPos = 0;

    [HideInInspector] public bool canBegin = false;

    public List<(Vector3, Vector3)> GetData()
    {
        return positionList;
    }

    void Start()
    {
        vertLine.startColor = trailColor;
        vertLine.endColor = trailColor;
        Image vgBg = vertGraphRect.GetComponent<Image>();
        vgBg.color = new Color(bgColor.r, bgColor.g, bgColor.b, 0.5f);

        mapLine.startColor = trailColor;
        mapLine.endColor = trailColor;
        Image mapBg = mapRect.GetComponent<Image>();
        mapBg.color = new Color(bgColor.r, bgColor.g, bgColor.b, 0.5f);
    }

    void FixedUpdate()
    {
        if (canBegin)
        {
            time += Time.deltaTime;
            if (time >= timeStep)
            {
                Vector3 rotation = NormalizeRot(trackingObject.eulerAngles);
                positionList.Add((trackingObject.position, rotation));
                curPosText.text = $"Current Position: ({trackingObject.position.x:F2}, {trackingObject.position.y:F2}, {trackingObject.position.z:F2}) Rotation: ({rotation.x:F2}, {rotation.y:F2}, {rotation.z:F2})";
                DrawOsciliscope(positionList.TakeLast(renderWindow).Select(data => data.Item1.y).ToList(), vertLine, vertGraphRect.rect);
                Draw2DMap(positionList.TakeLast(renderWindow).Select(data => new Vector2(data.Item1.x, data.Item1.z)).ToList(), mapLine, mapRect.rect, coreRect);
                time = 0;
            }
        }
    }

    private float NormalizeAngle(float a)
    {
        if (a > 180f) a -= 360f;
        return a;
    }

    private Vector3 NormalizeRot(Vector3 euler)
    {
        return new Vector3(
            NormalizeAngle(euler.x),
            NormalizeAngle(euler.y),
            NormalizeAngle(euler.z)
        );
    }

    void DrawOsciliscope(List<float> list, LineRenderer lr, Rect rect)
    {
        if (list.Count() > 2)
        {
            int count = list.Count;

            lr.positionCount = count;
            lr.useWorldSpace = false;
            float min = list.Min();
            float max = list.Max();
            maxVText.text = $"{max:F2}";
            minVText.text = $"{min:F2}";

            for (int i = 0; i < count; i++)
            {
                float x = rect.width / count * i;
                float raw = list[i];
                float percent = (raw - min) / (max - min);
                float y = percent * rect.height;
                lr.SetPosition(i, new Vector2(x, y));
            }
        }
    }

    void Draw2DMap(List<Vector2> list, LineRenderer lr, Rect rect, RectTransform marker)
    {
        if (list.Count() > 2)
        {
            int count = list.Count;
            lr.positionCount = count;
            lr.useWorldSpace = false;
            float maxX = list.Select(coord => Mathf.Abs(coord.x)).ToList().Max();
            float maxY = list.Select(coord => Mathf.Abs(coord.y)).ToList().Max();
            float max = Mathf.Max(maxX, maxY);

            maxPos = Mathf.Max(max, maxPos);

            maxMText.text = $"{maxPos:F2}";
            minMText.text = $"{-maxPos:F2}";

            for (int i = 0; i < count; i++)
            {
                Vector2 sample = list[i];
                float rawX = sample.x;
                float rawY = sample.y;
                float percentX = (rawX + maxPos) / (maxPos * 2);
                float percentY = (rawY + maxPos) / (maxPos * 2);
                float x = percentX * rect.width;
                float y = percentY * rect.height;
                Vector2 coord = new Vector2(x, y);
                lr.SetPosition(i, coord);
                if (i == count - 1)
                {
                    marker.anchoredPosition = coord;
                }
            }
        }
    }
}
