using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSetDefFormationInfo
{
	[CompilerGenerated]
	private int _0024XiA;

	public List<GuildBattleSetDefFormationActorInfo> Actors = new List<GuildBattleSetDefFormationActorInfo>();

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024XiA;
		}
		[CompilerGenerated]
		set
		{
			_0024XiA = value;
		}
	}
}
