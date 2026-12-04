using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SceneLightGroupConfig : BeanBase
{
	public readonly int Id;

	public readonly int TMapMode;

	public readonly float ColAdjPostExposure;

	public readonly bool ColAdjContrast;

	public readonly float ColAdjContrastValue;

	public readonly float SMHShadows;

	public readonly float SMHMidtones;

	public readonly float SMHHighlights;

	public readonly float VignetteIntensity;

	public readonly float VignetteSmoothness;

	public readonly bool ColorCurves;

	public readonly int[] SceneUColor;

	public readonly float SceneUColorIntensity;

	public readonly int[] SceneUPlanerRColor;

	public readonly float SceneUPlanerRColorIntensity;

	public readonly float BloomIntensity;

	public readonly float BloomClamp;

	public readonly bool DepthOfField;

	public readonly int MainLight;

	public readonly List<int> BackLightGroup;

	public readonly List<int> SpotLightGroup;

	public readonly float FogHeightEnd;

	public const int __ID__ = -7632780;

	public SceneLightGroupConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		TMapMode = _buf.ReadInt();
		ColAdjPostExposure = _buf.ReadFloat();
		ColAdjContrast = _buf.ReadBool();
		ColAdjContrastValue = _buf.ReadFloat();
		SMHShadows = _buf.ReadFloat();
		SMHMidtones = _buf.ReadFloat();
		SMHHighlights = _buf.ReadFloat();
		VignetteIntensity = _buf.ReadFloat();
		VignetteSmoothness = _buf.ReadFloat();
		ColorCurves = _buf.ReadBool();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		SceneUColor = new int[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadInt();
			SceneUColor[i] = num2;
		}
		SceneUColorIntensity = _buf.ReadFloat();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		SceneUPlanerRColor = new int[num3];
		for (int j = 0; j < num3; j++)
		{
			int num4 = _buf.ReadInt();
			SceneUPlanerRColor[j] = num4;
		}
		SceneUPlanerRColorIntensity = _buf.ReadFloat();
		BloomIntensity = _buf.ReadFloat();
		BloomClamp = _buf.ReadFloat();
		DepthOfField = _buf.ReadBool();
		MainLight = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		BackLightGroup = new List<int>(num5);
		for (int k = 0; k < num5; k++)
		{
			int item = _buf.ReadInt();
			BackLightGroup.Add(item);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		SpotLightGroup = new List<int>(num6);
		for (int l = 0; l < num6; l++)
		{
			int item2 = _buf.ReadInt();
			SpotLightGroup.Add(item2);
		}
		FogHeightEnd = _buf.ReadFloat();
	}

	public static SceneLightGroupConfig DeserializeSceneLightGroupConfig(ByteBuf _buf)
	{
		return new SceneLightGroupConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -7632780;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",TMapMode:" + TMapMode + ",ColAdjPostExposure:" + ColAdjPostExposure + ",ColAdjContrast:" + ColAdjContrast + ",ColAdjContrastValue:" + ColAdjContrastValue + ",SMHShadows:" + SMHShadows + ",SMHMidtones:" + SMHMidtones + ",SMHHighlights:" + SMHHighlights + ",VignetteIntensity:" + VignetteIntensity + ",VignetteSmoothness:" + VignetteSmoothness + ",ColorCurves:" + ColorCurves + ",SceneUColor:" + StringUtil.CollectionToString(SceneUColor) + ",SceneUColorIntensity:" + SceneUColorIntensity + ",SceneUPlanerRColor:" + StringUtil.CollectionToString(SceneUPlanerRColor) + ",SceneUPlanerRColorIntensity:" + SceneUPlanerRColorIntensity + ",BloomIntensity:" + BloomIntensity + ",BloomClamp:" + BloomClamp + ",DepthOfField:" + DepthOfField + ",MainLight:" + MainLight + ",BackLightGroup:" + StringUtil.CollectionToString(BackLightGroup) + ",SpotLightGroup:" + StringUtil.CollectionToString(SpotLightGroup) + ",FogHeightEnd:" + FogHeightEnd + ",}";
	}
}
