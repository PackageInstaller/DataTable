using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudShadowOutput : FunctionOutput
{
	public float strength;

	public Color cloudShadowColor;

	private static int _CloudShadowStrength = Shader.PropertyToID("_CloudShadowStrength");

	private static int _CloudShadowColor = Shader.PropertyToID("_CloudShadowColor");

	public override void Mul(float mul)
	{
		strength *= mul;
		cloudShadowColor *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		if (output is CloudShadowOutput cloudShadowOutput)
		{
			strength += cloudShadowOutput.strength * weight;
			cloudShadowColor += cloudShadowOutput.cloudShadowColor * weight;
		}
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
	{
		Shader.SetGlobalFloat(_CloudShadowStrength, strength);
		Shader.SetGlobalColor(_CloudShadowColor, cloudShadowColor);
	}
}
