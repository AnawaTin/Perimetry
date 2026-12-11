// PatternLibrary.cs
using System.Collections.Generic;
using UnityEngine;

public static class PatternLibrary
{
    // Builds any up/down-symmetric row grid. Coordinates are right-eye, in degrees.
    // rowY: positive row heights; halfWidth: how far each row extends; extras: odd points (nasal step etc.)
    public static List<Vector2> RowGrid(int[] rowY, int[] halfWidth, int spacing, Vector2[] extras)
    {
        var pts = new List<Vector2>();
        for (int i = 0; i < rowY.Length; i++)
            foreach (int sign in new[] { 1, -1 })
                for (int x = -halfWidth[i]; x <= halfWidth[i]; x += spacing)
                    pts.Add(new Vector2(x, sign * rowY[i]));
        if (extras != null) pts.AddRange(extras);
        return pts;
    }

    public static List<Vector2> P24_2() => RowGrid(
        new[] { 3, 9, 15, 21 }, new[] { 21, 21, 15, 9 }, 6,
        new[] { new Vector2(-27, 3), new Vector2(-27, -3) });   // 54 points

    public static List<Vector2> P30_2() => RowGrid(
        new[] { 3, 9, 15, 21, 27 }, new[] { 27, 27, 21, 15, 9 }, 6, null);   // 76 points

    public static List<Vector2> ForEye(List<Vector2> pts, bool rightEye)
    {
        if (rightEye) return new List<Vector2>(pts);
        return pts.ConvertAll(p => new Vector2(-p.x, p.y));
    }
}