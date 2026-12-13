using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildActivityDataSection : GuildActivityDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildActivityDSInfo proGuildActivityDSInfo = _1 as ProGuildActivityDSInfo;
		foreach (ProGuildActivityInfo activityInfo in proGuildActivityDSInfo.ActivityInfos)
		{
			m_activityInfos.Add(PBTransformer._0024JAB(activityInfo));
		}
		m_lastSuccessExpeditionLevelId = proGuildActivityDSInfo.LastSuccessExpeditionLevelId;
		_0024jcb((ushort)proGuildActivityDSInfo.Version, (ushort)proGuildActivityDSInfo.Version);
	}
}
