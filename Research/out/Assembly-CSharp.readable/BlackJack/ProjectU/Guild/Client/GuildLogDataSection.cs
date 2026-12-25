using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildLogDataSection : GuildLogDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProGuildLogDSInfo proGuildLogDSInfo = p1 as ProGuildLogDSInfo;
		foreach (ProGuildLogInfo logInfo in proGuildLogDSInfo.LogInfos)
		{
			m_guildLogs.Enqueue(PBTransformer._0024SbB(logInfo));
		}
		_0024PCb((ushort)proGuildLogDSInfo.Version, (ushort)proGuildLogDSInfo.Version);
	}
}
