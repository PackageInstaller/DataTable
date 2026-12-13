using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeBattleResult
{
	[CompilerGenerated]
	private int _0024jX;

	[CompilerGenerated]
	private bool _0024JX;

	[CompilerGenerated]
	private List<BagItem> _0024kX;

	[CompilerGenerated]
	private long _0024KX;

	[CompilerGenerated]
	private BattleResultStatInfo _0024lX;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024jX;
		}
		[CompilerGenerated]
		set
		{
			_0024jX = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024JX;
		}
		[CompilerGenerated]
		set
		{
			_0024JX = value;
		}
	}

	public List<BagItem> DamageStageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024kX;
		}
		[CompilerGenerated]
		set
		{
			_0024kX = value;
		}
	}

	public long Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024KX;
		}
		[CompilerGenerated]
		set
		{
			_0024KX = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024lX;
		}
		[CompilerGenerated]
		set
		{
			_0024lX = value;
		}
	}
}
