using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildMissionDataSection : GuildMissionDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ProGuildMissionDSInfo proGuildMissionDSInfo = p1 as ProGuildMissionDSInfo;
		foreach (ProGuildMissionInfo missionInfo in proGuildMissionDSInfo.MissionInfos)
		{
			m_guildMissionInfos.Add(PBTransformer._0024RbB(missionInfo));
		}
		_0024PCb((ushort)proGuildMissionDSInfo.Version, (ushort)proGuildMissionDSInfo.Version);
	}
}
