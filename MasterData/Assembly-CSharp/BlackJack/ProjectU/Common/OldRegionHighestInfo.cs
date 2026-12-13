using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class OldRegionHighestInfo
{
	[CompilerGenerated]
	private OldRegionCopyBattleType _0024RKA;

	[CompilerGenerated]
	private int _0024sKA;

	public List<int> BattleAchievementIndexes = new List<int>();

	public OldRegionCopyBattleType Type
	{
		[CompilerGenerated]
		get
		{
			return _0024RKA;
		}
		[CompilerGenerated]
		set
		{
			_0024RKA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024sKA;
		}
		[CompilerGenerated]
		set
		{
			_0024sKA = value;
		}
	}

	public OldRegionHighestInfo(OldRegionCopyBattleType _1)
	{
		Type = _1;
	}
}
