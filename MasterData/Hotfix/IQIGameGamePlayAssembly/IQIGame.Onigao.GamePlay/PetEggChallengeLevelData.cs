using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PetEggChallengeLevelData : IReusableClass
{
	public int cfgCid { get; private set; }

	public CfgPetEggChallengeLevel cfgInfo => TableCenter.petEggChallengeLevel.Get(cfgCid);

	public uint MaxStore => 5u;

	public PetEggChallengeLevelData Update(int cid)
	{
		cfgCid = cid;
		return this;
	}

	public bool IsUnlock()
	{
		return ConditionSystemUtil.Check(cfgInfo.Unlock).Item1;
	}

	public List<int> GetLevelWeekIds()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in TableCenter.monsterTeamGroup.Get(cfgInfo.MonsterTeamGroup).MonsterTeamID)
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

	public void OnReset()
	{
		cfgCid = 0;
	}
}
