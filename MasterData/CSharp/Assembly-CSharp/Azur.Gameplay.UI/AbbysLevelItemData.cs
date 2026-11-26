using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysLevelItemData : IStoreData<AbyssLevelInfo>
{
	public uint levelId;

	public List<AbbysChallengeData> challengeData = new List<AbbysChallengeData>();

	public bool hasReward;

	public uint maxStar;

	public bool hasPass;

	public bool inherited;

	public List<ChallengeTaskNode> taskTagsLists = new List<ChallengeTaskNode>();

	public void Populate(AbyssLevelInfo data)
	{
		if (data == null)
		{
			return;
		}
		levelId = data.curLevel;
		hasReward = data.passLevelRewardFlag;
		maxStar = data.starNum;
		hasPass = data.passed;
		inherited = data.inherited;
		challengeData.Clear();
		taskTagsLists.Clear();
		foreach (AbyssChallengeNode challengeList in data.challengeLists)
		{
			AbbysChallengeData abbysChallengeData = new AbbysChallengeData();
			abbysChallengeData.Populate(challengeList);
			challengeData.Add(abbysChallengeData);
		}
		foreach (ChallengeTaskNode taskTagsList in data.taskTagsLists)
		{
			taskTagsLists.Add(taskTagsList);
		}
	}

	public bool HasUnlocked()
	{
		if (levelId == 0)
		{
			return false;
		}
		TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData((int)levelId);
		if (data == null)
		{
			return false;
		}
		string condition = data.condition;
		if (string.IsNullOrEmpty(condition))
		{
			return true;
		}
		string[] array = condition.Split('|');
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string s in array2)
		{
			list.Add(int.Parse(s));
		}
		return AzurWorld.ConditionMgr.CheckCond(list);
	}

	public AbbysChallengeData GetChallengeDataById(uint challengeId)
	{
		if (challengeData == null)
		{
			return null;
		}
		foreach (AbbysChallengeData challengeDatum in challengeData)
		{
			if (challengeDatum.dungeonId == challengeId)
			{
				return challengeDatum;
			}
		}
		return null;
	}

	public AbbysChallengeData GetChallengeDataByIndex(int index)
	{
		if (challengeData == null || challengeData.Count <= index || index < 0)
		{
			return null;
		}
		return challengeData.get_Item(index);
	}

	public bool CanReward()
	{
		if (!hasReward)
		{
			return hasPass;
		}
		return false;
	}
}
