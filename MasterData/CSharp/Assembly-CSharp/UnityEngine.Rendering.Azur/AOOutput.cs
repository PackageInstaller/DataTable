using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AOOutput : FunctionOutput
{
	public float sceneStrength;

	public float plantStrength;

	public Color color;

	public float hue;

	public float saturation;

	public float value;

	public float highQualityRadius;

	public override void Mul(float mul)
	{
		sceneStrength *= mul;
		plantStrength *= mul;
		color *= mul;
		hue *= mul;
		saturation *= mul;
		value *= mul;
		highQualityRadius *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		AOOutput aOOutput = output as AOOutput;
		sceneStrength += aOOutput.sceneStrength * weight;
		plantStrength += aOOutput.plantStrength * weight;
		color += aOOutput.color * weight;
		hue += aOOutput.hue * weight;
		saturation += aOOutput.saturation * weight;
		value += aOOutput.value * weight;
		highQualityRadius += aOOutput.highQualityRadius * weight;
	}
}
