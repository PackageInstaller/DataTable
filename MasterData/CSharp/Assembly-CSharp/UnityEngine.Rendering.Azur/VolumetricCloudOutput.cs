using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class VolumetricCloudOutput : FunctionOutput
{
	public float cloudCoverage;

	public float shadowCoeff;

	public float lightMultiplier;

	public Color ambientColor;

	public float cloudHeight;

	public float cloudThickness;

	public override void Mul(float mul)
	{
		cloudCoverage *= mul;
		shadowCoeff *= mul;
		lightMultiplier *= mul;
		ambientColor *= mul;
		cloudHeight *= mul;
		cloudThickness *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		VolumetricCloudOutput volumetricCloudOutput = output as VolumetricCloudOutput;
		cloudCoverage += volumetricCloudOutput.cloudCoverage * weight;
		shadowCoeff += volumetricCloudOutput.shadowCoeff * weight;
		lightMultiplier += volumetricCloudOutput.lightMultiplier * weight;
		ambientColor += volumetricCloudOutput.ambientColor * weight;
		cloudHeight += volumetricCloudOutput.cloudHeight * weight;
		cloudThickness += volumetricCloudOutput.cloudThickness * weight;
	}
}
