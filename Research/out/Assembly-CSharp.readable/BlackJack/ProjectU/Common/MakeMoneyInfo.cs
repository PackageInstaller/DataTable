using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MakeMoneyInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024ALA;

	[CompilerGenerated]
	private int _0024bLA;

	[CompilerGenerated]
	private int _0024BLA;

	[CompilerGenerated]
	private int _0024cLA;

	[CompilerGenerated]
	private int _0024CLA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024dLA;

	public int HighestScore
	{
		[CompilerGenerated]
		get
		{
			return _0024ALA;
		}
		[CompilerGenerated]
		set
		{
			_0024ALA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024bLA;
		}
		[CompilerGenerated]
		set
		{
			_0024bLA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024BLA;
		}
		[CompilerGenerated]
		set
		{
			_0024BLA = value;
		}
	}

	public int TodayMakeMoneyTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024cLA;
		}
		[CompilerGenerated]
		set
		{
			_0024cLA = value;
		}
	}

	public int AccumulateCompletedCount
	{
		[CompilerGenerated]
		get
		{
			return _0024CLA;
		}
		[CompilerGenerated]
		set
		{
			_0024CLA = value;
		}
	}

	public Dictionary<int, int> AccumulateKillMonsterCount
	{
		[CompilerGenerated]
		get
		{
			return _0024dLA;
		}
	}

	public MakeMoneyInfo()
	{
		_0024dLA = new Dictionary<int, int>();
	}
}
