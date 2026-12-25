using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildActivityDataSection : GuildActivityDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProGuildActivityDSInfo proGuildActivityDSInfo = p1 as ProGuildActivityDSInfo;
		foreach (ProGuildActivityInfo activityInfo in proGuildActivityDSInfo.ActivityInfos)
		{
			m_activityInfos.Add(PBTransformer._0024WbB(activityInfo));
		}
		m_lastSuccessExpeditionLevelId = proGuildActivityDSInfo.LastSuccessExpeditionLevelId;
		_0024PCb((ushort)proGuildActivityDSInfo.Version, (ushort)proGuildActivityDSInfo.Version);
	}
}
