using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ExponentialHeightFogOutput : FunctionOutput
{
	[NonSerialized]
	public bool runtimeActive = true;

	public float fogDensity;

	public float mobileFogRatio;

	public float fogHeightFalloff;

	public float fogHeight;

	public float secondFogDensity;

	public float secondFogHeightFalloff;

	public float secondFogHeightOffset;

	public float thirdFogDensity;

	public float thirdFogHeightFalloff;

	public float thirdFogHeightOffset;

	public Color thirdFogColor;

	public Color thirdHeightFogColor;

	public float thirdHeightColorBase;

	public float thirdHeightColorRange;

	public float thirdBlendCenter;

	public float thirdBlendRadius;

	public Color fogInscatteringColor;

	[ColorUsage(false, true)]
	public Color mieSunColor;

	public float mieSunFogIntensity;

	public float mieSimpleIntensity;

	public Color fogColor2;

	public Color heightFogColor;

	public Color heightFogColor2;

	public float heightColorBase;

	public float heightColorRange;

	public float enableHeightColorBlend;

	public float colorBlendCenter;

	public float colorBlendRadius;

	public float startDistance;

	public float rangeWidth;

	public float fogCutoffDistance;

	public float fogMaxOpacity;

	public float mieSkyBoxHeight;

	public float mieSkyBoxDistance;

	public float fogLayerTransitionHeight;

	public float fogLayerTransitionWidth;

	public float highFogDensity0;

	public float highFogHeightFalloff0;

	public float highFogDensity1;

	public float highFogHeightFalloff1;

	public float highFogDensity2;

	public float highFogHeightFalloff2;

	public override void Mul(float mul)
	{
		fogDensity *= mul;
		mobileFogRatio *= mul;
		fogHeightFalloff *= mul;
		fogHeight *= mul;
		secondFogDensity *= mul;
		secondFogHeightFalloff *= mul;
		secondFogHeightOffset *= mul;
		thirdFogDensity *= mul;
		thirdFogHeightFalloff *= mul;
		thirdFogHeightOffset *= mul;
		thirdFogColor *= mul;
		thirdHeightFogColor *= mul;
		thirdHeightColorBase *= mul;
		thirdHeightColorRange *= mul;
		thirdBlendCenter *= mul;
		thirdBlendRadius *= mul;
		fogInscatteringColor *= mul;
		mieSunColor *= mul;
		mieSunFogIntensity *= mul;
		mieSimpleIntensity *= mul;
		fogColor2 *= mul;
		heightFogColor *= mul;
		heightFogColor2 *= mul;
		heightColorBase *= mul;
		heightColorRange *= mul;
		enableHeightColorBlend *= mul;
		colorBlendCenter *= mul;
		colorBlendRadius *= mul;
		startDistance *= mul;
		rangeWidth *= mul;
		fogCutoffDistance *= mul;
		fogMaxOpacity *= mul;
		mieSkyBoxHeight *= mul;
		mieSkyBoxDistance *= mul;
		fogLayerTransitionHeight *= mul;
		fogLayerTransitionWidth *= mul;
		highFogDensity0 *= mul;
		highFogHeightFalloff0 *= mul;
		highFogDensity1 *= mul;
		highFogHeightFalloff1 *= mul;
		highFogDensity2 *= mul;
		highFogHeightFalloff2 *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		ExponentialHeightFogOutput exponentialHeightFogOutput = output as ExponentialHeightFogOutput;
		fogDensity += exponentialHeightFogOutput.fogDensity * weight;
		mobileFogRatio += exponentialHeightFogOutput.mobileFogRatio * weight;
		fogHeightFalloff += exponentialHeightFogOutput.fogHeightFalloff * weight;
		fogHeight += exponentialHeightFogOutput.fogHeight * weight;
		secondFogDensity += exponentialHeightFogOutput.secondFogDensity * weight;
		secondFogHeightFalloff += exponentialHeightFogOutput.secondFogHeightFalloff * weight;
		secondFogHeightOffset += exponentialHeightFogOutput.secondFogHeightOffset * weight;
		thirdFogDensity += exponentialHeightFogOutput.thirdFogDensity * weight;
		thirdFogHeightFalloff += exponentialHeightFogOutput.thirdFogHeightFalloff * weight;
		thirdFogHeightOffset += exponentialHeightFogOutput.thirdFogHeightOffset * weight;
		thirdFogColor += exponentialHeightFogOutput.thirdFogColor * weight;
		thirdHeightFogColor += exponentialHeightFogOutput.thirdHeightFogColor * weight;
		thirdHeightColorBase += exponentialHeightFogOutput.thirdHeightColorBase * weight;
		thirdHeightColorRange += exponentialHeightFogOutput.thirdHeightColorRange * weight;
		thirdBlendCenter += exponentialHeightFogOutput.thirdBlendCenter * weight;
		thirdBlendRadius += exponentialHeightFogOutput.thirdBlendRadius * weight;
		fogInscatteringColor += exponentialHeightFogOutput.fogInscatteringColor * weight;
		mieSunColor += exponentialHeightFogOutput.mieSunColor * weight;
		mieSunFogIntensity += exponentialHeightFogOutput.mieSunFogIntensity * weight;
		mieSimpleIntensity += exponentialHeightFogOutput.mieSimpleIntensity * weight;
		fogColor2 += exponentialHeightFogOutput.fogColor2 * weight;
		heightFogColor += exponentialHeightFogOutput.heightFogColor * weight;
		heightFogColor2 += exponentialHeightFogOutput.heightFogColor2 * weight;
		heightColorBase += exponentialHeightFogOutput.heightColorBase * weight;
		heightColorRange += exponentialHeightFogOutput.heightColorRange * weight;
		enableHeightColorBlend += exponentialHeightFogOutput.enableHeightColorBlend * weight;
		colorBlendCenter += exponentialHeightFogOutput.colorBlendCenter * weight;
		colorBlendRadius += exponentialHeightFogOutput.colorBlendRadius * weight;
		startDistance += exponentialHeightFogOutput.startDistance * weight;
		rangeWidth += exponentialHeightFogOutput.rangeWidth * weight;
		fogCutoffDistance += exponentialHeightFogOutput.fogCutoffDistance * weight;
		fogMaxOpacity += exponentialHeightFogOutput.fogMaxOpacity * weight;
		mieSkyBoxHeight += exponentialHeightFogOutput.mieSkyBoxHeight * weight;
		mieSkyBoxDistance += exponentialHeightFogOutput.mieSkyBoxDistance * weight;
		fogLayerTransitionHeight += exponentialHeightFogOutput.fogLayerTransitionHeight * weight;
		fogLayerTransitionWidth += exponentialHeightFogOutput.fogLayerTransitionWidth * weight;
		highFogDensity0 += exponentialHeightFogOutput.highFogDensity0 * weight;
		highFogHeightFalloff0 += exponentialHeightFogOutput.highFogHeightFalloff0 * weight;
		highFogDensity1 += exponentialHeightFogOutput.highFogDensity1 * weight;
		highFogHeightFalloff1 += exponentialHeightFogOutput.highFogHeightFalloff1 * weight;
		highFogDensity2 += exponentialHeightFogOutput.highFogDensity2 * weight;
		highFogHeightFalloff2 += exponentialHeightFogOutput.highFogHeightFalloff2 * weight;
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
	{
		runtimeActive = !isNull;
	}
}
