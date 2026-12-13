using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRepeatBattleResult
{
	[CompilerGenerated]
	private int _0024SvA;

	[CompilerGenerated]
	private bool _0024tvA;

	[CompilerGenerated]
	private List<BagItem> _0024TvA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024SvA;
		}
		[CompilerGenerated]
		set
		{
			_0024SvA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024tvA;
		}
		[CompilerGenerated]
		set
		{
			_0024tvA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024TvA;
		}
		[CompilerGenerated]
		set
		{
			_0024TvA = value;
		}
	}
}
