using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaBattleResult
{
	[CompilerGenerated]
	private BattleResultStatInfo _0024ZIb;

	[CompilerGenerated]
	private int _0024ajb;

	[CompilerGenerated]
	private int _0024Ajb;

	public List<BagItem> DropRewards = new List<BagItem>();

	public List<BagItem> HighestDifficultyRewards = new List<BagItem>();

	public List<BagItem> AchievementRewards = new List<BagItem>();

	public List<BagItem> TreasureRewards = new List<BagItem>();

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ZIb;
		}
		[CompilerGenerated]
		set
		{
			_0024ZIb = value;
		}
	}

	public int Result
	{
		[CompilerGenerated]
		get
		{
			return _0024ajb;
		}
		[CompilerGenerated]
		set
		{
			_0024ajb = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024Ajb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ajb = value;
		}
	}

	public BuddhaBattleResult(int p1, int p2 = 0)
	{
		Result = p2;
		LevelId = p1;
	}
}
