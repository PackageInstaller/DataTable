using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class DynamicSlotLibrary : SlotLibrary
{
	public bool dynamicallyAddFromResources = true;

	[Tooltip("Limit the Resources search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesFolderPath = "";

	public bool dynamicallyAddFromAssetBundles;

	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundleNamesToSearch = "";

	public Dictionary<string, List<string>> assetBundlesUsedDict = new Dictionary<string, List<string>>();

	[NonSerialized]
	[HideInInspector]
	public bool downloadAssetsEnabled = true;

	public void Start()
	{
		if (Application.isPlaying)
		{
			assetBundlesUsedDict.Clear();
		}
	}

	private void OnDestroy()
	{
	}

	public void ClearEditorAddedAssets()
	{
	}

	private void AddSlotAssets(SlotDataAsset[] slots)
	{
		foreach (SlotDataAsset slot in slots)
		{
			AddSlotAsset(slot);
		}
	}

	public override SlotData InstantiateSlot(string name)
	{
		SlotData slotData;
		try
		{
			slotData = base.InstantiateSlot(AvatarUtils.StringToHash(name));
		}
		catch
		{
			slotData = null;
		}
		if (slotData == null)
		{
			try
			{
				slotData = base.InstantiateSlot(name);
			}
			catch
			{
				slotData = null;
			}
			if (slotData == null)
			{
				throw new ResourceNotFoundException("dSlotLibrary (211): Unable to find: " + name);
			}
		}
		return slotData;
	}

	public override SlotData InstantiateSlot(int nameHash)
	{
		SlotData slotData;
		try
		{
			slotData = base.InstantiateSlot(nameHash);
		}
		catch
		{
			slotData = null;
		}
		if (slotData == null)
		{
			try
			{
				slotData = base.InstantiateSlot(nameHash);
			}
			catch
			{
				slotData = null;
			}
			if (slotData == null)
			{
				throw new ResourceNotFoundException("dSlotLibrary: Unable to find: " + nameHash);
			}
		}
		return slotData;
	}

	public override SlotData InstantiateSlot(string name, List<OverlayData> overlayList)
	{
		SlotData slotData;
		try
		{
			slotData = base.InstantiateSlot(name);
		}
		catch
		{
			slotData = null;
		}
		if (slotData == null)
		{
			try
			{
				slotData = base.InstantiateSlot(name);
			}
			catch
			{
				slotData = null;
			}
			if (slotData == null)
			{
				throw new ResourceNotFoundException("dSlotLibrary: Unable to find: " + name);
			}
		}
		slotData.SetOverlayList(overlayList);
		return slotData;
	}

	public override SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList)
	{
		SlotData slotData;
		try
		{
			slotData = base.InstantiateSlot(nameHash);
		}
		catch
		{
			slotData = null;
		}
		if (slotData == null)
		{
			try
			{
				slotData = base.InstantiateSlot(nameHash);
			}
			catch
			{
				slotData = null;
			}
			if (slotData == null)
			{
				throw new ResourceNotFoundException("dSlotLibrary: Unable to find: " + nameHash);
			}
		}
		slotData.SetOverlayList(overlayList);
		return slotData;
	}

	public string GetOriginatingAssetBundle(string slotName)
	{
		string text = "";
		if (assetBundlesUsedDict.Count > 0)
		{
			foreach (KeyValuePair<string, List<string>> item in assetBundlesUsedDict)
			{
				if (item.Value.Contains(slotName) || item.Value.Contains(slotName.Replace("_Slot", "")))
				{
					text = item.Key;
					break;
				}
			}
		}
		if (text == "")
		{
			if (!Debug.isDebugBuild)
			{
			}
		}
		else
		{
			_ = Debug.isDebugBuild;
		}
		return text;
	}
}
