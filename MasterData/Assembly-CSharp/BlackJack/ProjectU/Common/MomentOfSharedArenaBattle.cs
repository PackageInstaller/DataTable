using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfSharedArenaBattle : GuildMomentInfo
{
	[CompilerGenerated]
	private ArenaBattleReportInfo _0024PHA;

	public ArenaBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PHA;
		}
		[CompilerGenerated]
		set
		{
			_0024PHA = value;
		}
	}
}
