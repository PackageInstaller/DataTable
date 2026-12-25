using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRepeatBattleResult
{
	[CompilerGenerated]
	private int _0024fXA;

	[CompilerGenerated]
	private bool _0024FXA;

	[CompilerGenerated]
	private List<BagItem> _0024gXA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024fXA;
		}
		[CompilerGenerated]
		set
		{
			_0024fXA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024FXA;
		}
		[CompilerGenerated]
		set
		{
			_0024FXA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024gXA;
		}
		[CompilerGenerated]
		set
		{
			_0024gXA = value;
		}
	}
}
