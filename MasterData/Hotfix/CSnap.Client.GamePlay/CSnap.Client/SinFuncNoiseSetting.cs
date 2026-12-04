using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class SinFuncNoiseSetting
{
	public bool useSinFuncOnX;

	public float sinFuncSpeedMagnificationOnX = 1f;

	public float sinFuncMagnificationOnX = 1f;

	public float samplePhaseOnX;

	public bool useSinFuncOnY;

	public float sinFuncSpeedMagnificationOnY = 1f;

	public float sinFuncMagnificationOnY = 1f;

	public float samplePhaseOnY;

	public bool useSinFuncOnZ;

	public float sinFuncSpeedMagnificationOnZ = 1f;

	public float sinFuncMagnificationOnZ = 1f;

	public float samplePhaseOnZ;

	public AnimationCurve sinFuncSampleSpeedCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve sinFuncShakeScaleCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
}
