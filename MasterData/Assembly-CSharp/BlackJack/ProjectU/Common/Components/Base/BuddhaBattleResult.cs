using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaBattleResult
{
	[CompilerGenerated]
	private BattleResultStatInfo _0024CGb;

	[CompilerGenerated]
	private int _0024dGb;

	[CompilerGenerated]
	private int _0024DGb;

	public List<BagItem> DropRewards = new List<BagItem>();

	public List<BagItem> HighestDifficultyRewards = new List<BagItem>();

	public List<BagItem> AchievementRewards = new List<BagItem>();

	public List<BagItem> TreasureRewards = new List<BagItem>();

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024CGb;
		}
		[CompilerGenerated]
		set
		{
			_0024CGb = value;
		}
	}

	public int Result
	{
		[CompilerGenerated]
		get
		{
			return _0024dGb;
		}
		[CompilerGenerated]
		set
		{
			_0024dGb = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024DGb;
		}
		[CompilerGenerated]
		set
		{
			_0024DGb = value;
		}
	}

	public BuddhaBattleResult(int _1, int _1 = 0)
	{
		Result = _1;
		LevelId = _1;
	}
}
