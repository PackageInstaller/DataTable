using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class Sun2MoonOutput : FunctionOutput
{
	[ColorUsage(false, true)]
	public Color lightColor;

	public float lightIntensity;

	public float shadowIntensity;

	public float dirLerp;

	public override void Mul(float mul)
	{
		lightColor *= mul;
		lightIntensity *= mul;
		dirLerp *= mul;
		shadowIntensity *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		Sun2MoonOutput sun2MoonOutput = output as Sun2MoonOutput;
		lightColor += sun2MoonOutput.lightColor * weight;
		lightIntensity += sun2MoonOutput.lightIntensity * weight;
		shadowIntensity += sun2MoonOutput.shadowIntensity * weight;
		dirLerp += sun2MoonOutput.dirLerp * weight;
	}

	public override void Update(GameObject controller, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		Sun2MoonSetting obj = setting as Sun2MoonSetting;
		obj.light.color = lightColor;
		obj.lightIntensity = lightIntensity;
		obj.shadowIntensity = shadowIntensity;
		obj.dirLerp = dirLerp;
		obj.ApplyOutput(time);
	}

	public void CopyFrom(Sun2MoonOutput sun2MoonOutput)
	{
		lightColor = sun2MoonOutput.lightColor;
		lightIntensity = sun2MoonOutput.lightIntensity;
		dirLerp = sun2MoonOutput.dirLerp;
		shadowIntensity = sun2MoonOutput.shadowIntensity;
	}
}
