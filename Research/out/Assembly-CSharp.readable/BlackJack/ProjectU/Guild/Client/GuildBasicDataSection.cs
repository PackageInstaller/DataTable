using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildBasicDataSection : GuildBasicDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProGuildBasicInfo proGuildBasicInfo = p1 as ProGuildBasicInfo;
		m_guildBasicInfo = PBTransformer._0024ObB(proGuildBasicInfo);
		_0024PCb((ushort)proGuildBasicInfo.Version, (ushort)proGuildBasicInfo.Version);
	}
}
