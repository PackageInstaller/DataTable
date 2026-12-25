using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleReport : BattleRecord
{
	[CompilerGenerated]
	private GuildBattleReportInfo _0024DjA;

	public GuildBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024DjA;
		}
		[CompilerGenerated]
		set
		{
			_0024DjA = value;
		}
	}

	public GuildBattleReport()
	{
	}

	public GuildBattleReport(GuildBattleReportInfo p1, BattleRecord p2)
		: base(p2)
	{
		ReportInfo = p1;
	}
}
