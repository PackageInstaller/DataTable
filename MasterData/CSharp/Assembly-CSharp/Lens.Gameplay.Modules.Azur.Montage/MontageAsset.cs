using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
public class MontageAsset : ScriptableObject, ISerializationCallbackReceiver
{
	[NonSerialized]
	public Dictionary<string, UnityEngine.Object> path2Assets = new Dictionary<string, UnityEngine.Object>();

	public MontageData data;

	public List<UnityEngine.Object> assetList = new List<UnityEngine.Object>();

	public List<string> assetPathList = new List<string>();

	public bool AllAssetsLoaded => LoadState == EMontageAssetLoadState.Loaded;

	public EMontageAssetLoadState LoadState { get; private set; }

	public void OnBeforeSerialize()
	{
		assetList.Clear();
		assetPathList.Clear();
		foreach (KeyValuePair<string, UnityEngine.Object> path2Asset in path2Assets)
		{
			assetPathList.Add(path2Asset.Key);
			assetList.Add(path2Asset.Value);
		}
	}

	public void OnAfterDeserialize()
	{
		LoadState = EMontageAssetLoadState.None;
		path2Assets.Clear();
		for (int i = 0; i < assetList.Count; i++)
		{
			path2Assets.set_Item(assetPathList.get_Item(i), assetList.get_Item(i));
		}
	}

	public void LoadAssets()
	{
		if (LoadState == EMontageAssetLoadState.None)
		{
			LoadState = EMontageAssetLoadState.Loading;
			data.LoadAssets(path2Assets);
			CheckAllAssetsLoaded();
		}
	}

	public bool CheckAllAssetsLoaded()
	{
		if (LoadState == EMontageAssetLoadState.Loading && data.CheckAllAssetsLoaded())
		{
			LoadState = EMontageAssetLoadState.Loaded;
		}
		return AllAssetsLoaded;
	}
}
