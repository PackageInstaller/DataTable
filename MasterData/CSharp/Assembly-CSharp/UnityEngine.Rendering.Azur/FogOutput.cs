using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FogOutput : FunctionOutput
{
	[NonSerialized]
	public bool runtimeActive = true;

	public float distance;

	public float distance2;

	public float baseHeight;

	public float expHeight;

	public float heightColorBaseOffset;

	public float heightColorExpOffset;

	public Color fogColorFar;

	public Color fogColorNear;

	public Color fogHeightColorFar;

	public Color fogHeightColorNear;

	[ColorUsage(false, true)]
	public Color sunColor;

	public float sunFogIntensity;

	public float startDistance;

	public float skyboxFogHeightFactor;

	public override void Mul(float mul)
	{
		distance *= mul;
		distance2 *= mul;
		baseHeight *= mul;
		expHeight *= mul;
		heightColorBaseOffset *= mul;
		heightColorExpOffset *= mul;
		fogColorFar *= mul;
		fogColorNear *= mul;
		fogHeightColorFar *= mul;
		fogHeightColorNear *= mul;
		sunColor *= mul;
		sunFogIntensity *= mul;
		startDistance *= mul;
		skyboxFogHeightFactor *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		FogOutput fogOutput = output as FogOutput;
		distance += fogOutput.distance * weight;
		distance2 += fogOutput.distance2 * weight;
		baseHeight += fogOutput.baseHeight * weight;
		expHeight += fogOutput.expHeight * weight;
		heightColorBaseOffset += fogOutput.heightColorBaseOffset * weight;
		heightColorExpOffset += fogOutput.heightColorExpOffset * weight;
		fogColorFar += fogOutput.fogColorFar * weight;
		fogColorNear += fogOutput.fogColorNear * weight;
		fogHeightColorFar += fogOutput.fogHeightColorFar * weight;
		fogHeightColorNear += fogOutput.fogHeightColorNear * weight;
		sunColor += fogOutput.sunColor * weight;
		sunFogIntensity += fogOutput.sunFogIntensity * weight;
		startDistance += fogOutput.startDistance * weight;
		skyboxFogHeightFactor += fogOutput.skyboxFogHeightFactor * weight;
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
	{
		runtimeActive = !isNull;
	}

	public void CopyFrom(FogOutput fogOutput)
	{
		distance = fogOutput.distance;
		distance2 = fogOutput.distance2;
		baseHeight = fogOutput.baseHeight;
		expHeight = fogOutput.expHeight;
		heightColorBaseOffset = fogOutput.heightColorBaseOffset;
		heightColorExpOffset = fogOutput.heightColorExpOffset;
		fogColorFar = fogOutput.fogColorFar;
		fogColorNear = fogOutput.fogColorNear;
		fogHeightColorFar = fogOutput.fogHeightColorFar;
		fogHeightColorNear = fogOutput.fogHeightColorNear;
		sunColor = fogOutput.sunColor;
		sunFogIntensity = fogOutput.sunFogIntensity;
		startDistance = fogOutput.startDistance;
		skyboxFogHeightFactor = fogOutput.skyboxFogHeightFactor;
	}
}
