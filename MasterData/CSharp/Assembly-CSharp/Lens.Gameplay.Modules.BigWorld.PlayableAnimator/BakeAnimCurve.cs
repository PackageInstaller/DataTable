using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class BakeAnimCurve
{
	public EAnimState stateName;

	public EBoneName boneName;

	public AnimationCurve animCurveY;

	public float stepHeight;

	public float stepLength;

	public float highestStepLength;
}
