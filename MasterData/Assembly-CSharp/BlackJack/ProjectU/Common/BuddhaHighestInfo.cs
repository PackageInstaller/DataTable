using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaHighestInfo
{
	[CompilerGenerated]
	private OldRegionCopyBattleType _0024aBA;

	[CompilerGenerated]
	private int _0024ABA;

	public List<int> BattleAchievementIndexes = new List<int>();

	public List<int> MissionIndexes = new List<int>();

	public OldRegionCopyBattleType Type
	{
		[CompilerGenerated]
		get
		{
			return _0024aBA;
		}
		[CompilerGenerated]
		set
		{
			_0024aBA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024ABA;
		}
		[CompilerGenerated]
		set
		{
			_0024ABA = value;
		}
	}

	public BuddhaHighestInfo(OldRegionCopyBattleType _1)
	{
		Type = _1;
	}
}
