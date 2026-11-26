using System;
using UnityEngine.Rendering.Azur.Internal;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyboxCubemapOutput : FunctionOutput
{
	private static readonly int Tint = Shader.PropertyToID("_Tint");

	private static readonly int Exposure = Shader.PropertyToID("_Exposure");

	private static readonly int Rotation = Shader.PropertyToID("_Rotation");

	private static readonly int Tex = Shader.PropertyToID("_Tex");

	private static readonly int DayTex = Shader.PropertyToID("_DayTex");

	private static readonly int NightTex = Shader.PropertyToID("_NightTex");

	private static readonly int Blend = Shader.PropertyToID("_Blend");

	private static readonly int UseDayNightBlend = Shader.PropertyToID("_UseDayNightBlend");

	private static readonly int UseProcedrualSun = Shader.PropertyToID("_UseProcedrualSun");

	private static readonly int EnableFog = Shader.PropertyToID("_EnableFog");

	private static readonly int UseLuminanceInverse = Shader.PropertyToID("_UseLuminanceInverse");

	public Color tintColor = Color.white;

	public float exposure = 1f;

	public float rotation;

	public AmbientMode evLightingMode = AmbientMode.Trilight;

	public Color skyColor = Color.black;

	public Color equatorColor = Color.black;

	public Color groundColor = Color.black;

	public Color mobileSkyColor = Color.black;

	public Color mobileEquatorColor = Color.black;

	public Color mobileGroundColor = Color.black;

	public float evLighting = 1f;

	public Cubemap texture;

	public Cubemap dayTexture;

	public Cubemap nightTexture;

	public float dayNightBlend;

	public bool useDayNightBlend;

	public bool showSunDisk;

	public bool enableFog = true;

	public bool enableLuminanceInverse = true;

	private float showSunDiskWeight;

	private float useDayNightBlendWeight;

	private float enableFogWeight;

	private float enableLuminanceInverseWeight;

	private float textureWeight = -1f;

	private float dayTextureWeight = -1f;

	private float nightTextureWeight = -1f;

	public override void Mul(float mul)
	{
		tintColor *= mul;
		exposure *= mul;
		rotation *= mul;
		skyColor *= mul;
		equatorColor *= mul;
		groundColor *= mul;
		mobileSkyColor *= mul;
		mobileEquatorColor *= mul;
		mobileGroundColor *= mul;
		evLighting *= mul;
		dayNightBlend *= mul;
		showSunDiskWeight *= mul;
		useDayNightBlendWeight *= mul;
		enableFogWeight *= mul;
		enableLuminanceInverseWeight *= mul;
		if (mul <= 0f)
		{
			showSunDisk = false;
			useDayNightBlend = false;
			enableFog = false;
			enableLuminanceInverse = false;
			texture = null;
			dayTexture = null;
			nightTexture = null;
			textureWeight = -1f;
			dayTextureWeight = -1f;
			nightTextureWeight = -1f;
		}
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		if (output is SkyboxCubemapOutput skyboxCubemapOutput)
		{
			tintColor += skyboxCubemapOutput.tintColor * weight;
			exposure += skyboxCubemapOutput.exposure * weight;
			rotation += skyboxCubemapOutput.rotation * weight;
			skyColor += skyboxCubemapOutput.skyColor * weight;
			equatorColor += skyboxCubemapOutput.equatorColor * weight;
			groundColor += skyboxCubemapOutput.groundColor * weight;
			mobileSkyColor += skyboxCubemapOutput.mobileSkyColor * weight;
			mobileEquatorColor += skyboxCubemapOutput.mobileEquatorColor * weight;
			mobileGroundColor += skyboxCubemapOutput.mobileGroundColor * weight;
			evLighting += skyboxCubemapOutput.evLighting * weight;
			dayNightBlend += skyboxCubemapOutput.dayNightBlend * weight;
			showSunDiskWeight += (skyboxCubemapOutput.showSunDisk ? 1f : 0f) * weight;
			useDayNightBlendWeight += (skyboxCubemapOutput.useDayNightBlend ? 1f : 0f) * weight;
			enableFogWeight += (skyboxCubemapOutput.enableFog ? 1f : 0f) * weight;
			enableLuminanceInverseWeight += (skyboxCubemapOutput.enableLuminanceInverse ? 1f : 0f) * weight;
			if (weight > textureWeight)
			{
				textureWeight = weight;
				texture = skyboxCubemapOutput.texture;
			}
			if (weight > dayTextureWeight)
			{
				dayTextureWeight = weight;
				dayTexture = skyboxCubemapOutput.dayTexture;
			}
			if (weight > nightTextureWeight)
			{
				nightTextureWeight = weight;
				nightTexture = skyboxCubemapOutput.nightTexture;
			}
			showSunDisk = showSunDiskWeight >= 0.5f;
			useDayNightBlend = useDayNightBlendWeight >= 0.5f;
			enableFog = enableFogWeight >= 0.5f;
			enableLuminanceInverse = enableLuminanceInverseWeight >= 0.5f;
			if (weight >= 0.5f)
			{
				evLightingMode = skyboxCubemapOutput.evLightingMode;
			}
			dayNightBlend = Mathf.Clamp01(dayNightBlend);
		}
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		if (!(setting is SkyboxCubemapSetting { skyboxMaterialInstance: var skyboxMaterialInstance } skyboxCubemapSetting) || skyboxMaterialInstance == null)
		{
			return;
		}
		Color value = (isNull ? skyboxCubemapSetting.tintColor : tintColor);
		float value2 = (isNull ? skyboxCubemapSetting.exposure : exposure);
		float value3 = (isNull ? skyboxCubemapSetting.rotation : rotation);
		AmbientMode ambientMode = (isNull ? skyboxCubemapSetting.evLightingMode : evLightingMode);
		Color color = (isNull ? skyboxCubemapSetting.skyColor : skyColor);
		Color ambientEquatorColor = (isNull ? skyboxCubemapSetting.equatorColor : equatorColor);
		Color ambientGroundColor = (isNull ? skyboxCubemapSetting.groundColor : groundColor);
		Color color2 = (isNull ? skyboxCubemapSetting.mobileSkyColor : mobileSkyColor);
		Color mobileAmbientEquatorColor = (isNull ? skyboxCubemapSetting.mobileEquatorColor : mobileEquatorColor);
		Color mobileAmbientGroundColor = (isNull ? skyboxCubemapSetting.mobileGroundColor : mobileGroundColor);
		float ambientIntensity = (isNull ? skyboxCubemapSetting.evLighting : evLighting);
		Cubemap cubemap = (isNull ? skyboxCubemapSetting.texture : texture);
		Cubemap cubemap2 = (isNull ? skyboxCubemapSetting.dayTexture : dayTexture);
		Cubemap cubemap3 = (isNull ? skyboxCubemapSetting.nightTexture : nightTexture);
		bool flag = (isNull ? skyboxCubemapSetting.useDayNightBlend : useDayNightBlend);
		bool flag2 = (isNull ? skyboxCubemapSetting.showSunDisk : showSunDisk);
		bool flag3 = (isNull ? skyboxCubemapSetting.enableFog : enableFog);
		bool flag4 = (isNull ? skyboxCubemapSetting.enableLuminanceInverse : enableLuminanceInverse);
		float value4 = (isNull ? skyboxCubemapSetting.EvaluateDayNightBlend(time) : dayNightBlend);
		if (ambientMode == AmbientMode.Custom)
		{
			ambientMode = AmbientMode.Trilight;
		}
		if ((object)cubemap == null)
		{
			cubemap = skyboxCubemapSetting.texture;
		}
		if ((object)cubemap2 == null)
		{
			cubemap2 = skyboxCubemapSetting.dayTexture;
		}
		if ((object)cubemap3 == null)
		{
			cubemap3 = skyboxCubemapSetting.nightTexture;
		}
		value4 = Mathf.Clamp01(value4);
		if (skyboxMaterialInstance.HasProperty(Tint))
		{
			skyboxMaterialInstance.SetColor(Tint, value);
		}
		if (skyboxMaterialInstance.HasProperty(Exposure))
		{
			skyboxMaterialInstance.SetFloat(Exposure, value2);
		}
		if (skyboxMaterialInstance.HasProperty(Rotation))
		{
			skyboxMaterialInstance.SetFloat(Rotation, value3);
		}
		if (skyboxMaterialInstance.HasProperty(UseProcedrualSun))
		{
			skyboxMaterialInstance.SetFloat(UseProcedrualSun, flag2 ? 1f : 0f);
		}
		if (skyboxMaterialInstance.HasProperty(UseDayNightBlend))
		{
			skyboxMaterialInstance.SetFloat(UseDayNightBlend, flag ? 1f : 0f);
		}
		if (skyboxMaterialInstance.HasProperty(EnableFog))
		{
			skyboxMaterialInstance.SetFloat(EnableFog, flag3 ? 1f : 0f);
		}
		if (skyboxMaterialInstance.HasProperty(UseLuminanceInverse))
		{
			skyboxMaterialInstance.SetFloat(UseLuminanceInverse, flag4 ? 1f : 0f);
		}
		RenderSettings.ambientMode = ambientMode;
		if (skyboxCubemapSetting.useSkyboxGI)
		{
			if (ambientMode == AmbientMode.Flat)
			{
				SkyLightData.AmbientSkyColor = color;
				SkyLightData.AmbientGroundColor = color;
				SkyLightData.AmbientEquatorColor = color;
				SkyLightData.MobileAmbientSkyColor = color2;
				SkyLightData.MobileAmbientGroundColor = color2;
				SkyLightData.MobileAmbientEquatorColor = color2;
			}
			else
			{
				SkyLightData.AmbientSkyColor = color;
				SkyLightData.AmbientGroundColor = ambientGroundColor;
				SkyLightData.AmbientEquatorColor = ambientEquatorColor;
				SkyLightData.MobileAmbientSkyColor = color2;
				SkyLightData.MobileAmbientGroundColor = mobileAmbientGroundColor;
				SkyLightData.MobileAmbientEquatorColor = mobileAmbientEquatorColor;
			}
			RenderSettings.ambientIntensity = ambientIntensity;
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
		if (flag && cubemap2 != null && cubemap3 != null)
		{
			if (skyboxMaterialInstance.HasProperty(DayTex))
			{
				skyboxMaterialInstance.SetTexture(DayTex, cubemap2);
			}
			if (skyboxMaterialInstance.HasProperty(NightTex))
			{
				skyboxMaterialInstance.SetTexture(NightTex, cubemap3);
			}
			if (skyboxMaterialInstance.HasProperty(Blend))
			{
				skyboxMaterialInstance.SetFloat(Blend, value4);
			}
			if (skyboxMaterialInstance.HasProperty(Tex))
			{
				skyboxMaterialInstance.SetTexture(Tex, (value4 >= 0.5f) ? cubemap2 : cubemap3);
			}
		}
		else
		{
			if (cubemap == null)
			{
				cubemap = ((cubemap2 != null) ? cubemap2 : cubemap3);
			}
			if (cubemap != null && skyboxMaterialInstance.HasProperty(Tex))
			{
				skyboxMaterialInstance.SetTexture(Tex, cubemap);
			}
			if (skyboxMaterialInstance.HasProperty(Blend))
			{
				skyboxMaterialInstance.SetFloat(Blend, 0f);
			}
		}
	}
}
