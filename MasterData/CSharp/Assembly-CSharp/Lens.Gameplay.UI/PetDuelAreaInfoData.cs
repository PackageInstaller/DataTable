using System.Collections.Generic;
using Protocal.Cs;
using Unity.Mathematics;

namespace Lens.Gameplay.UI;

public class PetDuelAreaInfoData
{
	public int id;

	public int exp = -1;

	public int lvl = -1;

	public Dictionary<int, bool> gotLvlReward = new Dictionary<int, bool>();

	public int lastExp = -1;

	public int lastLvl = -1;

	public void UpdateServerData(PetDuelAreaInfo serverData)
	{
		int num = exp;
		int num2 = lvl;
		id = (int)serverData.id;
		exp = (int)serverData.exp;
		lvl = (int)serverData.lvl;
		lastExp = ((num != -1) ? num : exp);
		lastLvl = ((num2 != -1) ? num2 : lvl);
		gotLvlReward.Clear();
		if (serverData.gotLvlRewards != null)
		{
			uint[] gotLvlRewards = serverData.gotLvlRewards;
			foreach (uint key in gotLvlRewards)
			{
				gotLvlReward.set_Item((int)key, true);
			}
		}
		gotLvlReward.set_Item(1, true);
	}

	public int GetId()
	{
		return id;
	}

	public int GetExp()
	{
		return exp;
	}

	public int GetLvl()
	{
		return lvl;
	}

	public int GetLastExp()
	{
		return lastExp;
	}

	public int GetLastLvl()
	{
		return lastLvl;
	}

	public bool IsGotReward(int level)
	{
		return gotLvlReward.ContainsKey(level);
	}

	public List<int> GetCompleteLvls()
	{
		List<int> list = new List<int>();
		int num = GetLvl();
		for (int i = 1; i <= num; i++)
		{
			if (!IsGotReward(i))
			{
				list.Add(i);
			}
		}
		return list;
	}

	public int GetLvlStatus(int level)
	{
		int num = GetLvl();
		if (level > num)
		{
			return 2;
		}
		if (IsGotReward(level))
		{
			return 3;
		}
		return 1;
	}

	public int GetExpDelta()
	{
		int num = 0;
		int num2 = lastExp;
		if (lastLvl < lvl)
		{
			for (int i = lastLvl; i <= lvl - 1; i++)
			{
				int maxExpOfKiboDuelAreaLevelTable = StoreManager.GetStore<KiBoDuelStore>().GetMaxExpOfKiboDuelAreaLevelTable(id, i);
				num += maxExpOfKiboDuelAreaLevelTable - num2;
				num2 = 0;
			}
			return num + exp;
		}
		return math.max(exp - num2, 0);
	}

	public void ResetRecordData()
	{
		lastExp = exp;
		lastLvl = lvl;
	}
}
