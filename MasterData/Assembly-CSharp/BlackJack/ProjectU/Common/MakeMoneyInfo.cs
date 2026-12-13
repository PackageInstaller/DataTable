using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MakeMoneyInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024xkA;

	[CompilerGenerated]
	private int _0024XkA;

	[CompilerGenerated]
	private int _0024ykA;

	[CompilerGenerated]
	private int _0024YkA;

	[CompilerGenerated]
	private int _0024zkA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024ZkA;

	public int HighestScore
	{
		[CompilerGenerated]
		get
		{
			return _0024xkA;
		}
		[CompilerGenerated]
		set
		{
			_0024xkA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024XkA;
		}
		[CompilerGenerated]
		set
		{
			_0024XkA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024ykA;
		}
		[CompilerGenerated]
		set
		{
			_0024ykA = value;
		}
	}

	public int TodayMakeMoneyTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024YkA;
		}
		[CompilerGenerated]
		set
		{
			_0024YkA = value;
		}
	}

	public int AccumulateCompletedCount
	{
		[CompilerGenerated]
		get
		{
			return _0024zkA;
		}
		[CompilerGenerated]
		set
		{
			_0024zkA = value;
		}
	}

	public Dictionary<int, int> AccumulateKillMonsterCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ZkA;
		}
	}

	public MakeMoneyInfo()
	{
		_0024ZkA = new Dictionary<int, int>();
	}
}
