using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaBattleResult
{
	[CompilerGenerated]
	private BattleResultStatInfo _0024cIb;

	[CompilerGenerated]
	private int _0024CIb;

	[CompilerGenerated]
	private int _0024dIb;

	public List<BagItem> DropRewards = new List<BagItem>();

	public List<BagItem> HighestDifficultyRewards = new List<BagItem>();

	public List<BagItem> AchievementRewards = new List<BagItem>();

	public List<BagItem> TreasureRewards = new List<BagItem>();

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024cIb;
		}
		[CompilerGenerated]
		set
		{
			_0024cIb = value;
		}
	}

	public int Result
	{
		[CompilerGenerated]
		get
		{
			return _0024CIb;
		}
		[CompilerGenerated]
		set
		{
			_0024CIb = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024dIb;
		}
		[CompilerGenerated]
		set
		{
			_0024dIb = value;
		}
	}

	public BuddhaBattleResult(int _1, int _1 = 0)
	{
		Result = _1;
		LevelId = _1;
	}
}
