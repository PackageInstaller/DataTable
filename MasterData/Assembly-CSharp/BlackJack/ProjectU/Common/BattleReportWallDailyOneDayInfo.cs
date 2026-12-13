using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallDailyOneDayInfo
{
	[CompilerGenerated]
	private DateTime _0024jaA;

	public List<BattleReportWallDataInfo> DataInfos = new List<BattleReportWallDataInfo>();

	public DateTime DayTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jaA;
		}
		[CompilerGenerated]
		set
		{
			_0024jaA = value;
		}
	}
}
