using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallDailyOneDayShowInfo
{
	[CompilerGenerated]
	private DateTime _0024laA;

	public List<BattleReportWallShowInfo> Infos = new List<BattleReportWallShowInfo>();

	public DateTime DayTime
	{
		[CompilerGenerated]
		get
		{
			return _0024laA;
		}
		[CompilerGenerated]
		set
		{
			_0024laA = value;
		}
	}
}
