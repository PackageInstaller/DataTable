using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class CelPointLightBehaviour : PlayableBehaviour
{
	[ColorUsage(true, true)]
	public Color nearColor = Color.white;

	[ColorUsage(true, true)]
	public Color farColor = Color.white;

	[Min(0f)]
	public float intensity = 1f;

	[Min(0f)]
	public float range = 1f;

	public Vector2 smoothRange = new Vector2(0f, 1f);

	public Vector3 position;

	[NotKeyable]
	public bool animatePosition;

	public Vector3 rotate;

	[NotKeyable]
	public bool animateRotation;

	internal bool HasValidParameters()
	{
		if (IsFinite(nearColor.r) && IsFinite(nearColor.g) && IsFinite(nearColor.b) && IsFinite(nearColor.a) && IsFinite(farColor.r) && IsFinite(farColor.g) && IsFinite(farColor.b) && IsFinite(farColor.a) && IsFinite(intensity) && intensity >= 0f && IsFinite(range) && range >= 0f && IsFinite(smoothRange.x) && IsFinite(smoothRange.y) && smoothRange.x >= 0f && smoothRange.y <= 1f && smoothRange.x <= smoothRange.y && (!animatePosition || (IsFinite(position.x) && IsFinite(position.y) && IsFinite(position.z))))
		{
			if (animateRotation)
			{
				if (IsFinite(rotate.x) && IsFinite(rotate.y))
				{
					return IsFinite(rotate.z);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool IsFinite(float value)
	{
		if (!float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}
}
