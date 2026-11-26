using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class DynamicOverlayLibrary : OverlayLibrary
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

	private void AddOverlayAssets(OverlayDataAsset[] overlays)
	{
		foreach (OverlayDataAsset overlay in overlays)
		{
			AddOverlayAsset(overlay);
		}
	}

	public override OverlayData InstantiateOverlay(string name)
	{
		OverlayData overlayData;
		try
		{
			overlayData = base.InstantiateOverlay(name);
		}
		catch
		{
			overlayData = null;
		}
		if (overlayData == null)
		{
			try
			{
				overlayData = base.InstantiateOverlay(name);
			}
			catch
			{
				overlayData = null;
			}
			if (overlayData == null)
			{
				throw new ResourceNotFoundException("dOverlayLibrary: Unable to find: " + name);
			}
		}
		return overlayData;
	}

	public override OverlayData InstantiateOverlay(int nameHash)
	{
		_ = Debug.isDebugBuild;
		OverlayData overlayData;
		try
		{
			overlayData = base.InstantiateOverlay(nameHash);
		}
		catch
		{
			overlayData = null;
		}
		if (overlayData == null)
		{
			try
			{
				overlayData = base.InstantiateOverlay(nameHash);
			}
			catch
			{
				overlayData = null;
			}
			if (overlayData == null)
			{
				throw new ResourceNotFoundException("dOverlayLibrary: Unable to find: " + nameHash);
			}
		}
		return overlayData;
	}

	public override OverlayData InstantiateOverlay(string name, Color color)
	{
		OverlayData overlayData;
		try
		{
			overlayData = base.InstantiateOverlay(name);
		}
		catch
		{
			overlayData = null;
		}
		if (overlayData == null)
		{
			try
			{
				overlayData = base.InstantiateOverlay(name);
			}
			catch
			{
				overlayData = null;
			}
			if (overlayData == null)
			{
				throw new ResourceNotFoundException("dOverlayLibrary: Unable to find: " + name);
			}
		}
		overlayData.colorData.color = color;
		return overlayData;
	}

	public override OverlayData InstantiateOverlay(int nameHash, Color color)
	{
		_ = Debug.isDebugBuild;
		OverlayData overlayData;
		try
		{
			overlayData = base.InstantiateOverlay(nameHash);
		}
		catch
		{
			overlayData = null;
		}
		if (overlayData == null)
		{
			try
			{
				overlayData = base.InstantiateOverlay(nameHash);
			}
			catch
			{
				overlayData = null;
			}
			if (overlayData == null)
			{
				throw new ResourceNotFoundException("dOverlayLibrary: Unable to find: " + nameHash);
			}
		}
		overlayData.colorData.color = color;
		return overlayData;
	}

	public string GetOriginatingAssetBundle(string overlayName)
	{
		string text = "";
		if (assetBundlesUsedDict.Count > 0)
		{
			foreach (KeyValuePair<string, List<string>> item in assetBundlesUsedDict)
			{
				if (item.Value.Contains(overlayName))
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
