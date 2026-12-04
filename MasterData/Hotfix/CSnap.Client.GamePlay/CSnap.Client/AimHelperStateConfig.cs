using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class AimHelperStateConfig
{
	public float BaseAngleSpeed = 90f;

	public float RotateYPercent = 1f;

	public AnimationCurve RotSpWithAngle = new AnimationCurve();

	public float RotSpWithAngleMax = 60f;

	public AnimationCurve RotSpWithDistance = new AnimationCurve();

	public float RotSpWithDistanceMax = 50f;

	public float SwipeSpeedFactor = 0.5f;

	public float SwipeSpeedThreshold = 200f;

	public float ExitCapsuleTimeFactor = 0.2f;

	public float ExitCapsuleTimeThreshold = 0.5f;

	public float DeviationAngleFactor = 0.1f;

	public float DeviationAngleThreshold = 30f;

	public bool StopOnCapsule;
}
