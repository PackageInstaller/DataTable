using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Framework.UI;

public class LTextColorStyleHelper
{
	private AssetOperation m_assetOperation;

	private Dictionary<string, LTextColorStyle> m_dic;

	private const string path = "UI/ColorStyle/ast_conf.asset";

	public LTextColorStyleHelper()
	{
		m_dic = new Dictionary<string, LTextColorStyle>();
	}

	private bool LoadColorStyle()
	{
		bool result = false;
		switch (Define.projectType)
		{
		case EProjectType.Editor:
			result = LoadColorStyle_Editor();
			break;
		case EProjectType.Bundle:
			result = LoadColorStyle_Bundle();
			break;
		}
		return result;
	}

	private bool LoadColorStyle_Bundle()
	{
		m_dic.Clear();
		m_assetOperation.Dispose();
		m_assetOperation = AssetManager.Instance.LoadAssetSync<ResourceTogetherData>("UI/ColorStyle/ast_conf.asset", EAssetOperationModule.UI);
		bool success = m_assetOperation.Success;
		if (success)
		{
			ResourceTogetherData asset = m_assetOperation.GetAsset<ResourceTogetherData>();
			for (int i = 0; i < asset.keys.Length; i++)
			{
				string text = asset.keys[i];
				int num = text.LastIndexOf('/');
				int num2 = text.IndexOf('.', num + 1);
				if (num2 < 0)
				{
					num2 = text.Length;
				}
				text = text.Substring(num + 1, num2 - num - 1);
				m_dic.Add(text, asset.values[i] as LTextColorStyle);
			}
		}
		else
		{
			m_assetOperation.Dispose();
		}
		return success;
	}

	private bool LoadColorStyle_Editor()
	{
		if (Application.isPlaying)
		{
			m_dic.Clear();
		}
		return true;
	}

	public LTextColorStyle GetTextColorStyle(string colorStyleName)
	{
		LTextColorStyle value = null;
		EProjectType projectType = Define.projectType;
		if (projectType != EProjectType.Editor && projectType == EProjectType.Bundle)
		{
			LoadColorStyle();
			string key = "ast_colorstyle_" + colorStyleName;
			m_dic.TryGetValue(key, out value);
		}
		return value;
	}

	public void OnDestroy()
	{
		m_dic.Clear();
		m_assetOperation.Dispose();
	}
}
