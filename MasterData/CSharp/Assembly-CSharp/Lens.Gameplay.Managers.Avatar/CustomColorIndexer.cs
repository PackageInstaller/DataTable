using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[CreateAssetMenu(fileName = "ast_colorIndexer", menuName = "CreateCustomAsset/角色/自定义颜色引用")]
public class CustomColorIndexer : ScriptableObject, ISerializationCallbackReceiver
{
	public static string assetPath = "Character/ast_colorIndexer.asset";

	public static string collectionBasePath = "Assets/ResourcesAssets/Character/Color";

	private static CustomColorIndexer theIndexer = null;

	[NonReorderable]
	public List<ColorItem> m_colorList = new List<ColorItem>();

	public Dictionary<string, ColorItem> m_colorDict = new Dictionary<string, ColorItem>();

	public static CustomColorIndexer Instance
	{
		get
		{
			if (theIndexer == null)
			{
				if (Singleton<AvatarManager>.isInstanced)
				{
					AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ScriptableObject>(assetPath, EAssetOperationModule.World);
					if (assetOperation.Success)
					{
						theIndexer = assetOperation.GetAsset<CustomColorIndexer>();
					}
					else
					{
						Debug.LogError("Dont has Character/CustomColorIndexer.asset");
					}
				}
				if (theIndexer == null)
				{
					return null;
				}
			}
			return theIndexer;
		}
	}

	public bool HasColor(string colorName)
	{
		if (m_colorDict.ContainsKey(colorName))
		{
			return !m_colorDict.ContainsKey(colorName).IsNull();
		}
		return false;
	}

	public CustomColorData GetColorData(string colorName)
	{
		if (m_colorDict.ContainsKey(colorName))
		{
			return m_colorDict.get_Item(colorName).GetItem().colorData;
		}
		return null;
	}

	public void AddColorData(CustomColorDataSO so)
	{
		if (!m_colorDict.ContainsKey(so.name))
		{
			m_colorDict.Add(so.name, new ColorItem(so));
		}
		else
		{
			m_colorDict.get_Item(so.name).SetItem(so);
		}
	}

	public void RemoveColorData(string colorName)
	{
		if (m_colorDict.ContainsKey(colorName))
		{
			m_colorDict.Remove(colorName);
		}
	}

	public List<ColorItem> UpdateList()
	{
		m_colorList.Clear();
		foreach (ColorItem value in m_colorDict.Values)
		{
			if (value != null)
			{
				m_colorList.Add(value);
			}
		}
		return m_colorList;
	}

	public void UpdateDict()
	{
		m_colorDict.Clear();
		for (int i = 0; i < m_colorList.Count; i++)
		{
			if (m_colorList.get_Item(i) != null)
			{
				m_colorDict.Add(m_colorList.get_Item(i).name, m_colorList.get_Item(i));
			}
		}
	}

	public void OnBeforeSerialize()
	{
		UpdateList();
	}

	public void OnAfterDeserialize()
	{
		UpdateDict();
	}
}
