using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ThunderOutput : FunctionOutput
{
	[Range(0f, 1f)]
	public float probability;

	[Range(0f, 1f)]
	public float lightIntensity;

	public override void Mul(float mul)
	{
		probability *= mul;
		lightIntensity *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		ThunderOutput thunderOutput = output as ThunderOutput;
		probability += thunderOutput.probability * weight;
		lightIntensity += thunderOutput.lightIntensity * weight;
	}

	public override void Update(GameObject controller, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		ThunderSetting thunderSetting = setting as ThunderSetting;
		thunderSetting.thunderHub.probability = probability;
		thunderSetting.thunderHub.lightIntensity = thunderSetting.lightIntensity * lightIntensity;
	}
}
