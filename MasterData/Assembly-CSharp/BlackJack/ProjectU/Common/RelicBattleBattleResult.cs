using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleBattleResult
{
	[CompilerGenerated]
	private int _0024FpA;

	[CompilerGenerated]
	private bool _0024gpA;

	[CompilerGenerated]
	private readonly List<BagItem> _0024GpA;

	[CompilerGenerated]
	private List<int> _0024hpA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024HpA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024FpA;
		}
		[CompilerGenerated]
		set
		{
			_0024FpA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024gpA;
		}
		[CompilerGenerated]
		set
		{
			_0024gpA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024GpA;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024hpA;
		}
		[CompilerGenerated]
		set
		{
			_0024hpA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024HpA;
		}
		[CompilerGenerated]
		set
		{
			_0024HpA = value;
		}
	}

	public RelicBattleBattleResult()
	{
		AchievementIds = new List<int>();
		_0024GpA = new List<BagItem>();
	}
}
