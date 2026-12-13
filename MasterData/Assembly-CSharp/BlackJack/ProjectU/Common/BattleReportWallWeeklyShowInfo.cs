using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallWeeklyShowInfo
{
	[CompilerGenerated]
	private DateTime _0024IaA;

	public List<BattleReportWallShowInfo> Infos = new List<BattleReportWallShowInfo>();

	public DateTime LastRefreshSuccTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IaA;
		}
		[CompilerGenerated]
		set
		{
			_0024IaA = value;
		}
	}
}
