using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventBattleResult
{
	[CompilerGenerated]
	private bool _0024pvA;

	[CompilerGenerated]
	private List<int> _0024PvA;

	[CompilerGenerated]
	private BattleRecord _0024qvA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024QvA;

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024pvA;
		}
		[CompilerGenerated]
		set
		{
			_0024pvA = value;
		}
	}

	public List<int> CharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024PvA;
		}
		[CompilerGenerated]
		set
		{
			_0024PvA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024qvA;
		}
		[CompilerGenerated]
		set
		{
			_0024qvA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QvA;
		}
		[CompilerGenerated]
		set
		{
			_0024QvA = value;
		}
	}
}
