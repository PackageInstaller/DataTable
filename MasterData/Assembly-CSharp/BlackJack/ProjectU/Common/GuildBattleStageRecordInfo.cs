using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleStageRecordInfo
{
	[CompilerGenerated]
	private GuildBattleStage _0024PIA;

	public List<GuildBattleStageRecordGuildInfo> GuildInfos = new List<GuildBattleStageRecordGuildInfo>();

	public GuildBattleStage Stage
	{
		[CompilerGenerated]
		get
		{
			return _0024PIA;
		}
		[CompilerGenerated]
		set
		{
			_0024PIA = value;
		}
	}
}
