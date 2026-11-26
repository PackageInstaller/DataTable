using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class OfflineTag_MobileSkipLOD : MonoBehaviour, IOfflineTag
{
	public List<OfflineTag_MobileSkipLODData> skipLODDatas = new List<OfflineTag_MobileSkipLODData>();

	public void InitCollectData()
	{
		if (skipLODDatas == null)
		{
			skipLODDatas = new List<OfflineTag_MobileSkipLODData>();
		}
		LODGroup[] componentsInChildren = GetComponentsInChildren<LODGroup>(includeInactive: true);
		Dictionary<LODGroup, bool> dictionary = new Dictionary<LODGroup, bool>();
		foreach (OfflineTag_MobileSkipLODData skipLODData in skipLODDatas)
		{
			if (skipLODData.lodGroup != null)
			{
				dictionary.set_Item(skipLODData.lodGroup, skipLODData.skipOnMobile);
			}
		}
		skipLODDatas.Clear();
		LODGroup[] array = componentsInChildren;
		foreach (LODGroup lODGroup in array)
		{
			if (lODGroup == null || lODGroup.lodCount <= 0)
			{
				continue;
			}
			LOD[] lODs = lODGroup.GetLODs();
			bool flag = false;
			for (int j = 0; j < lODs.Length; j++)
			{
				Renderer[] renderers = lODs[j].renderers;
				for (int k = 0; k < renderers.Length; k++)
				{
					if (renderers[k] == null)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				dictionary.TryGetValue(lODGroup, out var value);
				skipLODDatas.Add(new OfflineTag_MobileSkipLODData
				{
					lodGroup = lODGroup,
					skipOnMobile = value
				});
			}
		}
	}

	public bool ShouldSkipOnMobile(LODGroup lodGroup)
	{
		if (skipLODDatas == null)
		{
			return false;
		}
		foreach (OfflineTag_MobileSkipLODData skipLODData in skipLODDatas)
		{
			if (skipLODData.lodGroup == lodGroup)
			{
				return skipLODData.skipOnMobile;
			}
		}
		return false;
	}
}
