using System;
using UnityEngine;

[Serializable]
public class BatchedLine
{
	public Vector3 Start;

	public Vector3 End;

	public Vector3 PivotPoint;

	public Quaternion Rotation;

	public Color Color;

	public float RemainLifeTime;

	public bool IsEnabled;

	public BatchedLine(Vector3 InStart, Vector3 InEnd, Vector3 InPivotPoint, Quaternion InRotation, Color InColor, float InRemainLifeTime)
	{
		Start = InStart;
		End = InEnd;
		PivotPoint = InPivotPoint;
		Rotation = InRotation;
		Color = InColor;
		RemainLifeTime = InRemainLifeTime;
		IsEnabled = true;
	}
}
