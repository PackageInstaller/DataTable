using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildMomentDataSection : GuildMomentDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildMomentDSInfo proGuildMomentDSInfo = _1 as ProGuildMomentDSInfo;
		foreach (ProGuildMomentInfo momentInfo in proGuildMomentDSInfo.MomentInfos)
		{
			m_momentInfos.Add(PBTransformer._0024DAB(momentInfo));
		}
		_0024jcb((ushort)proGuildMomentDSInfo.Version, (ushort)proGuildMomentDSInfo.Version);
	}
}
