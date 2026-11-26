using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class GamepadConfigMap
{
	public bool isUpdate = true;

	private GamepadConfigData m_gampadConfigData;

	private Dictionary<string, GamepadPageConfig> m_configMap = new Dictionary<string, GamepadPageConfig>();

	private List<string> m_configIgnorPage = new List<string>();

	private readonly GamepadConfigRule m_gamepadConfigRule = new GamepadConfigRule();

	private const string JsonConfigPath = "Program/UIConfig/GamepadConfig.json";

	private bool m_isInit;

	public GamepadConfigData GetGamepadConfigData()
	{
		return m_gampadConfigData;
	}

	public GamepadPageConfig GetConfig(string name)
	{
		if (!string.IsNullOrEmpty(name) && m_configMap.TryGetValue(name, out var value))
		{
			return value;
		}
		return default;
	}

	public void ParseUIConfigJson()
	{
		m_gampadConfigData = ParseUIConfigJson("Program/UIConfig/GamepadConfig.json");
		m_configMap = m_gampadConfigData.virtualCursorPages;
		m_configIgnorPage = m_gampadConfigData.ignorePages;
	}

	public GamepadConfigData ParseUIConfigJson(string filePath)
	{
		try
		{
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(filePath, EAssetOperationModule.UI);
			if (!assetOperation.Success)
			{
				MJLog.LogError("GamepadConfig.json资源加载失败: {0}", filePath);
				return default;
			}
			string text = assetOperation.GetAsset<TextAsset>().text;
			assetOperation.Dispose();
			JObject configJson = JObject.Parse(text);
			return ParseUIConfigFromJObject(configJson);
		}
		catch (Exception ex)
		{
			MJLog.LogError("解析GamepadConfig.json失败: {0}", ex.Message);
			return default;
		}
	}

	private GamepadConfigData ParseUIConfigFromJObject(JObject configJson)
	{
		if (configJson == null)
		{
			return default;
		}
		GamepadConfigData result = default;
		if (configJson.get_Item("VirtualCursorPages") is JObject virtualCursorPages)
		{
			result.virtualCursorPages = ParsePagesSection(virtualCursorPages);
		}
		if (configJson.get_Item("IgnorePages") is JArray ignorePages)
		{
			result.ignorePages = ParseIgnorePagesSection(ignorePages);
		}
		return result;
	}

	private Dictionary<string, GamepadPageConfig> ParsePagesSection(JObject virtualCursorPages)
	{
		Dictionary<string, GamepadPageConfig> dictionary = new Dictionary<string, GamepadPageConfig>();
		foreach (JProperty item in virtualCursorPages.Properties())
		{
			if (item.Value is JObject jObject)
			{
				GamepadPageConfig value = new GamepadPageConfig
				{
					name = item.Name
				};
				JToken? jToken = jObject.get_Item("enableVirtualCursor");
				value.enableVirtualCursor = jToken != null && jToken.Value<bool>();
				if (dictionary.ContainsKey(item.Name))
				{
					dictionary.set_Item(item.Name, value);
				}
				else
				{
					dictionary.Add(item.Name, value);
				}
			}
		}
		return dictionary;
	}

	private List<string> ParseIgnorePagesSection(JArray ignorePages)
	{
		new List<string>();
		return ignorePages.ToObject<List<string>>();
	}

	public void BindConfigEvents()
	{
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		m_isInit = true;
	}

	public void UnbindConfigEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		m_isInit = false;
	}

	public void OnPageShowed(EUIStatus state, VarList args)
	{
		args.GetString(0);
		UpdateVirtualCursorVisibility();
	}

	public void OnPageHide(EUIStatus state, VarList args)
	{
		args.GetString(0);
		UpdateVirtualCursorVisibility();
	}

	public void OnPageClosed(EUIStatus state, VarList args)
	{
		args.GetString(0);
		UpdateVirtualCursorVisibility();
	}

	public void UpdateVirtualCursorVisibility()
	{
		if (!m_isInit)
		{
			return;
		}
		bool virtualResult = false;
		if (isUpdate && m_gamepadConfigRule.HandleSpecialPageVirtualCursor(out virtualResult))
		{
			CameraManager.SetVirtualCursorUseSystemCursor(InputManager.IsEnableGamePad && m_gamepadConfigRule.IsWebViewPageShowed());
			if (InputManager.IsEnableVirtualMouse != virtualResult)
			{
				InputManager.SetVirtualMouseEnable(virtualResult);
			}
			if (InputManager.IsEnableGamePad)
			{
				CameraManager.SetVirtualCursor(virtualResult);
			}
		}
	}

	public bool IsIgnorePage(string pagename)
	{
		if (UIManager.gamepadConfigMap != null && UIManager.gamepadConfigMap.m_configIgnorPage != null)
		{
			return UIManager.gamepadConfigMap.m_configIgnorPage.Contains(pagename);
		}
		return false;
	}
}
