using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRepeatBattleResult
{
	[CompilerGenerated]
	private int _0024JxA;

	[CompilerGenerated]
	private bool _0024kxA;

	[CompilerGenerated]
	private List<BagItem> _0024KxA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024JxA;
		}
		[CompilerGenerated]
		set
		{
			_0024JxA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024kxA;
		}
		[CompilerGenerated]
		set
		{
			_0024kxA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024KxA;
		}
		[CompilerGenerated]
		set
		{
			_0024KxA = value;
		}
	}
}
