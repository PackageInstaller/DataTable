using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssReappearBattleResult
{
	[CompilerGenerated]
	private int _0024FX;

	[CompilerGenerated]
	private bool _0024gX;

	[CompilerGenerated]
	private BattleResultStatInfo _0024GX;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024hX;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024FX;
		}
		[CompilerGenerated]
		set
		{
			_0024FX = value;
		}
	}

	public bool IsWin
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

	public BattleResultStatInfo StatInfo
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

	public List<CharSimpleInfo> CompletedTopDamageCharInfoList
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
}
