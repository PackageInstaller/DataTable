using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallWeeklyInfo
{
	[CompilerGenerated]
	private DateTime _0024JaA;

	[CompilerGenerated]
	private DateTime _0024kaA;

	public List<BattleReportWallDataInfo> DataInfos = new List<BattleReportWallDataInfo>();

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JaA;
		}
		[CompilerGenerated]
		set
		{
			_0024JaA = value;
		}
	}

	public DateTime LastRefreshSuccTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kaA;
		}
		[CompilerGenerated]
		set
		{
			_0024kaA = value;
		}
	}
}
