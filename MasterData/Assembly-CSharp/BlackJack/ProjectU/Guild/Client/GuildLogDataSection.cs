using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildLogDataSection : GuildLogDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildLogDSInfo proGuildLogDSInfo = _1 as ProGuildLogDSInfo;
		foreach (ProGuildLogInfo logInfo in proGuildLogDSInfo.LogInfos)
		{
			m_guildLogs.Enqueue(PBTransformer._0024FAB(logInfo));
		}
		_0024jcb((ushort)proGuildLogDSInfo.Version, (ushort)proGuildLogDSInfo.Version);
	}
}
