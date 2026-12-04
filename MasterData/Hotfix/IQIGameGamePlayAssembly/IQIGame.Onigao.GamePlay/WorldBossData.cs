using System.Collections.Generic;
using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class WorldBossData
{
	public int bossCid;

	public int affix;

	public int level;

	public CfgWorldBossEvent cfgWorldBossEvent => TableCenter.worldBossEvent.Get(bossCid);

	public CfgWorldBossEventAffixGroup cfgWorldBossAffixGroup => TableCenter.worldBossEventAffixGroup.Get(affix);

	public static WorldBossData Create(WorldBossDataPOD worldBossDataPOD)
	{
		WorldBossData worldBossData = new WorldBossData();
		worldBossData.Sync(worldBossDataPOD);
		return worldBossData;
	}

	public void Sync(WorldBossDataPOD worldBossDataPOD)
	{
		bossCid = worldBossDataPOD.bossCid;
		affix = worldBossDataPOD.affix;
		level = worldBossDataPOD.level;
	}

	public List<int> EffectiveAffixes()
	{
		HashSet<int> hashSet = new HashSet<int>();
		CfgWorldBossEventAffixGroup cfgWorldBossEventAffixGroup = TableCenter.worldBossEventAffixGroup.Get(affix);
		for (int i = 0; i < cfgWorldBossEventAffixGroup.AffixLv.Count; i++)
		{
			int num = cfgWorldBossEventAffixGroup.AffixLv.get_Item(i);
			if (level >= num && cfgWorldBossEventAffixGroup.AffixSkill.get_Item(i) > 0)
			{
				hashSet.Add(cfgWorldBossEventAffixGroup.AffixSkill.get_Item(i));
			}
		}
		List<int> list = hashSet.ToList();
		list.Sort();
		return list;
	}

	public List<int> GetLevelWeekIds()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in TableCenter.monsterTeamGroup.Get(cfgWorldBossEvent.MonsterTeamGroup).MonsterTeamID)
		{
			foreach (int item2 in TableCenter.monsterTeam.Get(item).MonsterId)
			{
				if (item2 > 0)
				{
					CfgMonster cfgMonster = TableCenter.monster.Get(item2);
					if (cfgMonster != null)
					{
						hashSet.UnionWith(cfgMonster.WeakType);
					}
				}
			}
		}
		List<int> list = hashSet.ToList();
		list.Sort();
		return list;
	}

	public float PowerCoefficient()
	{
		return cfgWorldBossEvent.PowerGrowthUP * (float)(level - 1) + 1f;
	}
}
