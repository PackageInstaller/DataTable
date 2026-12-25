using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSetDefFormationInfo
{
	[CompilerGenerated]
	private int _0024SIA;

	public List<GuildBattleSetDefFormationActorInfo> Actors = new List<GuildBattleSetDefFormationActorInfo>();

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024SIA;
		}
		[CompilerGenerated]
		set
		{
			_0024SIA = value;
		}
	}
}
