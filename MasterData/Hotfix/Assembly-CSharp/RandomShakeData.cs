using System;
using UnityEngine;

[Serializable]
public struct RandomShakeData
{
	public Vector3 frequency;

	public AnimationCurve frequencyAttenuation;

	public Vector3 amplitude;

	public Vector3 amplitudeRandom;

	public AnimationCurve amplitudeAttenuation;

	public AnimationCurve amplitudeXCurve;

	public AnimationCurve amplitudeYCurve;

	public AnimationCurve amplitudeZCurve;

	public Vector3 rotation;

	public Vector3 rotationRandom;

	public AnimationCurve rotationAttenuation;

	public AnimationCurve rotationXCurve;

	public AnimationCurve rotationYCurve;

	public AnimationCurve rotationZCurve;

	public float duration;
}
