using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[CreateAssetMenu(fileName = "ast_partIndexer.asset", menuName = "CreateCustomAsset/捏人/生成PartIndexer", order = 0)]
public class PartIndexer : ScriptableObject, ISerializationCallbackReceiver, IPartIndexer
{
	private static PartIndexer theIndexer = null;

	public static string addressablePath = "Assets/ResourcesAssets/Character/ast_partIndexer.asset";

	public static string baseResourcesAssetPath = "Assets/ResourcesAssets/";

	private static AssetOperation m_AssetsHandler;

	public static string partPath = "Assets/ResourcesAssets/Character/Part/";

	public static string relativePartPath = "Character/Part/";

	public static string baseBodyPath = "Assets/ResourcesAssets/Character/Body/";

	public List<BodyBoneAssetItem> baseBoneItems = new List<BodyBoneAssetItem>();

	private string[] m_editorRuntimePartArray;

	public List<PartAssetItem> partItems = new List<PartAssetItem>();

	public Dictionary<string, List<PartAssetItem>> lodGroupDict = new Dictionary<string, List<PartAssetItem>>();

	private static ProfilerMarker UpdateDescPartAssetItemPM = new ProfilerMarker("UpdateDescPartAssetItem");

	private static ProfilerMarker UpdateDescPartAssetItem2PM = new ProfilerMarker("UpdateDescPartAssetItem2");

	private static ProfilerMarker UpdateDescPartAssetItem3PM = new ProfilerMarker("UpdateDescPartAssetItem3");

	private static ProfilerMarker UpdateDescPartAssetItem4PM = new ProfilerMarker("UpdateDescPartAssetItem4");

	public static PartIndexer Instance
	{
		get
		{
			if (theIndexer == null)
			{
				if (Application.isPlaying && Define.projectType == EProjectType.Bundle)
				{
					m_AssetsHandler = AssetManager.Instance.LoadAssetSync<PartIndexer>(addressablePath, EAssetOperationModule.Battle);
					if (m_AssetsHandler.IsDone)
					{
						theIndexer = m_AssetsHandler.GetAsset<PartIndexer>();
					}
					else
					{
						Debug.LogError("Dont has Character/ast_partIndexer.asset");
					}
				}
				if (theIndexer == null)
				{
					return null;
				}
				theIndexer.UpdateDescPartAssetItem();
				theIndexer.UpdatePartDict();
			}
			return theIndexer;
		}
	}

	public string[] GetDirectoryFiles(string dir, string pattern)
	{
		string[] result = Array.Empty<string>();
		if (Directory.Exists(dir))
		{
			result = ((pattern == null) ? Directory.GetFiles(dir) : Directory.GetFiles(dir, pattern));
		}
		return result;
	}

	public void UpdatePartDict()
	{
		lodGroupDict.Clear();
		for (int i = 0; i < partItems.Count; i++)
		{
			PartAssetItem partAssetItem = partItems.get_Item(i);
			if (partAssetItem == null)
			{
				continue;
			}
			if (!lodGroupDict.TryGetValue(partAssetItem.partName, out var value))
			{
				value = new List<PartAssetItem> { partAssetItem };
				lodGroupDict.Add(partAssetItem.partName, value);
				continue;
			}
			bool flag = false;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (partAssetItem.lodLv > value.get_Item(num).lodLv)
				{
					value.Insert(num + 1, partAssetItem);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				value.Insert(0, partAssetItem);
			}
		}
	}

	public void UpdatePartList()
	{
		partItems.Clear();
		foreach (KeyValuePair<string, List<PartAssetItem>> item in lodGroupDict)
		{
			foreach (PartAssetItem item2 in item.Value)
			{
				partItems.Add(item2);
			}
		}
	}

	public List<PartAssetItem> GetPartLodGroup(string partName)
	{
		lodGroupDict.TryGetValue(partName, out var value);
		return value;
	}

	public PartAsset.LodLv GetBottomLod(string partName)
	{
		if (lodGroupDict.TryGetValue(partName, out var value) && value.Count > 0)
		{
			return value.get_Item(value.Count - 1).lodLv;
		}
		return PartAsset.LodLv.lod0;
	}

	public PartAssetItem GetPartAssetItem(string partName, PartAsset.LodLv lodLv)
	{
		if (lodGroupDict.TryGetValue(partName, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).lodLv == lodLv)
				{
					return value.get_Item(i);
				}
			}
		}
		return null;
	}

	private PartAssetItem EditorGetDescPartAssetItem(string partName, PartAsset.LodLv lodLv, bool isLodSuffix)
	{
		return null;
	}

	public void UpdateDescPartAssetItem()
	{
	}

	public PartAssetItem GetDescPartAssetItem(string partName, PartAsset.LodLv lodLv, bool isLodSuffix = true)
	{
		if (Application.isPlaying && lodGroupDict.TryGetValue(partName, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).lodLv >= lodLv)
				{
					return value.get_Item(i);
				}
			}
			if (lodLv == PartAsset.LodLv.extramobile)
			{
				return GetDescPartAssetItem(partName, PartAsset.LodLv.extra);
			}
			if (value.Count > 0)
			{
				List<PartAssetItem> list = value;
				return list.get_Item(list.Count - 1);
			}
		}
		return null;
	}

	public void AddPartAssetItem(PartAsset partAsset)
	{
	}

	public void RemovePartAssetItem(PartAssetItem partAsset)
	{
	}

	public bool HasBodyBoneAsset(string raceType)
	{
		for (int i = 0; i < baseBoneItems.Count; i++)
		{
			if (baseBoneItems.get_Item(i).raceType == raceType)
			{
				return true;
			}
		}
		return false;
	}

	public int FindIndexBodyBoneAsset(string raceType)
	{
		for (int i = 0; i < baseBoneItems.Count; i++)
		{
			if (baseBoneItems.get_Item(i).raceType == raceType)
			{
				return i;
			}
		}
		return -1;
	}

	public void AddBodyBoneAsset(BodyBoneAsset item)
	{
		int num = FindIndexBodyBoneAsset(item.raceType);
		if (num == -1)
		{
			baseBoneItems.Add(new BodyBoneAssetItem(item.name, item));
		}
		else
		{
			baseBoneItems.get_Item(num).UpdateItem(item);
		}
	}

	public BodyBoneAsset GetBodyBoneAsset(string raceType)
	{
		for (int i = 0; i < baseBoneItems.Count; i++)
		{
			if (baseBoneItems.get_Item(i).raceType == raceType)
			{
				return baseBoneItems.get_Item(i).GetItem() as BodyBoneAsset;
			}
		}
		return null;
	}

	public void ReleaseBodyBoneAsset(string raceType)
	{
		for (int i = 0; i < baseBoneItems.Count; i++)
		{
			if (baseBoneItems.get_Item(i).raceType == raceType)
			{
				baseBoneItems.get_Item(i).ReleaseItem();
			}
		}
	}

	public void Sort()
	{
	}

	public void PathT2S()
	{
	}

	public void OnBeforeSerialize()
	{
		UpdatePartList();
	}

	public void OnAfterDeserialize()
	{
		UpdatePartDict();
	}
}
