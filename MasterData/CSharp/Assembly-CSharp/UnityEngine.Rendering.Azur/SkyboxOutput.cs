using System;
using UnityEngine.Rendering.Azur.Internal;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxOutput : FunctionOutput
{
	private static readonly int HorizonTint = Shader.PropertyToID("_HorizonTint");

	private static readonly int ZenithTint = Shader.PropertyToID("_ZenithTint");

	private static readonly int TwoColorPosition = Shader.PropertyToID("_TwoColorPosition");

	private static readonly int TwoColorTransition = Shader.PropertyToID("_TwoColorTransition");

	private static readonly int ScatteringColor = Shader.PropertyToID("_ScatteringColor");

	private static readonly int ScatteringPower = Shader.PropertyToID("_ScatteringPower");

	private static readonly int HorizonPower = Shader.PropertyToID("_HorizonPower");

	private static readonly int SkyLuminance = Shader.PropertyToID("_SkyLuminance");

	private static readonly int SkyColorPower = Shader.PropertyToID("_SkyColorPower");

	private static readonly int Br = Shader.PropertyToID("_Br");

	private static readonly int Bm = Shader.PropertyToID("_Bm");

	private static readonly int MieG = Shader.PropertyToID("_mieG");

	[Header("Scattering")]
	[Space(4f)]
	[Tooltip("Intensity gradient for atmospheric scattering. Influence atmospheric scattering based on current sun altitude.")]
	public float scattering;

	[Tooltip("Color gradient for atmospheric scattering. Influence atmospheric scattering based on current sun altitude.")]
	public Color scatteringColor;

	[Tooltip("Add extraColor to horizon, make sun scattering shape more drama in horizon")]
	public float horizonPower;

	[Header("Color Corrections")]
	[Tooltip("Higher values = brighter sky.")]
	public float skyLuminence;

	[Tooltip("Higher values = stronger colors applied BEFORE clouds rendered!")]
	public float skyColorPower;

	[Header("Lighting Enviroment")]
	public AmbientMode evLightingMode;

	[ColorUsage(false, true)]
	public Color skyColor;

	[ColorUsage(false, true)]
	public Color equatorColor;

	[ColorUsage(false, true)]
	public Color groundColor;

	[ColorUsage(false, true)]
	public Color mobileSkyColor;

	[ColorUsage(false, true)]
	public Color mobileEquatorColor;

	[ColorUsage(false, true)]
	public Color mobileGroundColor;

	[Tooltip("Scene Lighting Enviroment Skybox intensity multipiler")]
	[Range(0f, 8f)]
	[ColorUsage(false, true)]
	public Color horizonTint;

	[ColorUsage(false, true)]
	public Color zenithTint;

	public float position;

	public float transition;

	public const float pi = MathF.PI;

	private Vector3 K = new Vector3(686f, 678f, 666f);

	private const float n = 1.0003f;

	private const float N = 2.545E+25f;

	private const float pn = 0.035f;

	private int _HorizonOffset { get; } = Shader.PropertyToID("_HorizonOffset");

	private int _Br { get; } = Shader.PropertyToID("_Br");

	private int _Bm { get; } = Shader.PropertyToID("_Bm");

	private int _mieG { get; } = Shader.PropertyToID("_mieG");

	public override void Mul(float mul)
	{
		scattering *= mul;
		scatteringColor *= mul;
		horizonPower *= mul;
		skyLuminence *= mul;
		skyColorPower *= mul;
		skyColor *= mul;
		equatorColor *= mul;
		groundColor *= mul;
		mobileSkyColor *= mul;
		mobileEquatorColor *= mul;
		mobileGroundColor *= mul;
		horizonTint *= mul;
		zenithTint *= mul;
		position *= mul;
		transition *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		SkyboxOutput skyboxOutput = output as SkyboxOutput;
		scattering += skyboxOutput.scattering * weight;
		scatteringColor += skyboxOutput.scatteringColor * weight;
		horizonPower += skyboxOutput.horizonPower * weight;
		skyLuminence += skyboxOutput.skyLuminence * weight;
		skyColorPower += skyboxOutput.skyColorPower * weight;
		skyColor += skyboxOutput.skyColor * weight;
		equatorColor += skyboxOutput.equatorColor * weight;
		groundColor += skyboxOutput.groundColor * weight;
		mobileSkyColor += skyboxOutput.mobileSkyColor * weight;
		mobileEquatorColor += skyboxOutput.mobileEquatorColor * weight;
		mobileGroundColor += skyboxOutput.mobileGroundColor * weight;
		horizonTint += skyboxOutput.horizonTint * weight;
		zenithTint += skyboxOutput.zenithTint * weight;
		position += skyboxOutput.position * weight;
		transition += skyboxOutput.transition * weight;
		if ((double)weight >= 0.5)
		{
			evLightingMode = skyboxOutput.evLightingMode;
		}
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		SkyboxSetting skyboxSetting = setting as SkyboxSetting;
		if (skyboxSetting.skyboxMaterialInstance == null)
		{
			return;
		}
		Material skyboxMaterialInstance = skyboxSetting.skyboxMaterialInstance;
		if (skyboxSetting.twoColorMode)
		{
			skyboxMaterialInstance.EnableKeyword("_TWO_COLOR_MODE");
			skyboxMaterialInstance.SetVector(HorizonTint, horizonTint);
			skyboxMaterialInstance.SetVector(ZenithTint, zenithTint);
			skyboxMaterialInstance.SetFloat(TwoColorPosition, position);
			skyboxMaterialInstance.SetFloat(TwoColorTransition, transition);
		}
		else
		{
			skyboxMaterialInstance.DisableKeyword("_TWO_COLOR_MODE");
		}
		skyboxMaterialInstance.SetColor(ScatteringColor, scatteringColor);
		skyboxMaterialInstance.SetFloat(ScatteringPower, scattering);
		skyboxMaterialInstance.SetFloat(HorizonPower, horizonPower);
		skyboxMaterialInstance.SetFloat(SkyLuminance, skyLuminence);
		skyboxMaterialInstance.SetFloat(SkyColorPower, skyColorPower);
		RenderSettings.ambientMode = evLightingMode;
		if (skyboxSetting.useSkyboxGI)
		{
			if (evLightingMode == AmbientMode.Flat)
			{
				SkyLightData.AmbientSkyColor = skyColor;
				SkyLightData.AmbientGroundColor = skyColor;
				SkyLightData.AmbientEquatorColor = skyColor;
				SkyLightData.MobileAmbientSkyColor = mobileSkyColor;
				SkyLightData.MobileAmbientGroundColor = mobileSkyColor;
				SkyLightData.MobileAmbientEquatorColor = mobileSkyColor;
			}
			else
			{
				SkyLightData.AmbientSkyColor = skyColor;
				SkyLightData.AmbientGroundColor = groundColor;
				SkyLightData.AmbientEquatorColor = equatorColor;
				SkyLightData.MobileAmbientSkyColor = mobileSkyColor;
				SkyLightData.MobileAmbientGroundColor = mobileGroundColor;
				SkyLightData.MobileAmbientEquatorColor = mobileEquatorColor;
			}
		}
		else
		{
			SkyLightData.AmbientSkyColor = Color.black;
			SkyLightData.AmbientGroundColor = Color.black;
			SkyLightData.AmbientEquatorColor = Color.black;
			SkyLightData.MobileAmbientSkyColor = Color.black;
			SkyLightData.MobileAmbientGroundColor = Color.black;
			SkyLightData.MobileAmbientEquatorColor = Color.black;
		}
		Vector3 vector = BetaMie(skyboxSetting.turbidity, skyboxSetting.waveLength) * skyboxSetting.mie;
		Vector3 vector2 = BetaRay(skyboxSetting.waveLength) * skyboxSetting.rayleigh;
		Vector3 mieG = GetMieG(skyboxSetting.g);
		skyboxSetting.sunFlareColor = new Color(vector.x, vector.y, vector.z);
		skyboxSetting.skyBaseColor = new Color(vector2.x, vector2.y, vector2.z);
		skyboxSetting.sunScatterColor = new Color(mieG.x, mieG.y, mieG.z);
		skyboxMaterialInstance.SetFloat(_HorizonOffset, skyboxSetting.horizonOffset);
		skyboxMaterialInstance.SetVector(Br, vector2);
		skyboxMaterialInstance.SetVector(Bm, vector);
		skyboxMaterialInstance.SetVector(MieG, mieG);
		if (skyboxSetting.showSunDisk)
		{
			skyboxMaterialInstance.DisableKeyword("_HIDE_SUN");
		}
		else
		{
			skyboxMaterialInstance.EnableKeyword("_HIDE_SUN");
		}
	}

	public Vector3 BetaMie(float turbidity, Vector3 waveLength)
	{
		float num = 0.2f * turbidity * 10f;
		Vector3 result = default;
		result.x = 434f * num * MathF.PI * Mathf.Pow(MathF.PI * 2f / waveLength.x, 2f) * K.x;
		result.y = 434f * num * MathF.PI * Mathf.Pow(MathF.PI * 2f / waveLength.y, 2f) * K.y;
		result.z = 434f * num * MathF.PI * Mathf.Pow(MathF.PI * 2f / waveLength.z, 2f) * K.z;
		result.x = Mathf.Pow(result.x, -1f);
		result.y = Mathf.Pow(result.y, -1f);
		result.z = Mathf.Pow(result.z, -1f);
		return result;
	}

	public Vector3 BetaRay(Vector3 waveLength)
	{
		Vector3 vector = waveLength * 1E-09f;
		Vector3 result = default;
		result.x = 8f * Mathf.Pow(MathF.PI, 3f) * Mathf.Pow(Mathf.Pow(1.0003f, 2f) - 1f, 2f) * 6.105f / (7.635E+25f * Mathf.Pow(vector.x, 4f) * 5.755f) * 2000f;
		result.y = 8f * Mathf.Pow(MathF.PI, 3f) * Mathf.Pow(Mathf.Pow(1.0003f, 2f) - 1f, 2f) * 6.105f / (7.635E+25f * Mathf.Pow(vector.y, 4f) * 5.755f) * 2000f;
		result.z = 8f * Mathf.Pow(MathF.PI, 3f) * Mathf.Pow(Mathf.Pow(1.0003f, 2f) - 1f, 2f) * 6.105f / (7.635E+25f * Mathf.Pow(vector.z, 4f) * 5.755f) * 2000f;
		return result;
	}

	public Vector3 GetMieG(float g)
	{
		if (g == 1f)
		{
			g = 0.99f;
		}
		return new Vector3(1f - g * g, 1f + g * g, 2f * g);
	}

	public static Color WaveLengthToRGB(double Wavelength)
	{
		double num;
		double num2;
		double num3;
		if (Wavelength < 510.0)
		{
			if (Wavelength < 440.0)
			{
				if (!(Wavelength >= 380.0))
				{
					goto IL_0176;
				}
				num = (0.0 - (Wavelength - 440.0)) / 60.0;
				num2 = 0.0;
				num3 = 1.0;
			}
			else if (Wavelength < 490.0)
			{
				num = 0.0;
				num2 = (Wavelength - 440.0) / 50.0;
				num3 = 1.0;
			}
			else
			{
				num = 0.0;
				num2 = 1.0;
				num3 = (0.0 - (Wavelength - 510.0)) / 20.0;
			}
		}
		else if (Wavelength < 645.0)
		{
			if (Wavelength < 580.0)
			{
				num = (Wavelength - 510.0) / 70.0;
				num2 = 1.0;
				num3 = 0.0;
			}
			else
			{
				num = 1.0;
				num2 = (0.0 - (Wavelength - 645.0)) / 65.0;
				num3 = 0.0;
			}
		}
		else
		{
			if (!(Wavelength < 781.0))
			{
				goto IL_0176;
			}
			num = 1.0;
			num2 = 0.0;
			num3 = 0.0;
		}
		goto IL_0194;
		IL_0194:
		double num4;
		if (Wavelength < 701.0)
		{
			if (!(Wavelength >= 380.0))
			{
				goto IL_0232;
			}
			num4 = ((!(Wavelength < 420.0)) ? 1.0 : (0.3 + 0.7 * (Wavelength - 380.0) / 40.0));
		}
		else
		{
			if (!(Wavelength < 781.0))
			{
				goto IL_0232;
			}
			num4 = 0.3 + 0.7 * (780.0 - Wavelength) / 80.0;
		}
		goto IL_023d;
		IL_0176:
		num = 0.0;
		num2 = 0.0;
		num3 = 0.0;
		goto IL_0194;
		IL_023d:
		double num5 = num4;
		double y = 1.0;
		double num6 = 255.0;
		int num7 = ((num != 0.0) ? ((int)Math.Round(num6 * Math.Pow(num * num5, y))) : 0);
		int num8 = ((num2 != 0.0) ? ((int)Math.Round(num6 * Math.Pow(num2 * num5, y))) : 0);
		return new Color(b: (float)((num3 != 0.0) ? ((int)Math.Round(num6 * Math.Pow(num3 * num5, y))) : 0) / 255f, r: (float)num7 / 255f, g: (float)num8 / 255f, a: 1f);
		IL_0232:
		num4 = 0.0;
		goto IL_023d;
	}
}
