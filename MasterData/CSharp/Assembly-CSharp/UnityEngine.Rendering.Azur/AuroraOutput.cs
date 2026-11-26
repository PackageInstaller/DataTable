using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class AuroraOutput : FunctionOutput
{
	public float strength;

	public override void Mul(float mul)
	{
		strength *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		AuroraOutput auroraOutput = output as AuroraOutput;
		strength += auroraOutput.strength * weight;
	}
}
