using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleReport : BattleRecord
{
	[CompilerGenerated]
	private ArenaBattleReportInfo _0024QY;

	public ArenaBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QY;
		}
		[CompilerGenerated]
		set
		{
			_0024QY = value;
		}
	}

	public ArenaBattleReport()
	{
		ReportInfo = new ArenaBattleReportInfo();
		ReportInfo.IsFought = true;
	}

	public ArenaBattleReport(BattleRecord _1, ArenaBattleReportInfo _1)
		: base(_1)
	{
		ReportInfo = _1;
	}

	public ArenaBattleReport(ArenaBattleReport _1)
		: base(_1)
	{
		ReportInfo = new ArenaBattleReportInfo(_1.ReportInfo);
	}
}
