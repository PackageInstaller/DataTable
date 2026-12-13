using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfSharedArenaBattle : GuildMomentInfo
{
	[CompilerGenerated]
	private ArenaBattleReportInfo _0024MHA;

	public ArenaBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024MHA;
		}
		[CompilerGenerated]
		set
		{
			_0024MHA = value;
		}
	}
}
