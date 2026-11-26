using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AOSetting : FunctionSetting
{
	[Range(0f, 1f)]
	public float thickness = 0.9f;

	public bool useInteriorAO;

	[Range(16f, 64f)]
	public int pixelSize = 32;

	[Range(1f, 4f)]
	public float radius = 1f;

	[Range(1f, 4f)]
	public int sampleStepCount = 1;
}
