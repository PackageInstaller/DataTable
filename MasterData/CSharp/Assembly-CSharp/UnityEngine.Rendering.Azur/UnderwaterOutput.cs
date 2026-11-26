using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class UnderwaterOutput : FunctionOutput
{
	public float fogDistance;

	public float fogExpHeight;

	public float fogOffset;

	public float fogAbsorb;

	public float anisotropy;

	public float phaseW0;

	public float phaseW1;

	public float surfaceHeight;

	public float rayBrightParam;

	public float angleBrightParam;

	[ColorUsage(false, true)]
	public Color brightColor;

	[ColorUsage(false, true)]
	public Color darkColor;

	[ColorUsage(false, true)]
	public Color farColor;

	public override void Mul(float mul)
	{
		fogDistance *= mul;
		fogExpHeight *= mul;
		fogOffset *= mul;
		fogAbsorb *= mul;
		anisotropy *= mul;
		phaseW0 *= mul;
		phaseW1 *= mul;
		surfaceHeight *= mul;
		rayBrightParam *= mul;
		angleBrightParam *= mul;
		brightColor *= mul;
		darkColor *= mul;
		farColor *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		UnderwaterOutput underwaterOutput = output as UnderwaterOutput;
		fogDistance += underwaterOutput.fogDistance * weight;
		fogExpHeight += underwaterOutput.fogExpHeight * weight;
		fogOffset += underwaterOutput.fogOffset * weight;
		fogAbsorb += underwaterOutput.fogAbsorb * weight;
		anisotropy += underwaterOutput.anisotropy * weight;
		phaseW0 += underwaterOutput.phaseW0 * weight;
		phaseW1 += underwaterOutput.phaseW1 * weight;
		surfaceHeight += underwaterOutput.surfaceHeight * weight;
		rayBrightParam += underwaterOutput.rayBrightParam * weight;
		angleBrightParam += underwaterOutput.angleBrightParam * weight;
		brightColor += underwaterOutput.brightColor * weight;
		darkColor += underwaterOutput.darkColor * weight;
		farColor += underwaterOutput.farColor * weight;
	}
}
