using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUSkinInstancing;

public class GPUSkinLodAsset : ScriptableObject
{
	public int lodLevel;

	public string skeletonLayoutHash;

	public List<GPUSkinMeshGroup> meshGroups;

	public bool IsValid(int expectedLodLevel, string expectedSkeletonLayoutHash)
	{
		if (lodLevel != expectedLodLevel || !string.Equals(skeletonLayoutHash, expectedSkeletonLayoutHash, StringComparison.Ordinal) || meshGroups == null || meshGroups.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < meshGroups.Count; i++)
		{
			GPUSkinMeshGroup gPUSkinMeshGroup = meshGroups.get_Item(i);
			if (string.IsNullOrEmpty(gPUSkinMeshGroup.rendererKey) || !gPUSkinMeshGroup.mesh || gPUSkinMeshGroup.materials == null)
			{
				return false;
			}
			for (int j = 0; j < gPUSkinMeshGroup.materials.Length; j++)
			{
				if (!gPUSkinMeshGroup.materials[j])
				{
					return false;
				}
			}
		}
		return true;
	}
}
