using UnityEngine;

public enum TrialType { Normal, FalsePositive, FalseNegative, BlindSpot }

public struct StimulusSpec
{
    public Vector2 pos;        // degrees
    public float sizeDeg;
    public float intensity;    // later: dB, converted through your luminance table
    public TrialType type;
}