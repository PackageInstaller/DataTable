using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfSharedBattleReportCommon : GuildMomentInfo
{
	[CompilerGenerated]
	private BattleReportSharedCommonInfo _0024IiA;

	public BattleReportSharedCommonInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024IiA;
		}
		[CompilerGenerated]
		set
		{
			_0024IiA = value;
		}
	}
}
