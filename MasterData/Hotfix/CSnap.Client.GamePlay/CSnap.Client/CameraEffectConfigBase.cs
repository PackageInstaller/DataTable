using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public abstract class CameraEffectConfigBase : ScriptableObject
{
	public CameraEffectLayer effectLayer;

	public float effectDuration;

	public string cameraEffectDescribe;

	public float effectPriority;

	public bool needExitTime = true;

	protected AnimationCurve exitLerpCurve;

	public static AnimationCurve DefaultExitLerpCurve = new AnimationCurve(new Keyframe(0f, 1f, 0f, -4f), new Keyframe(0.25f, 0f, -4f, 0f));

	public AnimationCurve GetExitLerpCurve()
	{
		if (exitLerpCurve == null || exitLerpCurve.length == 0)
		{
			return DefaultExitLerpCurve;
		}
		return exitLerpCurve;
	}
}
