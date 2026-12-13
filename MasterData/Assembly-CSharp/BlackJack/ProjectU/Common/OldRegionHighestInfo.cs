using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class OldRegionHighestInfo
{
	[CompilerGenerated]
	private OldRegionCopyBattleType _0024hkA;

	[CompilerGenerated]
	private int _0024HkA;

	public List<int> BattleAchievementIndexes = new List<int>();

	public OldRegionCopyBattleType Type
	{
		[CompilerGenerated]
		get
		{
			return _0024hkA;
		}
		[CompilerGenerated]
		set
		{
			_0024hkA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024HkA;
		}
		[CompilerGenerated]
		set
		{
			_0024HkA = value;
		}
	}

	public OldRegionHighestInfo(OldRegionCopyBattleType _1)
	{
		Type = _1;
	}
}
