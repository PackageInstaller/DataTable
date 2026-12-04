using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class HUDGlobal
{
	private static Camera m_mainCamera;

	private static bool initialized;

	internal static Texture numTexture;

	internal static HUDNumberSetting[] hudNumSetting;

	internal static Color defultHUDNumberColor;

	internal static Dictionary<int, Color> HUDNumberColorDic;

	internal static float PlayerHurtHUDNumberscaleRatio;

	internal static float hudNumberDuration;

	internal static float numScaleBase;

	internal static float numTimeSpace;

	private static bool m_bAddUpdateLogic;

	internal static Dictionary<int, string[]> m_numberStrPool;

	public static float CameraNearDist => 6.5f;

	public static float CameraFarDist => 50f;

	public static float NumberScaleMin => 0.1f;

	public static float NumberScaleMax => 1.2f;

	public static void BindHUDMainCamera(Camera camera)
	{
		m_mainCamera = camera;
	}

	public static Camera GetHUDMainCamera()
	{
		if (m_mainCamera == null)
		{
			m_mainCamera = Camera.main;
		}
		return m_mainCamera;
	}

	public static void BindNumberTexture(Texture tex)
	{
		numTexture = tex;
	}

	public static void InitHUDSetting(string hudConfigPath)
	{
		if (initialized)
		{
			return;
		}
		ResLoader resLoader = ResLoader.Create();
		BattleHUDConfig battleHUDConfig = resLoader.LoadABAsset<BattleHUDConfig>(hudConfigPath);
		hudNumberDuration = battleHUDConfig.numDuration;
		numScaleBase = battleHUDConfig.numScaleBase;
		numTimeSpace = battleHUDConfig.numTimeSpace;
		int num = 30;
		hudNumSetting = new HUDNumberSetting[num];
		for (int i = 0; i < battleHUDConfig.NumberSetting.Length; i++)
		{
			BattleHUDSetting battleHUDSetting = battleHUDConfig.NumberSetting[i];
			hudNumSetting[(int)battleHUDSetting.hudType] = battleHUDSetting.setting;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int j = 0; j < battleHUDConfig.NumberSpriteSetting.Length; j++)
		{
			BattleHUDSpriteSetting battleHUDSpriteSetting = battleHUDConfig.NumberSpriteSetting[j];
			dictionary.Add((int)battleHUDSpriteSetting.hudType, battleHUDSpriteSetting.numSprite);
		}
		for (int k = 0; k < num; k++)
		{
			if (hudNumSetting[k] == null)
			{
				hudNumSetting[k] = battleHUDConfig.defaultSetting;
			}
			if (!dictionary.TryGetValue(k, out var value))
			{
				value = battleHUDConfig.defaultNumSprite;
			}
			int key = k;
			m_numberStrPool.set_Item(key, new string[10]);
			for (int l = 0; l < 10; l++)
			{
				m_numberStrPool.get_Item(key)[l] = string.Concat(value + "/" + value, "_", l.ToString());
			}
		}
		resLoader.Put2Pool();
		initialized = true;
	}

	internal static void AddLateUpdate(Action update)
	{
		if (!m_bAddUpdateLogic)
		{
			m_bAddUpdateLogic = true;
			ManagerCenter.MonoDriver.lateUpdateEvent += update;
		}
	}

	internal static void RemoveLateUpate(Action update)
	{
		if (m_bAddUpdateLogic)
		{
			m_bAddUpdateLogic = false;
			ManagerCenter.MonoDriver.lateUpdateEvent -= update;
		}
	}

	static HUDGlobal()
	{
		initialized = false;
		hudNumberDuration = 2f;
		m_bAddUpdateLogic = false;
		m_numberStrPool = new Dictionary<int, string[]>();
		HUDMesh.shaderLoad = (string path) => ManagerCenter.Render.GetShader(path);
		HUDRenderPassFeature.GetHUDMainCamera = GetHUDMainCamera;
	}

	public static string GetSpriteName(int type, int num)
	{
		return m_numberStrPool.get_Item(type)[num];
	}
}
