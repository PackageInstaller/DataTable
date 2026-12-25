using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleBattleResult
{
	[CompilerGenerated]
	private int _0024ZBA;

	[CompilerGenerated]
	private bool _0024acA;

	[CompilerGenerated]
	private readonly List<BagItem> _0024AcA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024bcA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ZBA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZBA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024acA;
		}
		[CompilerGenerated]
		set
		{
			_0024acA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024AcA;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bcA;
		}
		[CompilerGenerated]
		set
		{
			_0024bcA = value;
		}
	}

	public CTriditionalStyleBattleResult()
	{
		_0024AcA = new List<BagItem>();
	}
}
