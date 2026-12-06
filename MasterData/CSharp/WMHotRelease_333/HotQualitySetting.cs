using System;
using System.Collections.Generic;
using UnityEngine;

public class HotQualitySetting
{
	private const string qualityLevelCookie = "QualityLevel";

	private static Dictionary<QualityLevel, QualitySettingBase> _qualityLevelSettings = new Dictionary<QualityLevel, QualitySettingBase>();

	public static QualityLevel CurQualityLevel
	{
		get
		{
			try
			{
				return (QualityLevel)int.Parse(Cookie.GetPublic("QualityLevel", 2.ToString()));
			}
			catch
			{
				Cookie.SetPublic("QualityLevel", 2.ToString());
				return QualityLevel.High;
			}
		}
	}

	public static void InitQualityLevelSetting()
	{
		if (_qualityLevelSettings.Count == 0)
		{
			Type[] loadedTypes = WMHotAppDomain.inst.LoadedTypes;
			Type[] array = loadedTypes;
			foreach (Type type in array)
			{
				if (typeof(QualitySettingBase).IsAssignableFrom(type) && !type.IsAbstract)
				{
					QualitySettingBase qualitySettingBase = WMHotAppDomain.inst.CreateInstance(type.Name) as QualitySettingBase;
					if (_qualityLevelSettings.ContainsKey(qualitySettingBase.QualityLevel))
					{
						Debug.LogError("创建了QualityLevel重复的画质设置子类: " + type.Name);
					}
					else
					{
						_qualityLevelSettings.Add(qualitySettingBase.QualityLevel, qualitySettingBase);
					}
				}
			}
		}
		if (Cookie.ExistPublic("QualityLevel"))
		{
			SetQualityLevel(CurQualityLevel);
			return;
		}
		QualityLevel suitedQualityLevel = GetSuitedQualityLevel();
		SetQualityLevel(CurQualityLevel);
	}

	public static void SetQualityLevel(QualityLevel ql)
	{
		int num = (int)ql;
		Cookie.SetPublic("QualityLevel", num.ToString());
		SetQualityParam(ql);
	}

	private static void SetQualityParam(QualityLevel ql)
	{
		_qualityLevelSettings.get_Item(ql).SetTargetFPS();
		_qualityLevelSettings.get_Item(ql).SetQualitySettings();
		SetScreenSize(BaseBattleScene.inst == null);
	}

	public static void SetScreenSize(bool needHighResolution)
	{
		if (WMUtilPlatform.OSPlatform != WMOSPlatform.WIN)
		{
			_qualityLevelSettings.get_Item(CurQualityLevel).SetScreenSize(needHighResolution);
		}
	}

	public static void ProcessScreenSize(int height)
	{
		if (WMUtilPlatform.OSPlatform != WMOSPlatform.WIN)
		{
			Resolution resolution = ((Screen.resolutions.Length <= 0) ? Screen.currentResolution : Screen.resolutions[0]);
			float num = (float)resolution.height / (float)height;
			int width = Mathf.RoundToInt((float)resolution.width / num);
			Screen.SetResolution(width, height, fullscreen: true);
		}
	}

	public static void ShadowSetting()
	{
		_qualityLevelSettings.get_Item(CurQualityLevel).SetShadowSetting();
	}

	private static QualityLevel GetSuitedQualityLevel()
	{
		return QualityLevel.High;
	}

	public static void SetOceanMaterialKeyword(QualityLevel ql, Material mat)
	{
		_qualityLevelSettings.get_Item(ql).SetOceanMaterialKeyword(mat);
	}
}
