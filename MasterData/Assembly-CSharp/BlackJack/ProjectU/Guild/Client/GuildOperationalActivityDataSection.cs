using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildOperationalActivityDataSection : GuildOperationalActivityDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildOperationalActivityDSInfo proGuildOperationalActivityDSInfo = _1 as ProGuildOperationalActivityDSInfo;
		_0024Kcb((ushort)proGuildOperationalActivityDSInfo.Version, (ushort)proGuildOperationalActivityDSInfo.Version);
		m_guildConveneOperationalActivityInfo = PBTransformer._0024tAB(proGuildOperationalActivityDSInfo.GuildConveneInfo);
	}
}
