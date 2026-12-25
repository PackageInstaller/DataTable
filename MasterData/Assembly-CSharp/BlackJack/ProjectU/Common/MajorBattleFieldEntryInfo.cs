using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldEntryInfo
{
	[CompilerGenerated]
	private int _0024JkA;

	[CompilerGenerated]
	private bool _0024kkA;

	[CompilerGenerated]
	private Dictionary<int, bool> _0024KkA = new Dictionary<int, bool>();

	[CompilerGenerated]
	private Dictionary<int, bool> _0024lkA = new Dictionary<int, bool>();

	[CompilerGenerated]
	private MajorBattleFieldRunInfo _0024LkA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024JkA;
		}
		[CompilerGenerated]
		set
		{
			_0024JkA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024kkA;
		}
		[CompilerGenerated]
		set
		{
			_0024kkA = value;
		}
	}

	public Dictionary<int, bool> AnecdoteRewardStates
	{
		[CompilerGenerated]
		get
		{
			return _0024KkA;
		}
		[CompilerGenerated]
		set
		{
			_0024KkA = value;
		}
	}

	public Dictionary<int, bool> PerformanceRewardStates
	{
		[CompilerGenerated]
		get
		{
			return _0024lkA;
		}
		[CompilerGenerated]
		set
		{
			_0024lkA = value;
		}
	}

	public MajorBattleFieldRunInfo CurrentRun
	{
		[CompilerGenerated]
		get
		{
			return _0024LkA;
		}
		[CompilerGenerated]
		set
		{
			_0024LkA = value;
		}
	}
}
