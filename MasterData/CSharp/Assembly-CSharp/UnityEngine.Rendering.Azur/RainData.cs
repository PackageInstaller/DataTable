using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class RainData : ScriptableObject
{
	public ComputeShader shaderCompute;

	public Material rainMaterial;

	public Texture2DArray ripple;

	public Texture blendNoise;

	public Texture topdownDepth;
}
