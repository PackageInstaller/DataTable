using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeBattleResult
{
	[CompilerGenerated]
	private int _0024gX;

	[CompilerGenerated]
	private bool _0024GX;

	[CompilerGenerated]
	private List<BagItem> _0024hX;

	[CompilerGenerated]
	private long _0024HX;

	[CompilerGenerated]
	private BattleResultStatInfo _0024iX;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024gX;
		}
		[CompilerGenerated]
		set
		{
			_0024gX = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024GX;
		}
		[CompilerGenerated]
		set
		{
			_0024GX = value;
		}
	}

	public List<BagItem> DamageStageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024hX;
		}
		[CompilerGenerated]
		set
		{
			_0024hX = value;
		}
	}

	public long Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024HX;
		}
		[CompilerGenerated]
		set
		{
			_0024HX = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024iX;
		}
		[CompilerGenerated]
		set
		{
			_0024iX = value;
		}
	}
}
