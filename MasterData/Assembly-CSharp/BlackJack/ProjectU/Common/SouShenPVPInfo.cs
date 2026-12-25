using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPInfo
{
	[CompilerGenerated]
	private int _0024kSA;

	[CompilerGenerated]
	private DateTime _0024KSA;

	[CompilerGenerated]
	private List<SouShenPVPBattleReportInfo> _0024lSA;

	public int WeekFirstWinState
	{
		[CompilerGenerated]
		get
		{
			return _0024kSA;
		}
		[CompilerGenerated]
		set
		{
			_0024kSA = value;
		}
	}

	public DateTime WeekFirstWinDate
	{
		[CompilerGenerated]
		get
		{
			return _0024KSA;
		}
		[CompilerGenerated]
		set
		{
			_0024KSA = value;
		}
	}

	public List<SouShenPVPBattleReportInfo> BattleReports
	{
		[CompilerGenerated]
		get
		{
			return _0024lSA;
		}
		[CompilerGenerated]
		set
		{
			_0024lSA = value;
		}
	}

	public SouShenPVPInfo()
	{
		WeekFirstWinDate = DateTime.MinValue;
		WeekFirstWinState = -1;
		BattleReports = new List<SouShenPVPBattleReportInfo>();
	}
}
