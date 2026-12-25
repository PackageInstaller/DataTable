using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventBattleResult
{
	[CompilerGenerated]
	private bool _0024BXA;

	[CompilerGenerated]
	private List<int> _0024cXA;

	[CompilerGenerated]
	private BattleRecord _0024CXA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024dXA;

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024BXA;
		}
		[CompilerGenerated]
		set
		{
			_0024BXA = value;
		}
	}

	public List<int> CharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024cXA;
		}
		[CompilerGenerated]
		set
		{
			_0024cXA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024CXA;
		}
		[CompilerGenerated]
		set
		{
			_0024CXA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024dXA;
		}
		[CompilerGenerated]
		set
		{
			_0024dXA = value;
		}
	}
}
