using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfSharedBattleReportCommon : GuildMomentInfo
{
	[CompilerGenerated]
	private BattleReportSharedCommonInfo _0024QHA;

	public BattleReportSharedCommonInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QHA;
		}
		[CompilerGenerated]
		set
		{
			_0024QHA = value;
		}
	}
}
