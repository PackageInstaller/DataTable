using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildOperationalActivityDataSection : GuildOperationalActivityDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProGuildOperationalActivityDSInfo proGuildOperationalActivityDSInfo = p1 as ProGuildOperationalActivityDSInfo;
		_0024PCb((ushort)proGuildOperationalActivityDSInfo.Version, (ushort)proGuildOperationalActivityDSInfo.Version);
		m_guildConveneOperationalActivityInfo = PBTransformer._0024ABB(proGuildOperationalActivityDSInfo.GuildConveneInfo);
	}
}
