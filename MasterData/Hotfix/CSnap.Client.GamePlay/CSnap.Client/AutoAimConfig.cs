using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(fileName = "AutoAimConfig_Default.asset", menuName = "ProjectX/AutoAimConfig")]
public class AutoAimConfig : ScriptableObject
{
	public AnimationCurve DistanceValue = new AnimationCurve();

	public float DistanceValueMax = 1f;

	public float DistanceXMax = 50f;

	public float RotateTime = 0.35f;

	public float LockSliderClearTime = 1f;

	public float FireEscapeLimit = 10f;

	public float SecondLockStateYScale = 10f;

	public float FireForbiddenlimit = 0.5f;

	public Vector2 NormalAutoAim = new Vector2(500f, 250f);

	public Vector2 SecondAutoAim = new Vector2(600f, 300f);

	public float RotatePauseOnHide = 1f;

	public float RotatePauseOn0p = 10f;
}
