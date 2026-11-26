using System;
using UnityEngine;
using UnityEngine.Rendering.Azur;

[Serializable]
public class AirWallParams
{
	public float maxSize = 12f;

	public float maxIntensity = 1f;

	public float spread = -5.8f;

	public float noiseScale = -4f;

	[SerializeField]
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve alphaAnim = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));

	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve sizeAnim = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	public void UpdateParams(Material mat, float t, Vector4[] points, int paramIDs)
	{
		if (!(mat == null))
		{
			float w = alphaAnim.Evaluate(t) * maxIntensity;
			float x = sizeAnim.Evaluate(t) * maxSize;
			Vector4 value = new Vector4(x, spread, noiseScale, w);
			mat.SetVector(paramIDs, value);
		}
	}
}
