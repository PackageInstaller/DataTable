using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public struct LodConfig
{
	private PartAsset.LodLv m_maxLod;

	private PartAsset.LodLv m_minLod;

	private bool m_useCustomMaxLod;

	public int preOffset { get; set; }

	public int afterOffset { get; set; }

	public PartAsset.LodLv maxLod
	{
		get
		{
			if (!m_useCustomMaxLod)
			{
				return AvatarLodUtility.QualityMaxLod;
			}
			return m_maxLod;
		}
	}

	public PartAsset.LodLv minLod => PartAsset.LodLv.lod2;

	public void SetIndividualMaxLod(PartAsset.LodLv maxLod)
	{
		m_useCustomMaxLod = true;
		m_maxLod = maxLod;
	}

	public PartAsset.LodLv Clamp(PartAsset.LodLv lod)
	{
		if (!Application.isPlaying)
		{
			return PartAsset.LodLv.lod0;
		}
		lod += preOffset;
		int num = Mathf.Clamp((int)lod, (int)maxLod, (int)minLod);
		if (afterOffset != 0)
		{
			num += afterOffset;
			num = Mathf.Clamp(num, 0, 2);
		}
		return (PartAsset.LodLv)num;
	}
}
[Serializable]
public class LODConfig
{
	public EPlatform platform;

	public LODIntervalHashList lodIntervals = new LODIntervalHashList();
}
