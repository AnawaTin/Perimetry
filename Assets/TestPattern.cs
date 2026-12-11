using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Perimetry/Test Pattern")]
public class TestPattern : ScriptableObject
{
    public enum Source { Preset24_2, Preset30_2, Custom }

    public string patternName = "24-2";
    public Source source = Source.Preset24_2;
    public List<Vector2> customPoints = new List<Vector2>();   // right-eye degrees, used when Custom
    public float stimulusSizeDeg = 0.43f;

    public List<Vector2> GetPoints(bool rightEye)
    {
        var pts = source switch
        {
            Source.Preset24_2 => PatternLibrary.P24_2(),
            Source.Preset30_2 => PatternLibrary.P30_2(),
            _ => customPoints
        };
        return PatternLibrary.ForEye(pts, rightEye);
    }
}