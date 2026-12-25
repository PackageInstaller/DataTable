using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssReappearBattleResult
{
	[CompilerGenerated]
	private int _0024wX;

	[CompilerGenerated]
	private bool _0024WX;

	[CompilerGenerated]
	private BattleResultStatInfo _0024xX;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024XX;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024wX;
		}
		[CompilerGenerated]
		set
		{
			_0024wX = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024WX;
		}
		[CompilerGenerated]
		set
		{
			_0024WX = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024xX;
		}
		[CompilerGenerated]
		set
		{
			_0024xX = value;
		}
	}

	public List<CharSimpleInfo> CompletedTopDamageCharInfoList
	{
		[CompilerGenerated]
		get
		{
			return _0024XX;
		}
		[CompilerGenerated]
		set
		{
			_0024XX = value;
		}
	}
}
