using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSetDefFormationInfo
{
	[CompilerGenerated]
	private int _0024AIA;

	public List<GuildBattleSetDefFormationActorInfo> Actors = new List<GuildBattleSetDefFormationActorInfo>();

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024AIA;
		}
		[CompilerGenerated]
		set
		{
			_0024AIA = value;
		}
	}
}
