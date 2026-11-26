using System;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class MoonOutput : FunctionOutput
{
	[Header("Light Sources")]
	[ColorUsage(false, true)]
	public Color lightColor;

	[Range(0f, 8f)]
	public float lightIntensity;

	[Range(0f, 1f)]
	public float shadowIntensity;

	public float m_angle = 15f;

	public float m_verticalOffset = -0.3f;

	public float m_orbitOffset = 0.015f;

	public float m_inclination = 35f;

	[Header("Moon Disk")]
	[ColorUsage(true, true)]
	public Color moonColor;

	[Range(0f, 5f)]
	public float moonRadius;

	[Range(0f, 1f)]
	public float moonContrast;

	public float moonIntensity;

	[Header("Moon Atmos")]
	[ColorUsage(true, true)]
	public Color moonAtmosColor;

	[Range(0f, 5f)]
	public float moonAtmosSpread;

	[Range(0f, 5f)]
	public float moonAtmosIntensity;

	[Header("Light Shaft")]
	public Color thresholdColor;

	public Color shaftColor;

	public float shaftRadius;

	public float shaftIntensity;

	public float lightRadius;

	[Header("Night Light")]
	public float lightSwitch;

	private readonly int _MoonRadius = Shader.PropertyToID("_MoonRadius");

	private readonly int _MoonColor = Shader.PropertyToID("_MoonColor");

	private readonly int _MoonIntensity = Shader.PropertyToID("_MoonIntensity");

	private readonly int _MoonContrast = Shader.PropertyToID("_MoonContrast");

	private readonly int _MoonAtmosColor = Shader.PropertyToID("_MoonAtmosColor");

	private readonly int _MoonAtmosSpread = Shader.PropertyToID("_MoonAtmosSpread");

	private readonly int _MoonAtmosPower = Shader.PropertyToID("_MoonAtmosPower");

	public override void Mul(float mul)
	{
		lightColor *= mul;
		lightIntensity *= mul;
		shadowIntensity *= mul;
		m_angle *= mul;
		m_verticalOffset *= mul;
		m_orbitOffset *= mul;
		m_inclination *= mul;
		moonColor *= mul;
		moonRadius *= mul;
		moonIntensity *= mul;
		moonContrast *= mul;
		moonAtmosColor *= mul;
		moonAtmosSpread *= mul;
		moonAtmosIntensity *= mul;
		thresholdColor *= mul;
		shaftColor *= mul;
		shaftRadius *= mul;
		shaftIntensity *= mul;
		lightRadius *= mul;
		lightSwitch *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		MoonOutput moonOutput = output as MoonOutput;
		lightColor += moonOutput.lightColor * weight;
		lightIntensity += moonOutput.lightIntensity * weight;
		shadowIntensity += moonOutput.shadowIntensity * weight;
		m_angle += moonOutput.m_angle * weight;
		m_verticalOffset += moonOutput.m_verticalOffset * weight;
		m_orbitOffset += moonOutput.m_orbitOffset * weight;
		m_inclination += moonOutput.m_inclination * weight;
		moonColor += moonOutput.moonColor * weight;
		moonRadius += moonOutput.moonRadius * weight;
		moonIntensity += moonOutput.moonIntensity * weight;
		moonContrast += moonOutput.moonContrast * weight;
		moonAtmosColor += moonOutput.moonAtmosColor * weight;
		moonAtmosSpread += moonOutput.moonAtmosSpread * weight;
		moonAtmosIntensity += moonOutput.moonAtmosIntensity * weight;
		thresholdColor += moonOutput.thresholdColor * weight;
		shaftColor += moonOutput.shaftColor * weight;
		shaftRadius += moonOutput.shaftRadius * weight;
		shaftIntensity += moonOutput.shaftIntensity * weight;
		lightRadius += moonOutput.lightRadius * weight;
		lightSwitch += moonOutput.lightSwitch * weight;
	}

	public override void Update(GameObject controller, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		MoonSetting moonSetting = setting as MoonSetting;
		if (moonSetting.orbitParameterMode == EMoonOrbitParameterMode.WeatherCurve)
		{
			moonSetting.SetWeatherOrbitParameters(m_angle, m_verticalOffset, m_orbitOffset, m_inclination);
		}
		moonSetting.lightIntensity = lightIntensity;
		moonSetting.light.intensity = math.max(lightIntensity, 0.001f);
		moonSetting.light.color = lightColor;
		moonSetting.light.shadowStrength = shadowIntensity;
		Shader.SetGlobalFloat(_MoonRadius, moonRadius);
		Shader.SetGlobalColor(_MoonColor, moonColor.linear);
		Shader.SetGlobalFloat(_MoonIntensity, moonIntensity);
		Shader.SetGlobalFloat(_MoonContrast, moonContrast);
		Shader.SetGlobalColor(_MoonAtmosColor, moonAtmosColor.linear);
		Shader.SetGlobalFloat(_MoonAtmosSpread, moonAtmosSpread);
		Shader.SetGlobalFloat(_MoonAtmosPower, moonAtmosIntensity);
	}

	public void CopyFrom(MoonOutput moonOutput)
	{
		lightColor = moonOutput.lightColor;
		lightIntensity = moonOutput.lightIntensity;
		shadowIntensity = moonOutput.shadowIntensity;
		m_angle = moonOutput.m_angle;
		m_verticalOffset = moonOutput.m_verticalOffset;
		m_orbitOffset = moonOutput.m_orbitOffset;
		m_inclination = moonOutput.m_inclination;
		moonColor = moonOutput.moonColor;
		moonRadius = moonOutput.moonRadius;
		moonIntensity = moonOutput.moonIntensity;
		moonContrast = moonOutput.moonContrast;
		moonAtmosColor = moonOutput.moonAtmosColor;
		moonAtmosSpread = moonOutput.moonAtmosSpread;
		moonAtmosIntensity = moonOutput.moonAtmosIntensity;
		thresholdColor = moonOutput.thresholdColor;
		shaftColor = moonOutput.shaftColor;
		shaftRadius = moonOutput.shaftRadius;
		shaftIntensity = moonOutput.shaftIntensity;
		lightRadius = moonOutput.lightRadius;
		lightSwitch = moonOutput.lightSwitch;
	}
}
