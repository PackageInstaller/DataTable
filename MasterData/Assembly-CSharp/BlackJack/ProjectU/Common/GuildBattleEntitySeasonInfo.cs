using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntitySeasonInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private int _0024JiA;

	[CompilerGenerated]
	private GuildBattleStage _0024kiA;

	public int ConfigId
	{
		[CompilerGenerated]
		get
		{
			return _0024JiA;
		}
		[CompilerGenerated]
		set
		{
			_0024JiA = value;
		}
	}

	public GuildBattleStage Stage
	{
		[CompilerGenerated]
		get
		{
			return _0024kiA;
		}
		[CompilerGenerated]
		set
		{
			_0024kiA = value;
		}
	}
}
