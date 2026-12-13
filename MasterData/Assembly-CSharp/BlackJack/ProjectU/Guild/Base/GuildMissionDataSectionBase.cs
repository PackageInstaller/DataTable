using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMissionDataSectionBase : GuildSelfDataSectionBase
{
	public List<GuildMissionInfo> m_guildMissionInfos = new List<GuildMissionInfo>();

	public override void ClearInitedData()
	{
		m_guildMissionInfos.Clear();
	}

	public override GuildDataSectionId _0024Azc()
	{
		return GuildDataSectionId.MissionDS;
	}
}
