using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Gameplay.World.DensityLevelMarker.Runtime;
using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public class NpcOverrideDensityLevelData : IClass
{
	private Dictionary<DensityLevelMarkerData.EDensityOverrideSource, int> m_OverrideSourcesMap;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public static NpcOverrideDensityLevelData Create()
	{
		NpcOverrideDensityLevelData npcOverrideDensityLevelData = ClassManager.Get<NpcOverrideDensityLevelData>();
		npcOverrideDensityLevelData.m_OverrideSourcesMap = AzurCollectionPool<Dictionary<DensityLevelMarkerData.EDensityOverrideSource, int>, KeyValuePair<DensityLevelMarkerData.EDensityOverrideSource, int>>.Get();
		return npcOverrideDensityLevelData;
	}

	public static void Release(NpcOverrideDensityLevelData data)
	{
		ClassManager.Free(data);
	}

	public void OnReset()
	{
		if (m_OverrideSourcesMap != null)
		{
			AzurCollectionPool<Dictionary<DensityLevelMarkerData.EDensityOverrideSource, int>, KeyValuePair<DensityLevelMarkerData.EDensityOverrideSource, int>>.Release(m_OverrideSourcesMap);
			m_OverrideSourcesMap = null;
		}
	}

	public void AddSource(DensityLevelMarkerData.EDensityOverrideSource source)
	{
		if (m_OverrideSourcesMap.ContainsKey(source))
		{
			m_OverrideSourcesMap.get_Item(source)++;
		}
		else
		{
			m_OverrideSourcesMap.Add(source, 1);
		}
	}

	public void RemoveSource(DensityLevelMarkerData.EDensityOverrideSource source)
	{
		if (m_OverrideSourcesMap.ContainsKey(source))
		{
			m_OverrideSourcesMap.get_Item(source)--;
			if (m_OverrideSourcesMap.get_Item(source) <= 0)
			{
				m_OverrideSourcesMap.Remove(source);
			}
		}
	}

	public bool IsOverriding()
	{
		return m_OverrideSourcesMap.Count > 0;
	}
}
