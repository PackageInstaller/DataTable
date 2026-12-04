using System;
using ParadoxNotion.Design;
using UnityEngine;
using XCTools;

namespace Flux;

[Serializable]
public class FTweenVector3_Ex : FTween<Vector3>
{
	public bool isBezier;

	public bool lookForward;

	[ShowIf("isBezier", "1")]
	public Vector3 _handlePoint;

	public Vector3 HandlePoint
	{
		get
		{
			return _handlePoint;
		}
		set
		{
			_handlePoint = value;
		}
	}

	public FTweenVector3_Ex(Vector3 from, Vector3 to)
	{
		_from = from;
		_to = to;
	}

	public override Vector3 GetValue(float t)
	{
		float t2 = FEasing.Tween(0f, 1f, t, _easingType);
		if (isBezier)
		{
			return MathTool.GetBezierPoint2(_from, _to, HandlePoint, t2);
		}
		return MathTool.LinearVec3(_from, _to, t2);
	}

	public Vector3 GetSpeed(float t)
	{
		float t2 = FEasing.Tween(0f, 1f, t, _easingType);
		return MathTool.GetBezierPoint2_Speed(_from, _to, HandlePoint, t2);
	}
}
