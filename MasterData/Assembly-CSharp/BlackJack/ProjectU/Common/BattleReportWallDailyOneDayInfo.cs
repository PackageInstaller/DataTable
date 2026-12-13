using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallDailyOneDayInfo
{
	[CompilerGenerated]
	private DateTime _0024maA;

	public List<BattleReportWallDataInfo> DataInfos = new List<BattleReportWallDataInfo>();

	public DateTime DayTime
	{
		[CompilerGenerated]
		get
		{
			return _0024maA;
		}
		[CompilerGenerated]
		set
		{
			_0024maA = value;
		}
	}
}
