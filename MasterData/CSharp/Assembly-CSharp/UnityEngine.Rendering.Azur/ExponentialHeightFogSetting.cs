using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ExponentialHeightFogSetting : FunctionSetting
{
	public bool useExponentialHeightFog = true;

	[Header("Mie Scattering")]
	public float anisoForward = 0.8f;

	public float anisoBackward = -0.5f;

	public float forwardIntensity = 1f;

	public float backwardIntensity = 0.5f;

	public float aniso2 = 0.3f;

	public float intensity2 = 0.2f;

	public bool useSimpleFog;

	public float simpleFogThreshold = 0.5f;

	public float simpleFogWidth = 0.2f;

	public bool multiScattering;
}
