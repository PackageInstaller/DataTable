using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPInfo
{
	[CompilerGenerated]
	private int _0024GRA;

	[CompilerGenerated]
	private DateTime _0024hRA;

	[CompilerGenerated]
	private List<SouShenPVPBattleReportInfo> _0024HRA;

	public int WeekFirstWinState
	{
		[CompilerGenerated]
		get
		{
			return _0024GRA;
		}
		[CompilerGenerated]
		set
		{
			_0024GRA = value;
		}
	}

	public DateTime WeekFirstWinDate
	{
		[CompilerGenerated]
		get
		{
			return _0024hRA;
		}
		[CompilerGenerated]
		set
		{
			_0024hRA = value;
		}
	}

	public List<SouShenPVPBattleReportInfo> BattleReports
	{
		[CompilerGenerated]
		get
		{
			return _0024HRA;
		}
		[CompilerGenerated]
		set
		{
			_0024HRA = value;
		}
	}

	public SouShenPVPInfo()
	{
		WeekFirstWinDate = DateTime.MinValue;
		WeekFirstWinState = -1;
		BattleReports = new List<SouShenPVPBattleReportInfo>();
	}
}
