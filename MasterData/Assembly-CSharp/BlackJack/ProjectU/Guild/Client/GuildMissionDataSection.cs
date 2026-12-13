using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildMissionDataSection : GuildMissionDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildMissionDSInfo proGuildMissionDSInfo = _1 as ProGuildMissionDSInfo;
		foreach (ProGuildMissionInfo missionInfo in proGuildMissionDSInfo.MissionInfos)
		{
			m_guildMissionInfos.Add(PBTransformer._0024EAB(missionInfo));
		}
		_0024jcb((ushort)proGuildMissionDSInfo.Version, (ushort)proGuildMissionDSInfo.Version);
	}
}
