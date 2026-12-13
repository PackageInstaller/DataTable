using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleReport : BattleRecord
{
	[CompilerGenerated]
	private GuildBattleReportInfo _0024IIA;

	public GuildBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024IIA;
		}
		[CompilerGenerated]
		set
		{
			_0024IIA = value;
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
