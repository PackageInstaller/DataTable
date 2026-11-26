using System;
using Lens.RenderPipeline.Splines;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class SplineMoveBehaviour : PlayableBehaviour
{
	public SplinePath spline;

	public bool reverse;

	public Vector3 euler;

	[HideInInspector]
	public double currentTime;

	private float _t;

	private float t
	{
		get
		{
			if (!reverse)
			{
				return _t;
			}
			return 1f - _t;
		}
	}

	public Vector3 GetCurrentPosition()
	{
		return spline.GetPosition(t);
	}

	public Quaternion GetCurrentRotation()
	{
		Quaternion rotation = spline.GetRotation(t);
		rotation.eulerAngles += euler;
		return rotation;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		_t = (float)(playable.GetTime() / playable.GetDuration());
	}
}
