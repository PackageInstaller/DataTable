using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public struct HomeBagBuildData
{
	public bool IsValid;

	public int BuildId;

	public int TotalNum;

	public int UsedNum;

	public bool IsUnlock;

	public List<HomeBagBuildLevelCount> LevelCounts;

	public void Populate(Build sData)
	{
		IsValid = true;
		BuildId = (int)sData.buildId;
		TotalNum = (int)sData.totalNum;
		UsedNum = (int)sData.usedNum;
		IsUnlock = sData.unlock;
		List<BuildLevelCount> levelCounts = sData.levelCounts;
		if (levelCounts == null || levelCounts.Count == 0)
		{
			LevelCounts = null;
			return;
		}
		if (LevelCounts == null)
		{
			LevelCounts = new List<HomeBagBuildLevelCount>(levelCounts.Count);
		}
		LevelCounts.Clear();
		for (int i = 0; i < levelCounts.Count; i++)
		{
			BuildLevelCount buildLevelCount = levelCounts.get_Item(i);
			if (buildLevelCount != null)
			{
				LevelCounts.Add(new HomeBagBuildLevelCount
				{
					Level = (int)buildLevelCount.level,
					Count = (int)buildLevelCount.count
				});
			}
		}
	}

	public int GetMaxLevelInBag()
	{
		int num = 0;
		if (LevelCounts == null)
		{
			return num;
		}
		for (int i = 0; i < LevelCounts.Count; i++)
		{
			HomeBagBuildLevelCount homeBagBuildLevelCount = LevelCounts.get_Item(i);
			if (homeBagBuildLevelCount.Count > 0 && homeBagBuildLevelCount.Level > num)
			{
				num = homeBagBuildLevelCount.Level;
			}
		}
		return num;
	}
}
