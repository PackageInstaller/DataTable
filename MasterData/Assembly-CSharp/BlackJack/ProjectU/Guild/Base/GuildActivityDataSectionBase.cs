using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildActivityDataSectionBase : GuildSelfDataSectionBase
{
	public List<GuildActivityInfo> m_activityInfos = new List<GuildActivityInfo>();

	public int m_lastSuccessExpeditionLevelId;

	public override void ClearInitedData()
	{
		m_activityInfos.Clear();
		m_lastSuccessExpeditionLevelId = 0;
	}

	public override GuildDataSectionId _0024WdC()
	{
		return GuildDataSectionId.ActivityDS;
	}
}
