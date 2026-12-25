using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleReport : BattleRecord
{
	[CompilerGenerated]
	private ArenaBattleReportInfo _0024hz;

	public ArenaBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024hz;
		}
		[CompilerGenerated]
		set
		{
			_0024hz = value;
		}
	}

	public ArenaBattleReport()
	{
		ReportInfo = new ArenaBattleReportInfo();
		ReportInfo.IsFought = true;
	}

	public ArenaBattleReport(BattleRecord p1, ArenaBattleReportInfo p2)
		: base(p1)
	{
		ReportInfo = p2;
	}

	public ArenaBattleReport(ArenaBattleReport p1)
		: base(p1)
	{
		ReportInfo = new ArenaBattleReportInfo(p1.ReportInfo);
	}
}
