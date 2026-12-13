using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfSharedBattleReportCommon : GuildMomentInfo
{
	[CompilerGenerated]
	private BattleReportSharedCommonInfo _0024NHA;

	public BattleReportSharedCommonInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024NHA;
		}
		[CompilerGenerated]
		set
		{
			_0024NHA = value;
		}
	}
}
