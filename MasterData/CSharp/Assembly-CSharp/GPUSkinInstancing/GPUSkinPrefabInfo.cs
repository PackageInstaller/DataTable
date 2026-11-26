using System.Collections.Generic;
using UnityEngine;

namespace GPUSkinInstancing;

public class GPUSkinPrefabInfo : ScriptableObject
{
	public const int CurrentSkeletonLayoutVersion = 1;

	public const int CurrentLodAssetVersion = 1;

	public List<GPUSkinLodAssetInfo> lodAssetInfos;

	public List<GPUSkinMeshGroup> meshGroup;

	public List<GPUSkinLodMeshGroupInfo> lodInfos;

	public int lodAssetVersion;

	public int defaultLodLevel = -1;

	public int skeletonLayoutVersion;

	public string skeletonLayoutHash;

	public bool HasLodAssetInfos
	{
		get
		{
			if (lodAssetInfos != null)
			{
				return lodAssetInfos.Count != 0;
			}
			return false;
		}
	}

	public bool IsValid()
	{
		if (HasLodAssetInfos)
		{
			return lodAssetVersion == 1;
		}
		if (meshGroup != null && meshGroup.Count != 0)
		{
			return true;
		}
		if (lodInfos == null)
		{
			return false;
		}
		for (int i = 0; i < lodInfos.Count; i++)
		{
			GPUSkinLodMeshGroupInfo gPUSkinLodMeshGroupInfo = lodInfos.get_Item(i);
			if (gPUSkinLodMeshGroupInfo?.meshGroups != null && gPUSkinLodMeshGroupInfo.meshGroups.Count != 0)
			{
				return true;
			}
		}
		return false;
	}
}
