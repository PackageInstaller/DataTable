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
			m_guildLogs.Enqueue(PBTransformer._0024lAB(logInfo));
		}
		_0024Kcb((ushort)proGuildLogDSInfo.Version, (ushort)proGuildLogDSInfo.Version);
	}
}
