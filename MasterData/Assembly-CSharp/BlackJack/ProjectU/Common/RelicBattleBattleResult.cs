using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleBattleResult
{
	[CompilerGenerated]
	private int _0024coA;

	[CompilerGenerated]
	private bool _0024CoA;

	[CompilerGenerated]
	private readonly List<BagItem> _0024doA;

	[CompilerGenerated]
	private List<int> _0024DoA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024eoA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024coA;
		}
		[CompilerGenerated]
		set
		{
			_0024coA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024CoA;
		}
		[CompilerGenerated]
		set
		{
			_0024CoA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024doA;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024DoA;
		}
		[CompilerGenerated]
		set
		{
			_0024DoA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024eoA;
		}
		[CompilerGenerated]
		set
		{
			_0024eoA = value;
		}
	}

	public RelicBattleBattleResult()
	{
		AchievementIds = new List<int>();
		_0024doA = new List<BagItem>();
	}
}
