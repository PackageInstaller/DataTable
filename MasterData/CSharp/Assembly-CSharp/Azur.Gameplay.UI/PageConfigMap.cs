using System;
using System.Collections.Generic;
using Azur.Core.VM;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Gameplay.Struct;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class PageConfigMap
{
	private UIConfigData m_uiConfigData;

	private Dictionary<string, PageConfig> m_configMap = new Dictionary<string, PageConfig>();

	private BiDirectionalDictionary<string, Type> m_bdMap = new BiDirectionalDictionary<string, Type>();

	private string JsonConfigPath = "Program/UIConfig/UIConfig.json";

	public UIConfigData GetUIConfigData()
	{
		return m_uiConfigData;
	}

	public bool TryGetValueByKey(string name, out Type type)
	{
		bool flag = m_configMap.TryGetValue(name, out var value);
		type = (flag ? value.csType : null);
		return flag;
	}

	public PageConfig GetConfig<T>()
	{
		if (m_bdMap.TryGetKeyByValue(typeof(T), out var key))
		{
			return GetConfig(key);
		}
		return default;
	}

	public PageConfig GetConfig(string name)
	{
		if (!name.IsNull() && m_configMap.TryGetValue(name, out var value))
		{
			return value;
		}
		MJLog.LogError("PageConfigMap: GetConfig {0} not found", name);
		return default;
	}

	public bool TryUpdateAudioState(string name, string state)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (!m_configMap.TryGetValue(name, out var value))
		{
			return false;
		}
		PageAudioConfig audio = value.audio;
		audio.state = state;
		value.audio = audio;
		m_configMap.set_Item(name, value);
		return true;
	}

	public void ParseUIConfigJson()
	{
		m_uiConfigData = ParseUIConfigJson(JsonConfigPath);
		m_configMap = m_uiConfigData.pages;
	}

	public UIConfigData ParseUIConfigJson(string filePath)
	{
		try
		{
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(filePath, EAssetOperationModule.UI);
			if (!assetOperation.Success)
			{
				MJLog.LogError("UIConfig.json资源加载失败: {0}", filePath);
				return default;
			}
			string text = assetOperation.GetAsset<TextAsset>().text;
			assetOperation.Dispose();
			JObject configJson = JObject.Parse(text);
			return ParseUIConfigFromJObject(configJson);
		}
		catch (Exception ex)
		{
			MJLog.LogError("解析UIConfig.json失败: {0}", ex.Message);
			return default;
		}
	}

	private UIConfigData ParseUIConfigFromJObject(JObject configJson)
	{
		if (configJson == null)
		{
			return default;
		}
		UIConfigData result = default;
		if (configJson.get_Item("config") is JObject config)
		{
			result.config = ParseConfigSection(config);
		}
		if (configJson.get_Item("audioDefault") is JObject audioDefault)
		{
			result.audioDefault = ParseAudioDefaultSection(audioDefault);
		}
		if (configJson.get_Item("prefix") is JObject prefix)
		{
			result.prefix = ParsePrefixSection(prefix);
		}
		if (configJson.get_Item("memoryWeight") is JObject memoryWeight)
		{
			result.memoryWeight = ParseMemoryWeightSection(memoryWeight);
		}
		if (configJson.get_Item("pagesExtraProperty") is JObject pagesExtraProperty)
		{
			result.pagesExtraProperty = ParsePagesExtraPropertySection(pagesExtraProperty);
		}
		if (configJson.get_Item("auxiliary") is JArray auxiliary)
		{
			result.auxiliary = ParseAuxiliarySection(auxiliary);
		}
		if (configJson.get_Item("pages") is JObject pages)
		{
			result.pages = ParsePagesSection(pages);
		}
		return result;
	}

	private ConfigSection ParseConfigSection(JObject config)
	{
		ConfigSection result = default;
		JToken? jToken = config.get_Item("cullingMask");
		result.cullingMask = ((jToken != null) ? jToken.Value<int>() : 0);
		JToken? jToken2 = config.get_Item("fieldOfView");
		result.fieldOfView = ((jToken2 != null) ? jToken2.Value<float>() : 0f);
		JToken? jToken3 = config.get_Item("orthographic");
		result.orthographic = jToken3 != null && jToken3.Value<bool>();
		JToken? jToken4 = config.get_Item("orthographicSize");
		result.orthographicSize = ((jToken4 != null) ? jToken4.Value<float>() : 0f);
		JToken? jToken5 = config.get_Item("volumeMask");
		result.volumeMask = ((jToken5 != null) ? jToken5.Value<int>() : 0);
		return result;
	}

	private AudioDefaultSection ParseAudioDefaultSection(JObject audioDefault)
	{
		AudioDefaultSection result = default;
		JToken? jToken = audioDefault.get_Item("buttonClickAudio");
		result.buttonClickAudio = ((jToken != null) ? jToken.Value<string>() : null) ?? "";
		JToken? jToken2 = audioDefault.get_Item("buttonDoubleClickAudio");
		result.buttonDoubleClickAudio = ((jToken2 != null) ? jToken2.Value<string>() : null) ?? "";
		JToken? jToken3 = audioDefault.get_Item("buttonDownAudio");
		result.buttonDownAudio = ((jToken3 != null) ? jToken3.Value<string>() : null) ?? "";
		JToken? jToken4 = audioDefault.get_Item("buttonEnterAudio");
		result.buttonEnterAudio = ((jToken4 != null) ? jToken4.Value<string>() : null) ?? "";
		JToken? jToken5 = audioDefault.get_Item("buttonExitAudio");
		result.buttonExitAudio = ((jToken5 != null) ? jToken5.Value<string>() : null) ?? "";
		JToken? jToken6 = audioDefault.get_Item("buttonLongClickAudio");
		result.buttonLongClickAudio = ((jToken6 != null) ? jToken6.Value<string>() : null) ?? "";
		JToken? jToken7 = audioDefault.get_Item("buttonLongPressAudio");
		result.buttonLongPressAudio = ((jToken7 != null) ? jToken7.Value<string>() : null) ?? "";
		JToken? jToken8 = audioDefault.get_Item("panelBgmAudio");
		result.panelBgmAudio = ((jToken8 != null) ? jToken8.Value<string>() : null) ?? "";
		JToken? jToken9 = audioDefault.get_Item("panelCloseAudio");
		result.panelCloseAudio = ((jToken9 != null) ? jToken9.Value<string>() : null) ?? "";
		JToken? jToken10 = audioDefault.get_Item("panelOpenAudio");
		result.panelOpenAudio = ((jToken10 != null) ? jToken10.Value<string>() : null) ?? "";
		JToken? jToken11 = audioDefault.get_Item("toggleDownAudio");
		result.toggleDownAudio = ((jToken11 != null) ? jToken11.Value<string>() : null) ?? "";
		JToken? jToken12 = audioDefault.get_Item("toggleEnterAudio");
		result.toggleEnterAudio = ((jToken12 != null) ? jToken12.Value<string>() : null) ?? "";
		JToken? jToken13 = audioDefault.get_Item("toggleExitAudio");
		result.toggleExitAudio = ((jToken13 != null) ? jToken13.Value<string>() : null) ?? "";
		return result;
	}

	private PrefixSection ParsePrefixSection(JObject prefix)
	{
		PrefixSection result = default;
		JToken? jToken = prefix.get_Item("assetPathPrefix");
		result.assetPathPrefix = ((jToken != null) ? jToken.Value<string>() : null) ?? "";
		JToken? jToken2 = prefix.get_Item("luaPathPrefix");
		result.luaPathPrefix = ((jToken2 != null) ? jToken2.Value<string>() : null) ?? "";
		return result;
	}

	private MemoryWeightSection ParseMemoryWeightSection(JObject memoryWeight)
	{
		MemoryWeightSection result = default;
		JToken? jToken = memoryWeight.get_Item("PC");
		result.PC = ((jToken != null) ? jToken.Value<int>() : 0);
		JToken? jToken2 = memoryWeight.get_Item("PCLowMemory");
		result.PCLowMemory = ((jToken2 != null) ? jToken2.Value<int>() : 0);
		JToken? jToken3 = memoryWeight.get_Item("Mobile");
		result.Mobile = ((jToken3 != null) ? jToken3.Value<int>() : 0);
		JToken? jToken4 = memoryWeight.get_Item("MobileLowMemory");
		result.MobileLowMemory = ((jToken4 != null) ? jToken4.Value<int>() : 0);
		JToken? jToken5 = memoryWeight.get_Item("PageDefaultWeight");
		result.PageDefaultWeight = ((jToken5 != null) ? jToken5.Value<int>() : 30);
		JToken? jToken6 = memoryWeight.get_Item("SceneUIDefaultWeight");
		result.SceneUIDefaultWeight = ((jToken6 != null) ? jToken6.Value<int>() : 50);
		return result;
	}

	private PagesExtraPropertySection ParsePagesExtraPropertySection(JObject pagesExtraProperty)
	{
		PagesExtraPropertySection result = default;
		JToken? jToken = pagesExtraProperty.get_Item("controlHide");
		result.controlHide = jToken != null && jToken.Value<bool>();
		JToken? jToken2 = pagesExtraProperty.get_Item("controlMove");
		result.controlMove = jToken2 != null && jToken2.Value<bool>();
		JToken? jToken3 = pagesExtraProperty.get_Item("controlTime");
		result.controlTime = jToken3 != null && jToken3.Value<bool>();
		return result;
	}

	private List<AuxiliaryItem> ParseAuxiliarySection(JArray auxiliary)
	{
		List<AuxiliaryItem> list = new List<AuxiliaryItem>();
		foreach (JObject item2 in auxiliary)
		{
			AuxiliaryItem auxiliaryItem = default;
			JToken? jToken = item2.get_Item("auxiliaryName");
			auxiliaryItem.auxiliaryName = ((jToken != null) ? jToken.Value<string>() : null) ?? "";
			JToken? jToken2 = item2.get_Item("luaPath");
			auxiliaryItem.luaPath = ((jToken2 != null) ? jToken2.Value<string>() : null) ?? "";
			AuxiliaryItem item = auxiliaryItem;
			list.Add(item);
		}
		return list;
	}

	private Dictionary<string, PageConfig> ParsePagesSection(JObject pages)
	{
		Dictionary<string, PageConfig> dictionary = new Dictionary<string, PageConfig>();
		Type[] types = VirtualMachineManager.GetTypes(PageConfigMapTypesGetter.GroupId);
		foreach (Type type in types)
		{
			Attribute[] customAttributes = Attribute.GetCustomAttributes(type, inherit: true);
			PageConfig value = new PageConfig
			{
				csType = type
			};
			Attribute[] array = customAttributes;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] is CSPageAttribute cSPageAttribute)
				{
					value.name = cSPageAttribute.name;
					dictionary.Add(value.name, value);
				}
			}
		}
		foreach (JProperty item in pages.Properties())
		{
			if (item.Value is JObject jObject)
			{
				PageConfig value2 = new PageConfig
				{
					name = item.Name
				};
				JToken? jToken = jObject.get_Item("isShowBlackMask");
				value2.isShowBlackMask = jToken != null && jToken.Value<bool>();
				JToken? jToken2 = jObject.get_Item("cutinType");
				value2.cutinType = ((jToken2 != null) ? jToken2.Value<int>() : 0);
				JToken? jToken3 = jObject.get_Item("cutoutType");
				value2.cutoutType = ((jToken3 != null) ? jToken3.Value<int>() : 0);
				JToken? jToken4 = jObject.get_Item("blackMaskClosedCallBack");
				value2.blackMaskClosedCallBack = jToken4 != null && jToken4.Value<bool>();
				JToken? jToken5 = jObject.get_Item("layer");
				value2.order = ((jToken5 != null) ? jToken5.Value<int>() : 0);
				JToken? jToken6 = jObject.get_Item("memoryWeight");
				int memoryWeight = ((jToken6 != null) ? jToken6.Value<int>() : (-1));
				value2.memoryWeight = memoryWeight;
				JToken? jToken7 = jObject.get_Item("layerOrder");
				int layerOrder = ((jToken7 == null) ? 1 : jToken7.Value<int>());
				value2.layerOrder = (EUILayerOrder)layerOrder;
				ResConfig resConfig = default;
				JToken? jToken8 = jObject.get_Item("forceSync");
				resConfig.forceSync = jToken8 != null && jToken8.Value<bool>();
				JToken? jToken9 = jObject.get_Item("luaRelatePath");
				resConfig.luaRelatePath = "ui/pages/" + ((jToken9 != null) ? jToken9.Value<string>() : null);
				JToken? jToken10 = jObject.get_Item("assetRelateName");
				resConfig.assetRelateName = "UI/Pages/" + ((jToken10 != null) ? jToken10.Value<string>() : null) + ".prefab";
				ResConfig resConfig2 = resConfig;
				value2.resConfig = resConfig2;
				PageControlConfig pageControlConfig = default;
				JToken? jToken11 = jObject.get_Item("controlMove");
				pageControlConfig.controlMove = jToken11 != null && jToken11.Value<bool>();
				JToken? jToken12 = jObject.get_Item("controlTime");
				pageControlConfig.controlTime = jToken12 != null && jToken12.Value<bool>();
				JToken? jToken13 = jObject.get_Item("controlHide");
				pageControlConfig.controlHide = jToken13 != null && jToken13.Value<bool>();
				PageControlConfig control = pageControlConfig;
				value2.control = control;
				PageAudioConfig pageAudioConfig = default;
				JToken? jToken14 = jObject.get_Item("windowBGM");
				pageAudioConfig.bgm = ((jToken14 != null) ? jToken14.Value<string>() : null) ?? "";
				JToken? jToken15 = jObject.get_Item("windowCloseAudio");
				pageAudioConfig.closeAudio = ((jToken15 != null) ? jToken15.Value<string>() : null) ?? "";
				JToken? jToken16 = jObject.get_Item("windowOpenAudio");
				pageAudioConfig.openAudio = ((jToken16 != null) ? jToken16.Value<string>() : null) ?? "";
				JToken? jToken17 = jObject.get_Item("windowState");
				pageAudioConfig.state = ((jToken17 != null) ? jToken17.Value<string>() : null) ?? "";
				PageAudioConfig audio = pageAudioConfig;
				value2.audio = audio;
				JToken? jToken18 = jObject.get_Item("mode");
				switch (((jToken18 != null) ? jToken18.Value<string>() : null) ?? "")
				{
				case "coexist":
					value2.mode = EUIMode.Coexist;
					break;
				case "replace":
					value2.mode = EUIMode.Replace;
					value2.transition = EUITransition.Wait;
					break;
				case "replaceSwiftly":
					value2.mode = EUIMode.Replace;
					value2.transition = EUITransition.Swiftly;
					break;
				default:
					value2.mode = EUIMode.Exclusive;
					break;
				}
				JToken? jToken19 = jObject.get_Item("uiType");
				if ((((jToken19 != null) ? jToken19.Value<string>() : null) ?? "") == "freedom")
				{
					value2.group = EUIGroup.Freedom;
					value2.mode = EUIMode.Simple;
				}
				else
				{
					value2.group = EUIGroup.Stack;
				}
				JToken? jToken20 = jObject.get_Item("displayMode");
				string text = ((jToken20 != null) ? jToken20.Value<string>() : null) ?? "";
				switch (text.Trim())
				{
				case "sceneUI":
					value2.displayMode = EUIDisplay.SceneUI;
					break;
				case "halfScene":
					value2.displayMode = EUIDisplay.HalfScene;
					break;
				case "normal":
				case "fullScreen":
					value2.displayMode = EUIDisplay.Normal;
					break;
				default:
					value2.displayMode = EUIDisplay.HalfScene;
					break;
				}
				JToken? jToken21 = jObject.get_Item("BackRootMode");
				switch (((jToken21 != null) ? jToken21.Value<string>() : null) ?? "")
				{
				case "Default":
				case "":
					value2.backRootMode = EUIBackRoot.Default;
					break;
				case "Interrupt":
					value2.backRootMode = EUIBackRoot.Interrupt;
					break;
				default:
					value2.backRootMode = EUIBackRoot.Default;
					break;
				}
				if (dictionary.ContainsKey(item.Name))
				{
					value2.csType = dictionary.get_Item(item.Name).csType;
					dictionary.set_Item(item.Name, value2);
					m_bdMap.Add(item.Name, value2.csType);
				}
				else
				{
					value2.csType = typeof(LuaPage);
					dictionary.Add(item.Name, value2);
				}
			}
		}
		return dictionary;
	}
}
