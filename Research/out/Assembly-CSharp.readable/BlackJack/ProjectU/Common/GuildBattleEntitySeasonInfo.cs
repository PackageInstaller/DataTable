using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntitySeasonInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private int _0024BIA;

	[CompilerGenerated]
	private GuildBattleStage _0024cIA;

	public int ConfigId
	{
		[CompilerGenerated]
		get
		{
			return _0024BIA;
		}
		[CompilerGenerated]
		set
		{
			_0024BIA = value;
		}
	}

	public GuildBattleStage Stage
	{
		[CompilerGenerated]
		get
		{
			return _0024cIA;
		}
		[CompilerGenerated]
		set
		{
			_0024cIA = value;
		}
	}
}
