using System.Collections.Generic;
using PathCreation;
using UnityEngine;

[ExecuteInEditMode]
public class dev_bezierPathEditor : PathCreator
{
	public static readonly string SAVE_PATH = "/GameData/Resources/" + BezierPathData.BEZIER_PATH_RESOURCE_PATH;

	private void Awake()
	{
		InitPathCreator();
	}

	private void Update()
	{
	}

	public void InitPathCreator()
	{
		bezierPath.Space = PathSpace.xyz;
		bezierPath.ControlPointMode = BezierPath.ControlMode.Automatic;
		bezierPath.IsClosed = false;
		EditorData.keepConstantHandleSize = true;
	}

	public void LoadPathPoint(List<Vector3> in_points)
	{
		if (in_points != null)
		{
			bezierPath = new BezierPath(in_points);
		}
	}
}
