using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StimulusController : MonoBehaviour
{
    [Header("Fixation")]
    public Transform fixation;          
    public float fixationSizeDeg = 0.5f;
    [Header("References")]
    public Transform stimulus;              // sphere, child of StimulusRig (which is a child of the camera)

    [Header("Geometry")]
    public float distance = 3f;             // metres from the eye
    float sizeDeg => pattern.stimulusSizeDeg;           // Goldmann III stimulus size

    [Header("Timing")]
    public int durationFrames = 18;         // 200 ms at 90 Hz (use 14 at 72 Hz, 24 at 120 Hz)
    public float minGapSeconds = 0.8f;      // random pause between stimuli
    public float maxGapSeconds = 1.4f;

    [Header("Test")]
    public bool rightEye = true;
    public bool showDebugGrid = false;      // tick to see all 54 points at once instead of running the test
    public TestPattern pattern;
    // ---------- The 24-2 pattern ----------
    List<Vector2> GetTestPoints() => pattern.GetPoints(rightEye);

    // ---------- Angles -> position and size ----------
    Vector3 DirFromField(Vector2 deg)
    {
        float ecc = deg.magnitude * Mathf.Deg2Rad;      // distance from fixation
        float mer = Mathf.Atan2(deg.y, deg.x);          // direction around fixation
        return new Vector3(Mathf.Sin(ecc) * Mathf.Cos(mer),
                           Mathf.Sin(ecc) * Mathf.Sin(mer),
                           Mathf.Cos(ecc));
    }

    float Diameter() => 2f * distance * Mathf.Tan(0.5f * sizeDeg * Mathf.Deg2Rad);

    void Place(Transform t, Vector2 deg)
    {
        t.localPosition = DirFromField(deg) * distance;
        t.localScale = Vector3.one * Diameter();
    }

    // ---------- Helpers ----------
    void Shuffle(List<Vector2> list)                    // Fisher-Yates shuffle
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    void ShowGrid(List<Vector2> pts)
    {
        foreach (var p in pts)
        {
            var dot = Instantiate(stimulus.gameObject, transform);
            dot.SetActive(true);
            Place(dot.transform, p);
        }
    }

    // ---------- Run ----------
    IEnumerator Start()
    {
        fixation.localPosition = new Vector3(0f, 0f, distance);
        fixation.localScale = Vector3.one * (2f * distance * Mathf.Tan(0.5f * fixationSizeDeg * Mathf.Deg2Rad));
        var pts = GetTestPoints();
        Debug.Log($"{pattern.patternName}: {pts.Count} points");   // prints pattern name and point count
        stimulus.gameObject.SetActive(false);

        if (showDebugGrid)
        {
            ShowGrid(pts);
            yield break;                                   // stop here, don't run the test
        }

        Shuffle(pts);
        foreach (var p in pts)
        {
            Place(stimulus, p);
            stimulus.gameObject.SetActive(true);
            for (int f = 0; f < durationFrames; f++) yield return null;   // wait N frames
            stimulus.gameObject.SetActive(false);

            yield return new WaitForSeconds(Random.Range(minGapSeconds, maxGapSeconds));
        }

        Debug.Log("Test sequence complete");
    }
}