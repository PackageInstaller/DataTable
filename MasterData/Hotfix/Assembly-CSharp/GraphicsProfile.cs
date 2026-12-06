using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class GraphicsProfile : ScriptableObject
{
	[Header("FPS Parameters")]
	public FPSModeParameter FPSMode = new FPSModeParameter(EBCJIPKAPGO.FKLBLEGNADL.eHigh, DOIKELMHJOD: true);

	[Header("Pipeline Parameters")]
	public BoolParameter CameraDepthTexture = new BoolParameter(value: false);

	public BoolParameter CameraOpaqueTexture = new BoolParameter(value: false);

	public BoolParameter MRTOn = new BoolParameter(value: true);

	public BoolParameter ReflectionOn = new BoolParameter(value: true);

	public BoolParameter ShadowOn = new BoolParameter(value: true);

	public FloatParameter ShadowDistance;

	public ShadowCascadesOptionParameter ShadowCascadeOption = new ShadowCascadesOptionParameter();

	public ShadowResolutionParameter ShadowResolution = new ShadowResolutionParameter();

	public ShadowResolutionParameter AdditionLightShadowResolution = new ShadowResolutionParameter();

	[NonSerialized]
	public FloatParameter ShadowNormalBias = new FloatParameter(1f, overrideState: true);

	public FloatParameter RenderScale = new FloatParameter(1f, overrideState: true);

	public IntParameter MaxAdditionalLightsCount = new IntParameter(4, overrideState: true);

	[Header("Base Camera Parameters")]
	public BoolParameter EnableCameraPostProcessing = new BoolParameter(value: true, overrideState: true);

	public BoolParameter EnableCameraHDR = new BoolParameter(value: true, overrideState: true);

	public AntialiasingModeParameter AntialiasingMode = new AntialiasingModeParameter();

	public FXAAQualityParameter FXAAQuality = new FXAAQualityParameter();

	public MSAAQualityParameter MSAAQuality = new MSAAQualityParameter();

	public ResolutionQualityParameter ResolutionQuality = new ResolutionQualityParameter();

	public IntParameter SfxLod = new IntParameter(0, overrideState: true);

	public BoolParameter EnableFSR = new BoolParameter(value: true, overrideState: true);

	[Header("Volume Parameters")]
	[Header("TAA")]
	public BoolParameter TAA = new BoolParameter(value: false);

	public BoolParameter TAAMultisample = new BoolParameter(value: true);

	public TAAQualityParameter TAAQuality = new TAAQualityParameter(TAAQualityEnum.Medium, overrideState: true);

	[Header("Outline Parameters")]
	public OutlineStyleParameter OutlineStyle = new OutlineStyleParameter(FAACJNEEKPB.PFAIMPNOOBD.eCommon, DOIKELMHJOD: true);

	[Header("Post Process Setting Parameters")]
	public BoolParameter BloomOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter HighQualityBloom = new BoolParameter(value: true, overrideState: true);

	public BoolParameter VSyncOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter HighQualityVSync = new BoolParameter(value: true, overrideState: true);

	public BoolParameter TonemappingOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter LightShaftOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter SunFlareOn = new BoolParameter(value: false);

	public IntParameter LightShaftDownScale = new IntParameter(1, overrideState: true);

	public BoolParameter ExpHeightFogOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter VignetteOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter DepthOfFieldOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter ColorGradingOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter OutlineAndFresnel = new BoolParameter(value: true, overrideState: true);

	public BoolParameter SSAO = new BoolParameter(value: true, overrideState: true);

	public BoolParameter FilmGrainOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter SharpenOn = new BoolParameter(value: true, overrideState: true);

	public BoolParameter ChromaticAberrationOn = new BoolParameter(value: true, overrideState: true);

	[NonSerialized]
	public BoolParameter SnapdragonGSR = new BoolParameter(value: false, overrideState: true);

	[NonSerialized]
	public BoolParameter IsLobbyScene = new BoolParameter(value: false, overrideState: true);

	public IntParameter CharLODLevel = new IntParameter(0, overrideState: true);

	public IntParameter EnvLODLevel = new IntParameter(0, overrideState: true);

	public FloatParameter EnvLODBias = new FloatParameter(1f, overrideState: true);

	public static Dictionary<string, FieldInfo> s_FieldOfParameterInfos;

	private static StringBuilder s_StringBuilder;

	public static SortedDictionary<string, string[]> s_GraphicsSettingGroup;

	public void NIJCKENBIHJ()
	{
	}

	static GraphicsProfile()
	{
		s_FieldOfParameterInfos = new Dictionary<string, FieldInfo>();
		s_StringBuilder = new StringBuilder();
		s_GraphicsSettingGroup = new SortedDictionary<string, string[]>();
		FieldInfo[] fields = typeof(GraphicsProfile).GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (typeof(VolumeParameter).IsAssignableFrom(fieldInfo.FieldType))
			{
				s_FieldOfParameterInfos.Add(fieldInfo.Name, fieldInfo);
			}
		}
		s_GraphicsSettingGroup.Add("eRenderQualityValue", new string[6] { "RenderScale", "MaxAdditionalLightsCount", "CharLODLevel", "EnvLODLevel", "EnvLODBias", "ReflectionOn" });
		s_GraphicsSettingGroup.Add("eShadowValue", new string[5] { "ShadowOn", "ShadowResolution", "ShadowCascadeOption", "ShadowDistance", "AdditionLightShadowResolution" });
		s_GraphicsSettingGroup.Add("ePostprocessingValue", new string[16]
		{
			"TonemappingOn", "ColorGradingOn", "VignetteOn", "LightShaftOn", "ExpHeightFogOn", "DepthOfFieldOn", "OutlineAndFresnel", "MRTOn", "SSAO", "CameraDepthTexture",
			"FilmGrainOn", "SharpenOn", "ChromaticAberrationOn", "CameraOpaqueTexture", "EnableCameraPostProcessing", "EnableCameraHDR"
		});
		s_GraphicsSettingGroup.Add("eEffectValue", new string[2] { "ResolutionQuality", "SfxLod" });
		s_GraphicsSettingGroup.Add("eBloomValue", new string[2] { "BloomOn", "HighQualityBloom" });
		s_GraphicsSettingGroup.Add("eVSyncValue", new string[2] { "VSyncOn", "HighQualityVSync" });
		s_GraphicsSettingGroup.Add("eAntiAliasingValue", new string[6] { "FXAAQuality", "AntialiasingMode", "TAA", "TAAMultisample", "TAAQuality", "MSAAQuality" });
		s_GraphicsSettingGroup.Add("eOutlineValue", new string[1] { "OutlineStyle" });
	}

	public override string ToString()
	{
		s_StringBuilder.Clear();
		s_StringBuilder.AppendLine(base.ToString());
		foreach (KeyValuePair<string, FieldInfo> s_FieldOfParameterInfo in s_FieldOfParameterInfos)
		{
			FieldInfo value = s_FieldOfParameterInfo.Value;
			if (!(value == null))
			{
				s_StringBuilder.AppendLine($"{value.Name}={value.GetValue(this)}");
			}
		}
		return s_StringBuilder.ToString();
	}
}
