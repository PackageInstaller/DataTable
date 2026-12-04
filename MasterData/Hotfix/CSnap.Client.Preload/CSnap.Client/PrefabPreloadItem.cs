using System;
using CSnap.Framework.PrefabPool;

namespace CSnap.Client;

[Serializable]
public class PrefabPreloadItem
{
	public string prefabPath;

	public RecycleType recycleType;

	public int preloadCount;

	public AssetType assetType;
}
