using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntitySeasonInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private int _0024GiA;

	[CompilerGenerated]
	private GuildBattleStage _0024hiA;

	public int ConfigId
	{
		[CompilerGenerated]
		get
		{
			return _0024GiA;
		}
		[CompilerGenerated]
		set
		{
			_0024GiA = value;
		}
	}

	public GuildBattleStage Stage
	{
		[CompilerGenerated]
		get
		{
			return _0024hiA;
		}
		[CompilerGenerated]
		set
		{
			_0024hiA = value;
		}
	}
}
