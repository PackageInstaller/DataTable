using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class RainOutput : FunctionOutput
{
	[Range(0f, 1f)]
	public float strength;

	[Range(0f, 1f)]
	public float wetSurface;

	public Color color1;

	public Color color2;

	public override void Mul(float mul)
	{
		strength *= mul;
		wetSurface *= mul;
		color1 *= mul;
		color2 *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		RainOutput rainOutput = output as RainOutput;
		strength += rainOutput.strength * weight;
		wetSurface += rainOutput.wetSurface * weight;
		color1 += rainOutput.color1 * weight;
		color2 += rainOutput.color2 * weight;
	}
}
