using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanEventBattleResult
{
	[CompilerGenerated]
	private bool _0024gxA;

	[CompilerGenerated]
	private List<int> _0024GxA;

	[CompilerGenerated]
	private BattleRecord _0024hxA;

	[CompilerGenerated]
	private BattleStatisticsInfo _0024HxA;

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024gxA;
		}
		[CompilerGenerated]
		set
		{
			_0024gxA = value;
		}
	}

	public List<int> CharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024GxA;
		}
		[CompilerGenerated]
		set
		{
			_0024GxA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024hxA;
		}
		[CompilerGenerated]
		set
		{
			_0024hxA = value;
		}
	}

	public BattleStatisticsInfo StatisticsInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024HxA;
		}
		[CompilerGenerated]
		set
		{
			_0024HxA = value;
		}
	}
}
