using System;
using UnityEngine;

[Serializable]
public class EffectNoiseLevelConfig
{
	[Range(0f, 1f)]
	public float LevelSetting;

	public Color SilenceColor;

	public Color NoiseColor;

	public Color ShadowColor;

	public int NoiseBeginIndex;

	public int NoiseEndIndex;

	[Range(0f, 1f)]
	public float SignalIntensity;

	[Range(0f, 5f)]
	public float Speed = 0.8f;

	[Range(1f, 10f)]
	public float NoiseScale = 5f;

	[Range(0f, 1f)]
	public float AmplitudeGain = 0.5f;

	public AnimationCurve Curve = AnimationCurve.Constant(0f, 1f, 1f);

	[Range(0f, 2f)]
	public float ScaleY = 1f;

	[Range(0f, 0.5f)]
	public float MinscaleY = 0.1f;
}
