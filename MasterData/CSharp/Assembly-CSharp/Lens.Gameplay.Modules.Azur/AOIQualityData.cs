using System.Collections.Generic;
using Gameplay.World.DensityLevelMarker.Runtime;

namespace Lens.Gameplay.Modules.Azur;

public struct AOIQualityData
{
	public int visibleRange;

	public int enemyVisibleRange;

	public int invisibleTime;

	public int invisibleHeight;

	public DensityLevelMarkerData.EDensitySettingLevel npcLevel;

	public Dictionary<EAOICheckType, SingleQualityData> qualityDataDict;

	public bool ignoreCondCheck;

	public int kiboMonsterMaxLODLv;

	public int worldItemMaxLODLv;

	public int humanoidNPCMaxLODLv;

	public AOIQualityData(AOIQualityAgent agent)
	{
		visibleRange = agent.AOIVisibleRange;
		enemyVisibleRange = agent.EnemyVisibleRange;
		invisibleTime = agent.InvisibleDist;
		invisibleHeight = agent.InvisibleHeight;
		npcLevel = agent.NpcDensityLevel;
		ignoreCondCheck = false;
		qualityDataDict = new Dictionary<EAOICheckType, SingleQualityData>();
		for (EAOICheckType eAOICheckType = EAOICheckType.ImportantMonster; eAOICheckType < EAOICheckType.Max; eAOICheckType++)
		{
			qualityDataDict.set_Item(eAOICheckType, new SingleQualityData
			{
				range = visibleRange,
				height = invisibleHeight
			});
		}
		kiboMonsterMaxLODLv = 0;
		worldItemMaxLODLv = 0;
		humanoidNPCMaxLODLv = 0;
	}

	public AOIQualityData(AOIQualityData other)
	{
		visibleRange = other.visibleRange;
		enemyVisibleRange = other.enemyVisibleRange;
		invisibleTime = other.invisibleTime;
		invisibleHeight = other.invisibleHeight;
		npcLevel = other.npcLevel;
		ignoreCondCheck = other.ignoreCondCheck;
		qualityDataDict = new Dictionary<EAOICheckType, SingleQualityData>();
		if (other.qualityDataDict != null)
		{
			foreach (KeyValuePair<EAOICheckType, SingleQualityData> item in other.qualityDataDict)
			{
				qualityDataDict.set_Item(item.Key, item.Value);
			}
		}
		else
		{
			for (EAOICheckType eAOICheckType = EAOICheckType.ImportantMonster; eAOICheckType < EAOICheckType.Max; eAOICheckType++)
			{
				qualityDataDict.set_Item(eAOICheckType, new SingleQualityData
				{
					range = visibleRange,
					height = invisibleHeight
				});
			}
		}
		kiboMonsterMaxLODLv = other.kiboMonsterMaxLODLv;
		worldItemMaxLODLv = other.worldItemMaxLODLv;
		humanoidNPCMaxLODLv = other.humanoidNPCMaxLODLv;
	}

	public void InitDefQualityDict()
	{
		qualityDataDict = new Dictionary<EAOICheckType, SingleQualityData>();
		for (EAOICheckType eAOICheckType = EAOICheckType.ImportantMonster; eAOICheckType < EAOICheckType.Max; eAOICheckType++)
		{
			qualityDataDict.set_Item(eAOICheckType, new SingleQualityData
			{
				range = visibleRange,
				height = invisibleHeight
			});
		}
	}

	public void SetSingleQualityData(EAOICheckType checkType, in SingleQualityData data)
	{
		if (qualityDataDict == null)
		{
			qualityDataDict = new Dictionary<EAOICheckType, SingleQualityData>();
		}
		qualityDataDict.set_Item(checkType, data);
	}

	public void SetLODLvData(int kiboMonsterMaxLODLv, int worldItemMaxLODLv, int humanoidNPCMaxLODLv)
	{
		this.kiboMonsterMaxLODLv = kiboMonsterMaxLODLv;
		this.worldItemMaxLODLv = worldItemMaxLODLv;
		this.humanoidNPCMaxLODLv = humanoidNPCMaxLODLv;
	}

	public override string ToString()
	{
		return $"[{visibleRange}][{enemyVisibleRange}][{invisibleTime}][{invisibleHeight}][{npcLevel}][{ignoreCondCheck}]";
	}
}
