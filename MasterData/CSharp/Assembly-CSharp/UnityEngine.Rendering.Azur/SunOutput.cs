using System;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SunOutput : FunctionOutput
{
	[Header("Light Source")]
	public ELightScrMode SourceMode;

	[ColorUsage(false, true)]
	public Color lightColor;

	[Range(0f, 8f)]
	public float lightIntensity;

	[Range(0f, 1f)]
	public float shadowIntensity;

	public float m_angle = 90f;

	public float m_verticalOffset;

	public float m_extendDawnAndDust = 4f;

	public float m_inclination;

	[Header("Sun Disk")]
	public float sunIntensity = 100f;

	public float sunDiskScale = 20f;

	public float sunDiskIntensity = 3f;

	public float sunDiskOpacity = 1f;

	public Color sunDiskColor;

	[Header("Sun Halo")]
	public float sunHaloIntensity;

	public float sunHaloScale;

	public Color sunHaloColor = Color.white;

	[Header("Light Shaft")]
	public Color thresholdColor;

	public Color shaftColor;

	public float shaftRadius;

	public float shaftIntensity;

	public float lightRadius;

	[Header("Lens Effect")]
	public float lensFlareIntensity;

	[Header("Flare (Post Process)")]
	public FlareMode flareMode;

	[Range(-1f, 1f)]
	public float lightDirX;

	[Range(-1f, 1f)]
	public float lightDirY = -0.67f;

	[Range(-1f, 1f)]
	public float lightDirZ = -0.74f;

	[Range(0f, 1f)]
	public float flareIntensity;

	[ColorUsage(false, true)]
	public Color flareColor = Color.white;

	[Range(0f, 1f)]
	public float flareThreshold = 0.2f;

	[Range(0f, 1f)]
	public float flareRemapMin;

	[Range(0f, 1f)]
	public float flareRemapMax = 1f;

	[Range(0f, 1f)]
	public float flareShadowIntensity;

	public Color flareShadowColor = Color.gray;

	[Range(0f, 1f)]
	public float flareShadowThreshold = 0.5f;

	[Range(0f, 1f)]
	public float flareShadowRemapMin;

	[Range(0f, 1f)]
	public float flareShadowRemapMax = 1f;

	private readonly int _SunIntensity = Shader.PropertyToID("_SunIntensity");

	private readonly int _SunDiskSize = Shader.PropertyToID("_SunDiskSize");

	private readonly int _SunDiskIntensity = Shader.PropertyToID("_SunDiskIntensity");

	private readonly int _SunDiskOpacity = Shader.PropertyToID("_SunDiskOpacity");

	private readonly int _SunDiskColor = Shader.PropertyToID("_SunDiskColor");

	private readonly int _SunHaloColor = Shader.PropertyToID("_SunHaloColor");

	private readonly int _SunHaloIntensity = Shader.PropertyToID("_SunHaloIntensity");

	private readonly int _SunHaloSize = Shader.PropertyToID("_SunHaloSize");

	public override void Mul(float mul)
	{
		lightColor *= mul;
		lightIntensity *= mul;
		shadowIntensity *= mul;
		m_angle *= mul;
		m_verticalOffset *= mul;
		m_extendDawnAndDust *= mul;
		m_inclination *= mul;
		sunIntensity *= mul;
		sunDiskScale *= mul;
		sunDiskIntensity *= mul;
		sunDiskOpacity *= mul;
		sunDiskColor *= mul;
		sunHaloIntensity *= mul;
		sunHaloScale *= mul;
		sunHaloColor *= mul;
		thresholdColor *= mul;
		shaftColor *= mul;
		shaftRadius *= mul;
		shaftIntensity *= mul;
		lightRadius *= mul;
		lensFlareIntensity *= mul;
		flareIntensity *= mul;
		flareColor *= mul;
		flareThreshold *= mul;
		flareRemapMin *= mul;
		flareRemapMax *= mul;
		flareShadowIntensity *= mul;
		flareShadowColor *= mul;
		flareShadowThreshold *= mul;
		flareShadowRemapMin *= mul;
		flareShadowRemapMax *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		SunOutput sunOutput = output as SunOutput;
		SourceMode = sunOutput.SourceMode;
		flareMode = sunOutput.flareMode;
		lightDirX = sunOutput.lightDirX;
		lightDirY = sunOutput.lightDirY;
		lightDirZ = sunOutput.lightDirZ;
		lightColor += sunOutput.lightColor * weight;
		lightIntensity += sunOutput.lightIntensity * weight;
		shadowIntensity += sunOutput.shadowIntensity * weight;
		m_angle += sunOutput.m_angle * weight;
		m_verticalOffset += sunOutput.m_verticalOffset * weight;
		m_extendDawnAndDust += sunOutput.m_extendDawnAndDust * weight;
		m_inclination += sunOutput.m_inclination * weight;
		sunIntensity += sunOutput.sunIntensity * weight;
		sunDiskScale += sunOutput.sunDiskScale * weight;
		sunDiskIntensity += sunOutput.sunDiskIntensity * weight;
		sunDiskOpacity += sunOutput.sunDiskOpacity * weight;
		sunDiskColor += sunOutput.sunDiskColor * weight;
		sunHaloIntensity += sunOutput.sunHaloIntensity * weight;
		sunHaloScale += sunOutput.sunHaloScale * weight;
		sunHaloColor += sunOutput.sunHaloColor * weight;
		thresholdColor += sunOutput.thresholdColor * weight;
		shaftColor += sunOutput.shaftColor * weight;
		shaftRadius += sunOutput.shaftRadius * weight;
		shaftIntensity += sunOutput.shaftIntensity * weight;
		lightRadius += sunOutput.lightRadius * weight;
		lensFlareIntensity += sunOutput.lensFlareIntensity * weight;
		flareIntensity += sunOutput.flareIntensity * weight;
		flareColor += sunOutput.flareColor * weight;
		flareThreshold += sunOutput.flareThreshold * weight;
		flareRemapMin += sunOutput.flareRemapMin * weight;
		flareRemapMax += sunOutput.flareRemapMax * weight;
		flareShadowIntensity += sunOutput.flareShadowIntensity * weight;
		flareShadowColor += sunOutput.flareShadowColor * weight;
		flareShadowThreshold += sunOutput.flareShadowThreshold * weight;
		flareShadowRemapMin += sunOutput.flareShadowRemapMin * weight;
		flareShadowRemapMax += sunOutput.flareShadowRemapMax * weight;
	}

	public void CopyFrom(SunOutput sunOutput)
	{
		lightColor = sunOutput.lightColor;
		lightIntensity = sunOutput.lightIntensity;
		shadowIntensity = sunOutput.shadowIntensity;
		m_angle = sunOutput.m_angle;
		m_verticalOffset = sunOutput.m_verticalOffset;
		m_extendDawnAndDust = sunOutput.m_extendDawnAndDust;
		m_inclination = sunOutput.m_inclination;
		sunIntensity = sunOutput.sunIntensity;
		sunDiskScale = sunOutput.sunDiskScale;
		sunDiskIntensity = sunOutput.sunDiskIntensity;
		sunDiskOpacity = sunOutput.sunDiskOpacity;
		sunDiskColor = sunOutput.sunDiskColor;
		sunHaloIntensity = sunOutput.sunHaloIntensity;
		sunHaloScale = sunOutput.sunHaloScale;
		sunHaloColor = sunOutput.sunHaloColor;
		thresholdColor = sunOutput.thresholdColor;
		shaftColor = sunOutput.shaftColor;
		shaftRadius = sunOutput.shaftRadius;
		shaftIntensity = sunOutput.shaftIntensity;
		lightRadius = sunOutput.lightRadius;
		lensFlareIntensity = sunOutput.lensFlareIntensity;
		flareMode = sunOutput.flareMode;
		lightDirX = sunOutput.lightDirX;
		lightDirY = sunOutput.lightDirY;
		lightDirZ = sunOutput.lightDirZ;
		flareIntensity = sunOutput.flareIntensity;
		flareColor = sunOutput.flareColor;
		flareThreshold = sunOutput.flareThreshold;
		flareRemapMin = sunOutput.flareRemapMin;
		flareRemapMax = sunOutput.flareRemapMax;
		flareShadowIntensity = sunOutput.flareShadowIntensity;
		flareShadowColor = sunOutput.flareShadowColor;
		flareShadowThreshold = sunOutput.flareShadowThreshold;
		flareShadowRemapMin = sunOutput.flareShadowRemapMin;
		flareShadowRemapMax = sunOutput.flareShadowRemapMax;
	}

	private float Remap(float x, float inmin, float inmax, float outmin, float outmax)
	{
		return (x - inmin) / (inmax - inmin) * (outmax - outmin) + outmin;
	}

	public override void Update(GameObject controller, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		SunSetting sunSetting = setting as SunSetting;
		sunSetting.SourceMode = SourceMode;
		if (sunSetting.orbitParameterMode == ESunOrbitParameterMode.WeatherCurve)
		{
			sunSetting.SetWeatherOrbitParameters(m_angle, m_verticalOffset, m_extendDawnAndDust, m_inclination);
		}
		sunSetting.sunLensFlare.intensity = lensFlareIntensity;
		sunSetting.lightIntensity = lightIntensity;
		sunSetting.light.intensity = math.max(lightIntensity, 0.001f);
		sunSetting.light.color = lightColor;
		sunSetting.light.shadowStrength = shadowIntensity;
		Shader.SetGlobalFloat(_SunIntensity, sunIntensity);
		Shader.SetGlobalFloat(_SunDiskSize, Remap(sunDiskScale, 0f, 200f, 400f, 1f));
		Shader.SetGlobalFloat(_SunDiskIntensity, sunDiskIntensity);
		Shader.SetGlobalFloat(_SunDiskOpacity, sunDiskOpacity);
		Shader.SetGlobalColor(_SunDiskColor, sunDiskColor);
		Shader.SetGlobalColor(_SunHaloColor, sunHaloColor);
		Shader.SetGlobalFloat(_SunHaloIntensity, sunHaloIntensity);
		Shader.SetGlobalFloat(_SunHaloSize, Mathf.Max(1f, sunHaloScale));
	}
}
