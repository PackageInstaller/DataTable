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
	private int _0024pCA;

	[CompilerGenerated]
	private bool _0024PCA;

	[CompilerGenerated]
	private int _0024qCA;

	public Dictionary<int, bool> StargazingLevelRewardStatus = new Dictionary<int, bool>();

	public int SelectBigStarStepId
	{
		[CompilerGenerated]
		get
		{
			return _0024pCA;
		}
		[CompilerGenerated]
		set
		{
			_0024pCA = value;
		}
	}

	public bool CollectReward
	{
		[CompilerGenerated]
		get
		{
			return _0024PCA;
		}
		[CompilerGenerated]
		set
		{
			_0024PCA = value;
		}
	}

	public int Footprint
	{
		[CompilerGenerated]
		get
		{
			return _0024qCA;
		}
		[CompilerGenerated]
		set
		{
			_0024qCA = value;
		}
	}

	public CharacterListStarInfo _0024Qgb()
	{
		CharacterListStarInfo info = new CharacterListStarInfo();
		StargazingInfos.ForEach((CharacterStargazingStepInfo characterStargazingStepInfo) =>
		{
			info.StargazingInfos.Add(characterStargazingStepInfo._0024ggb());
		});
		AchievementInfos.ForEach((CharacterAchievementInfo characterAchievementInfo) =>
		{
			info.AchievementInfos.Add(characterAchievementInfo._0024Pgb());
		});
		info.CollectReward = CollectReward;
		info.Footprint = Footprint;
		foreach (KeyValuePair<int, bool> item in StargazingLevelRewardStatus)
		{
			info.StargazingLevelRewardStatus.set_Item(item.Key, item.Value);
		}
		info.SelectBigStarStepId = SelectBigStarStepId;
		info.BigStarStepInfos.AddRange(BigStarStepInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		return info;
	}

	public static CharacterListStarInfo _0024rgb(List<CharacterStargazingStepInfo> _1, List<CharacterStargazingStepInfo> _1, int _1)
	{
		CharacterListStarInfo characterListStarInfo = new CharacterListStarInfo();
		characterListStarInfo.StargazingInfos.AddRange(_1.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		characterListStarInfo.BigStarStepInfos.AddRange(_1.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		characterListStarInfo.SelectBigStarStepId = _1;
		return characterListStarInfo;
	}

	public CharacterStargazingStepInfo _0024Rgb()
	{
		if (SelectBigStarStepId != 0)
		{
			return BigStarStepInfos.Find((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo.StepId == SelectBigStarStepId);
		}
		return null;
	}

	public int _0024sgb()
	{
		int totalLv = 0;
		BigStarStepInfos.ForEach((CharacterStargazingStepInfo characterStargazingStepInfo) =>
		{
			if (characterStargazingStepInfo.Level > 0)
			{
				totalLv += characterStargazingStepInfo.Level;
			}
		});
		return totalLv;
	}
}
