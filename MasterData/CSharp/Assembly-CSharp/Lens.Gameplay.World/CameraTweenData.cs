using System;
using UnityEngine;

namespace Lens.Gameplay.World;

[Serializable]
public class CameraTweenData
{
	public CameraTweenType TweenType;

	public float Duration;

	public AnimationCurve Curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
}
