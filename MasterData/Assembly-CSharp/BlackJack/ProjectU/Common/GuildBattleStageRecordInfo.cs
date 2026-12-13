using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleStageRecordInfo
{
	[CompilerGenerated]
	private GuildBattleStage _0024SIA;

	public List<GuildBattleStageRecordGuildInfo> GuildInfos = new List<GuildBattleStageRecordGuildInfo>();

	public GuildBattleStage Stage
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
