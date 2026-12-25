using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityBasicInfo : GuildBattleEntityInfoBase
{
	public GuildSimpleInfo GuildInfo = new GuildSimpleInfo();

	[CompilerGenerated]
	private int _0024jIA;

	public int GradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024jIA;
		}
		[CompilerGenerated]
		set
		{
			_0024jIA = value;
		}
	}

	public GuildBattleEntityBasicInfo()
	{
		GradeScore = GuildBattleConst.DefaultGrade;
		GuildInfo.Chairman = new UserSummary();
	}
}
