using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssReappearBattleResult
{
	[CompilerGenerated]
	private int _0024CX;

	[CompilerGenerated]
	private bool _0024dX;

	[CompilerGenerated]
	private BattleResultStatInfo _0024DX;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024eX;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024CX;
		}
		[CompilerGenerated]
		set
		{
			_0024CX = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024dX;
		}
		[CompilerGenerated]
		set
		{
			_0024dX = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024DX;
		}
		[CompilerGenerated]
		set
		{
			_0024DX = value;
		}
	}

	public List<CharSimpleInfo> CompletedTopDamageCharInfoList
	{
		[CompilerGenerated]
		get
		{
			return _0024eX;
		}
		[CompilerGenerated]
		set
		{
			_0024eX = value;
		}
	}
}
