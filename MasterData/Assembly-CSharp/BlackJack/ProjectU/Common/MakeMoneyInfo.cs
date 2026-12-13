using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MakeMoneyInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024HlA;

	[CompilerGenerated]
	private int _0024ilA;

	[CompilerGenerated]
	private int _0024IlA;

	[CompilerGenerated]
	private int _0024jlA;

	[CompilerGenerated]
	private int _0024JlA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024klA;

	public int HighestScore
	{
		[CompilerGenerated]
		get
		{
			return _0024HlA;
		}
		[CompilerGenerated]
		set
		{
			_0024HlA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024ilA;
		}
		[CompilerGenerated]
		set
		{
			_0024ilA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024IlA;
		}
		[CompilerGenerated]
		set
		{
			_0024IlA = value;
		}
	}

	public int TodayMakeMoneyTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024jlA;
		}
		[CompilerGenerated]
		set
		{
			_0024jlA = value;
		}
	}

	public int AccumulateCompletedCount
	{
		[CompilerGenerated]
		get
		{
			return _0024JlA;
		}
		[CompilerGenerated]
		set
		{
			_0024JlA = value;
		}
	}

	public Dictionary<int, int> AccumulateKillMonsterCount
	{
		[CompilerGenerated]
		get
		{
			return _0024klA;
		}
	}

	public MakeMoneyInfo()
	{
		_0024klA = new Dictionary<int, int>();
	}
}
