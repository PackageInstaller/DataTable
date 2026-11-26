using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class GlobalElementOutput : FunctionOutput
{
	private static readonly int ColorsParams = Shader.PropertyToID("_ColorsParams");

	private static readonly int NoiseTex = Shader.PropertyToID("_NoiseTex");

	private static readonly int FlutterTex = Shader.PropertyToID("_FlutterTex");

	private static readonly int VertexParams = Shader.PropertyToID("_VertexParams");

	private static readonly int DistanceFadeBias = Shader.PropertyToID("_DistanceFadeBias");

	private static readonly int GEFadeIntensity = Shader.PropertyToID("_G_E_Fade_Intensity");

	private static readonly int GBakedBrightness = Shader.PropertyToID("_G_BakedBrightness");

	private readonly int _ShadowEdgeColor = Shader.PropertyToID("_MainLightShadowEdgeColor");

	private readonly int _ShadowColor = Shader.PropertyToID("_MainLightShadowColor");

	public Color globalColor;

	public Color globalAlpha;

	public Color globalOverlay;

	public Color globalWetness;

	public Color globalEmissive;

	public Color globalSubsurface;

	public Color globalSizeFade;

	public float vertexParams;

	[Tooltip("Controls the Size Fade paramters on the materials. With higher values, the fade will happen at a greater distance.")]
	public float sizeFadeDistanceBias = 1f;

	[Header("edge of soft shadow's color")]
	public Color shadowEdgeColor;

	[Header("Shadow's color")]
	public Color shadowColor;

	[Header("特效&自发光全局强度")]
	public float eFadeIntensity;

	public Color splitToningShadows;

	public Color splitToningHighlights;

	public float splitToningBalance;

	public float bakedBrightness;

	public override void Mul(float mul)
	{
		globalColor *= mul;
		globalAlpha *= mul;
		globalOverlay *= mul;
		globalWetness *= mul;
		globalEmissive *= mul;
		globalSubsurface *= mul;
		globalSizeFade *= mul;
		vertexParams *= mul;
		sizeFadeDistanceBias *= mul;
		shadowEdgeColor *= mul;
		shadowColor *= mul;
		eFadeIntensity *= mul;
		splitToningShadows *= mul;
		splitToningHighlights *= mul;
		splitToningBalance *= mul;
		bakedBrightness *= mul;
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		GlobalElementOutput globalElementOutput = output as GlobalElementOutput;
		globalColor += globalElementOutput.globalColor * weight;
		globalAlpha += globalElementOutput.globalAlpha * weight;
		globalOverlay += globalElementOutput.globalOverlay * weight;
		globalWetness += globalElementOutput.globalWetness * weight;
		globalEmissive += globalElementOutput.globalEmissive * weight;
		globalSubsurface += globalElementOutput.globalSubsurface * weight;
		globalSizeFade += globalElementOutput.globalSizeFade * weight;
		vertexParams += globalElementOutput.vertexParams * weight;
		sizeFadeDistanceBias += globalElementOutput.sizeFadeDistanceBias * weight;
		shadowEdgeColor += globalElementOutput.shadowEdgeColor * weight;
		shadowColor += globalElementOutput.shadowColor * weight;
		eFadeIntensity += globalElementOutput.eFadeIntensity * weight;
		splitToningShadows += globalElementOutput.splitToningShadows * weight;
		splitToningHighlights += globalElementOutput.splitToningHighlights * weight;
		splitToningBalance += globalElementOutput.splitToningBalance * weight;
		bakedBrightness += globalElementOutput.bakedBrightness * weight;
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
	{
		GlobalElementSetting globalElementSetting = setting as GlobalElementSetting;
		Color value = new Color(globalColor.r, globalColor.g, globalColor.b, 0f);
		Vector4 value2 = new Vector4(vertexParams, vertexParams, vertexParams, 0f);
		float value3 = sizeFadeDistanceBias + 0.01f;
		Shader.SetGlobalColor(ColorsParams, value);
		Shader.SetGlobalTexture(NoiseTex, globalElementSetting.noiseTexture);
		Shader.SetGlobalTexture(FlutterTex, globalElementSetting.flutterTexture);
		Shader.SetGlobalVector(VertexParams, value2);
		Shader.SetGlobalFloat(DistanceFadeBias, value3);
		if (RenderSettings.sun != null)
		{
			float num = 1f - RenderSettings.sun.shadowStrength;
			float num2 = Mathf.Lerp(0.5f, num, globalElementSetting.penumbraStrengthInfluence);
			Color value4 = shadowEdgeColor * num2;
			Color value5 = shadowColor * num;
			Shader.SetGlobalColor(_ShadowEdgeColor, value4);
			Shader.SetGlobalColor(_ShadowColor, value5);
		}
		Shader.SetGlobalFloat(GEFadeIntensity, eFadeIntensity);
		Shader.SetGlobalFloat(GBakedBrightness, bakedBrightness);
	}
}
