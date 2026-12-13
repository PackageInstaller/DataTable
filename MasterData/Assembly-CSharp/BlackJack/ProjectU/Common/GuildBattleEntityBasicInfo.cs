using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityBasicInfo : GuildBattleEntityInfoBase
{
	public GuildSimpleInfo GuildInfo = new GuildSimpleInfo();

	[CompilerGenerated]
	private int _0024riA;

	public int GradeScore
	{
		[CompilerGenerated]
		get
		{
			return _0024riA;
		}
		[CompilerGenerated]
		set
		{
			_0024riA = value;
		}
	}

	public GuildBattleEntityBasicInfo()
	{
		GradeScore = GuildBattleConst.DefaultGrade;
		GuildInfo.Chairman = new UserSummary();
	}
}
