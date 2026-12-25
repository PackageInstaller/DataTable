using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaHighestInfo
{
	[CompilerGenerated]
	private OldRegionCopyBattleType _0024sBA;

	[CompilerGenerated]
	private int _0024SBA;

	public List<int> BattleAchievementIndexes = new List<int>();

	public List<int> MissionIndexes = new List<int>();

	public OldRegionCopyBattleType Type
	{
		[CompilerGenerated]
		get
		{
			return _0024sBA;
		}
		[CompilerGenerated]
		set
		{
			_0024sBA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024SBA;
		}
		[CompilerGenerated]
		set
		{
			_0024SBA = value;
		}
	}

	public BuddhaHighestInfo(OldRegionCopyBattleType p1)
	{
		Type = p1;
	}
}
