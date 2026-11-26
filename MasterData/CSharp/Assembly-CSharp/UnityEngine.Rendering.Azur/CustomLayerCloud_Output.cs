using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CustomLayerCloud_Output
{
	public float alpha_0;

	public float alpha_1;

	public float alpha_2;

	[Header("Base")]
	[ColorUsage(false, true)]
	public Color lightColor;

	[ColorUsage(false, true)]
	public Color extinctionColor;

	[ColorUsage(false, true)]
	public Color tintColor;

	[Header("Fog Intensity")]
	public float fogIntensity_0;

	public float fogIntensity_1;

	public float fogIntensity_2;

	public float lightTransmitRange;

	public float lightTransmitIntensity;

	public void Mul(float mul)
	{
		alpha_0 *= mul;
		alpha_1 *= mul;
		alpha_2 *= mul;
		lightColor *= mul;
		extinctionColor *= mul;
		tintColor *= mul;
		fogIntensity_0 *= mul;
		fogIntensity_1 *= mul;
		fogIntensity_2 *= mul;
		lightTransmitRange *= mul;
		lightTransmitIntensity *= mul;
	}

	public void Mix(CustomLayerCloud_Output output, float weight)
	{
		alpha_0 += output.alpha_0 * weight;
		alpha_1 += output.alpha_1 * weight;
		alpha_2 += output.alpha_2 * weight;
		lightColor += output.lightColor * weight;
		extinctionColor += output.extinctionColor * weight;
		tintColor += output.tintColor * weight;
		fogIntensity_0 += output.fogIntensity_0 * weight;
		fogIntensity_1 += output.fogIntensity_1 * weight;
		fogIntensity_2 += output.fogIntensity_2 * weight;
		lightTransmitRange += output.lightTransmitRange * weight;
		lightTransmitIntensity += output.lightTransmitIntensity * weight;
	}
}
