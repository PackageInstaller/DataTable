using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaHighestInfo
{
	[CompilerGenerated]
	private OldRegionCopyBattleType _0024xbA;

	[CompilerGenerated]
	private int _0024XbA;

	public List<int> BattleAchievementIndexes = new List<int>();

	public List<int> MissionIndexes = new List<int>();

	public OldRegionCopyBattleType Type
	{
		[CompilerGenerated]
		get
		{
			return _0024xbA;
		}
		[CompilerGenerated]
		set
		{
			_0024xbA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024XbA;
		}
		[CompilerGenerated]
		set
		{
			_0024XbA = value;
		}
	}

	public BuddhaHighestInfo(OldRegionCopyBattleType _1)
	{
		Type = _1;
	}
}
