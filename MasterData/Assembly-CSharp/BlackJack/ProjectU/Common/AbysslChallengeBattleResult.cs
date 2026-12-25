using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeBattleResult
{
	[CompilerGenerated]
	private int _0024ZX;

	[CompilerGenerated]
	private bool _0024ay;

	[CompilerGenerated]
	private List<BagItem> _0024Ay;

	[CompilerGenerated]
	private long _0024by;

	[CompilerGenerated]
	private BattleResultStatInfo _0024By;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ZX;
		}
		[CompilerGenerated]
		set
		{
			_0024ZX = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024ay;
		}
		[CompilerGenerated]
		set
		{
			_0024ay = value;
		}
	}

	public List<BagItem> DamageStageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024Ay;
		}
		[CompilerGenerated]
		set
		{
			_0024Ay = value;
		}
	}

	public long Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024by;
		}
		[CompilerGenerated]
		set
		{
			_0024by = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024By;
		}
		[CompilerGenerated]
		set
		{
			_0024By = value;
		}
	}
}
