using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPInfo
{
	[CompilerGenerated]
	private int _0024rsA;

	[CompilerGenerated]
	private DateTime _0024RsA;

	[CompilerGenerated]
	private List<SouShenPVPBattleReportInfo> _0024ssA;

	public int WeekFirstWinState
	{
		[CompilerGenerated]
		get
		{
			return _0024rsA;
		}
		[CompilerGenerated]
		set
		{
			_0024rsA = value;
		}
	}

	public DateTime WeekFirstWinDate
	{
		[CompilerGenerated]
		get
		{
			return _0024RsA;
		}
		[CompilerGenerated]
		set
		{
			_0024RsA = value;
		}
	}

	public List<SouShenPVPBattleReportInfo> BattleReports
	{
		[CompilerGenerated]
		get
		{
			return _0024ssA;
		}
		[CompilerGenerated]
		set
		{
			_0024ssA = value;
		}
	}

	public SouShenPVPInfo()
	{
		WeekFirstWinDate = DateTime.MinValue;
		WeekFirstWinState = -1;
		BattleReports = new List<SouShenPVPBattleReportInfo>();
	}
}
