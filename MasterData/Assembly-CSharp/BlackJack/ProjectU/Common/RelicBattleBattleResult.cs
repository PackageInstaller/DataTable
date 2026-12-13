using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleBattleResult
{
	[CompilerGenerated]
	private int _0024MOA;

	[CompilerGenerated]
	private bool _0024nOA;

	[CompilerGenerated]
	private readonly List<BagItem> _0024NOA;

	[CompilerGenerated]
	private List<int> _0024oOA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024OOA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024MOA;
		}
		[CompilerGenerated]
		set
		{
			_0024MOA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024nOA;
		}
		[CompilerGenerated]
		set
		{
			_0024nOA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024NOA;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024oOA;
		}
		[CompilerGenerated]
		set
		{
			_0024oOA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024OOA;
		}
		[CompilerGenerated]
		set
		{
			_0024OOA = value;
		}
	}

	public RelicBattleBattleResult()
	{
		AchievementIds = new List<int>();
		_0024NOA = new List<BagItem>();
	}
}
