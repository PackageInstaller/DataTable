using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallWeeklyInfo
{
	[CompilerGenerated]
	private DateTime _0024MaA;

	[CompilerGenerated]
	private DateTime _0024naA;

	public List<BattleReportWallDataInfo> DataInfos = new List<BattleReportWallDataInfo>();

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MaA;
		}
		[CompilerGenerated]
		set
		{
			_0024MaA = value;
		}
	}

	public DateTime LastRefreshSuccTime
	{
		[CompilerGenerated]
		get
		{
			return _0024naA;
		}
		[CompilerGenerated]
		set
		{
			_0024naA = value;
		}
	}
}
