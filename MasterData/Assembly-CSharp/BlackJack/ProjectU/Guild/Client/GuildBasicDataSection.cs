using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildBasicDataSection : GuildBasicDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildBasicInfo proGuildBasicInfo = _1 as ProGuildBasicInfo;
		m_guildBasicInfo = PBTransformer._0024BAB(proGuildBasicInfo);
		_0024jcb((ushort)proGuildBasicInfo.Version, (ushort)proGuildBasicInfo.Version);
	}
}
