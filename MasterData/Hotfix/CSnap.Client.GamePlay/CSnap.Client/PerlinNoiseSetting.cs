using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class PerlinNoiseSetting
{
	public bool usePerlinNoiseOnX;

	public float perlinNoiseSpeedMagnificationOnX = 1f;

	public float perlinNoiseMagnificationOnX = 1f;

	public bool usePerlinNoiseOnY;

	public float perlinNoiseSpeedMagnificationOnY = 1f;

	public float perlinNoiseMagnificationOnY = 1f;

	public bool usePerlinNoiseOnZ;

	public float perlinNoiseSpeedMagnificationOnZ = 1f;

	public float perlinNoiseMagnificationOnZ = 1f;

	public AnimationCurve perlinSampleSpeedCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve perlinNoiseShakeScaleCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
}
