using System;
using System.Collections.Generic;
using PathCreation;
using UnityEngine;

[Serializable]
public class BezierPathData : ScriptableObject
{
	public static readonly string BEZIER_PATH_RESOURCE_PATH = "BezierPath/";

	public List<Vector3> ListPoint = new List<Vector3>();

	public float UnlockDistance;

	public void FillData(BezierPath in_bezierPath, float in_unlockDistance)
	{
		if (in_bezierPath != null)
		{
			for (int i = 0; i < in_bezierPath.NumAnchorPoints; i++)
			{
				ListPoint.Add(in_bezierPath.get_Item(i * 3));
			}
			UnlockDistance = in_unlockDistance;
		}
	}
}
