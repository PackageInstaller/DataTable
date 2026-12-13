using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleDefFormationDetailInfo
{
	public GuildBattleDefFormationSimpleInfo SimpleInfo = new GuildBattleDefFormationSimpleInfo();

	[CompilerGenerated]
	private int _0024ViA;

	public List<PlayerTeamBattleFormationInfo.Item> ActorDetailInfos = new List<PlayerTeamBattleFormationInfo.Item>();

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024ViA;
		}
		[CompilerGenerated]
		set
		{
			_0024ViA = value;
		}
	}
}
