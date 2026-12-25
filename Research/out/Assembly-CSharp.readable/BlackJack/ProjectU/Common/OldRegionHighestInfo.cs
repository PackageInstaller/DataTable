using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class OldRegionHighestInfo
{
	[CompilerGenerated]
	private OldRegionCopyBattleType _0024KlA;

	[CompilerGenerated]
	private int _0024llA;

	public List<int> BattleAchievementIndexes = new List<int>();

	public OldRegionCopyBattleType Type
	{
		[CompilerGenerated]
		get
		{
			return _0024KlA;
		}
		[CompilerGenerated]
		set
		{
			_0024KlA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024llA;
		}
		[CompilerGenerated]
		set
		{
			_0024llA = value;
		}
	}

	public OldRegionHighestInfo(OldRegionCopyBattleType p1)
	{
		Type = p1;
	}
}
