using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleReport : BattleRecord
{
	[CompilerGenerated]
	private GuildBattleReportInfo _0024LIA;

	public GuildBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024LIA;
		}
		[CompilerGenerated]
		set
		{
			_0024LIA = value;
		}
	}

	public GuildBattleReport()
	{
	}

	public GuildBattleReport(GuildBattleReportInfo _1, BattleRecord _1)
		: base(_1)
	{
		ReportInfo = _1;
	}
}
