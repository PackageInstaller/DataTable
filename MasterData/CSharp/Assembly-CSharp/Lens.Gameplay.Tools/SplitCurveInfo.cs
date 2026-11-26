using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public class SplitCurveInfo
{
	public AnimationCurve animationCurve;

	public float startPosition;

	public float endPosition;

	public float startTime;

	public float endTime;
}
