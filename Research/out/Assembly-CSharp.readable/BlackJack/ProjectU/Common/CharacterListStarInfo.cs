using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterListStarInfo
{
	public List<CharacterStargazingStepInfo> StargazingInfos = new List<CharacterStargazingStepInfo>();

	public List<CharacterAchievementInfo> AchievementInfos = new List<CharacterAchievementInfo>();

	public List<CharacterStargazingStepInfo> BigStarStepInfos = new List<CharacterStargazingStepInfo>();

	[CompilerGenerated]
	private int _0024kdA;

	[CompilerGenerated]
	private bool _0024KdA;

	[CompilerGenerated]
	private int _0024ldA;

	public Dictionary<int, bool> StargazingLevelRewardStatus = new Dictionary<int, bool>();

	public int SelectBigStarStepId
	{
		[CompilerGenerated]
		get
		{
			return _0024kdA;
		}
		[CompilerGenerated]
		set
		{
			_0024kdA = value;
		}
	}

	public bool CollectReward
	{
		[CompilerGenerated]
		get
		{
			return _0024KdA;
		}
		[CompilerGenerated]
		set
		{
			_0024KdA = value;
		}
	}

	public int Footprint
	{
		[CompilerGenerated]
		get
		{
			return _0024ldA;
		}
		[CompilerGenerated]
		set
		{
			_0024ldA = value;
		}
	}

	public CharacterListStarInfo _0024zGb()
	{
		CharacterListStarInfo info = new CharacterListStarInfo();
		StargazingInfos.ForEach((CharacterStargazingStepInfo p1) =>
		{
			info.StargazingInfos.Add(p1._0024OGb());
		});
		AchievementInfos.ForEach((CharacterAchievementInfo p1) =>
		{
			info.AchievementInfos.Add(p1._0024yGb());
		});
		info.CollectReward = CollectReward;
		info.Footprint = Footprint;
		foreach (KeyValuePair<int, bool> item in StargazingLevelRewardStatus)
		{
			info.StargazingLevelRewardStatus.set_Item(item.Key, item.Value);
		}
		info.SelectBigStarStepId = SelectBigStarStepId;
		info.BigStarStepInfos.AddRange(BigStarStepInfos.Select((CharacterStargazingStepInfo p1) => new CharacterStargazingStepInfo
		{
			StepId = p1.StepId,
			Level = p1.Level
		}));
		return info;
	}

	public static CharacterListStarInfo _0024ZGb(List<CharacterStargazingStepInfo> p1, List<CharacterStargazingStepInfo> p2, int p3)
	{
		CharacterListStarInfo characterListStarInfo = new CharacterListStarInfo();
		characterListStarInfo.StargazingInfos.AddRange(p1.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		characterListStarInfo.BigStarStepInfos.AddRange(p2.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		characterListStarInfo.SelectBigStarStepId = p3;
		return characterListStarInfo;
	}

	public CharacterStargazingStepInfo _0024ahb()
	{
		if (SelectBigStarStepId != 0)
		{
			return BigStarStepInfos.Find((CharacterStargazingStepInfo p1) => p1.StepId == SelectBigStarStepId);
		}
		return null;
	}

	public int _0024Ahb()
	{
		int totalLv = 0;
		BigStarStepInfos.ForEach((CharacterStargazingStepInfo p1) =>
		{
			if (p1.Level > 0)
			{
				totalLv += p1.Level;
			}
		});
		return totalLv;
	}
}
