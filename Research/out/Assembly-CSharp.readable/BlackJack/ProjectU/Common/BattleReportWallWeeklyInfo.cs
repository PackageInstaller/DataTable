using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallWeeklyInfo
{
	[CompilerGenerated]
	private DateTime _0024EAA;

	[CompilerGenerated]
	private DateTime _0024fAA;

	public List<BattleReportWallDataInfo> DataInfos = new List<BattleReportWallDataInfo>();

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024EAA;
		}
		[CompilerGenerated]
		set
		{
			_0024EAA = value;
		}
	}

	public DateTime LastRefreshSuccTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fAA;
		}
		[CompilerGenerated]
		set
		{
			_0024fAA = value;
		}
	}
}
