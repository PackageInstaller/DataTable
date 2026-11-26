using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.I18NManager;

namespace Lens.Framework.UI;

public class LTextStaticTextHelper
{
	private string CurStaticLanguage = string.Empty;

	private static LTextStaticTextHelper s_sharedInstance;

	private AssetOperation m_assetOperation;

	private Dictionary<string, string> m_dic;

	private bool m_needsReloading = true;

	public static bool OpenCheckStaticTextTranslateKeyConfig = true;

	public LTextShowTextKeyTool m_showTextKeyTool = new LTextShowTextKeyTool();

	public static LTextStaticTextHelper Instance
	{
		get
		{
			if (s_sharedInstance == null)
			{
				s_sharedInstance = new LTextStaticTextHelper();
			}
			return s_sharedInstance;
		}
	}

	public void SetNeedsReloading()
	{
		if (CurStaticLanguage != I18NManager.CurLanguageTag)
		{
			m_needsReloading = true;
		}
	}

	private void InitializeDic(LTextStaticTextConfig asset)
	{
		if (m_dic != null)
		{
			m_dic.Clear();
		}
		else
		{
			m_dic = new Dictionary<string, string>(asset.list.Count);
		}
		foreach (StaticTextKeyPair item in asset.list)
		{
			if (m_dic.ContainsKey(item.key))
			{
				MJLog.LogError("LTextStaticTextHelper InitializeDic error: {0}", item.key);
			}
			else
			{
				m_dic.Add(item.key, item.value);
			}
		}
	}

	public void LoadStaticText(string switchLang = null)
	{
		if (string.IsNullOrEmpty(switchLang))
		{
			switchLang = I18NManager.CurLanguageTag;
		}
		if (switchLang.Equals(CurStaticLanguage))
		{
			return;
		}
		CurStaticLanguage = switchLang;
		EProjectType projectType = Define.projectType;
		if (projectType != EProjectType.Editor && projectType == EProjectType.Bundle)
		{
			m_assetOperation.Dispose();
			string address = "Assets/ResourcesLang/" + switchLang + "/UI/StaticText/ast_staticTextKeyConfig.asset";
			m_assetOperation = AssetManager.Instance.LoadAssetSync<LTextStaticTextConfig>(address, EAssetOperationModule.UI);
			if (m_assetOperation.Success)
			{
				InitializeDic(m_assetOperation.GetAsset<LTextStaticTextConfig>());
			}
		}
	}

	public string GetStaticText(string key)
	{
		if (string.IsNullOrEmpty(key) || m_dic == null)
		{
			return string.Empty;
		}
		m_dic.TryGetValue(key, out var value);
		return value;
	}

	public static bool TextNeedTrans(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		for (int i = 0; i < text.Length; i++)
		{
			char c = text.get_Chars(i);
			if (c >= '一' && c <= '鿿')
			{
				return true;
			}
		}
		return false;
	}

	public void ReplaceStaticText(string key, string replace)
	{
		if (m_dic.ContainsKey(key))
		{
			m_dic.set_Item(key, replace);
		}
	}
}
