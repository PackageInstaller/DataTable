using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class CameraShakeFovSettings
{
	public bool usePerlinNoiseShake;

	public AnimationCurve perlinSampleSpeedCurve;

	public AnimationCurve perlinNoiseShakeScaleCurve;

	public bool useFollowShake;

	public AnimationCurve followShake = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	public bool useSinFuncShake;

	public float startSamplePhase;

	public AnimationCurve sinFuncSampleSpeedCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve sinFuncShakeScaleCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
}
