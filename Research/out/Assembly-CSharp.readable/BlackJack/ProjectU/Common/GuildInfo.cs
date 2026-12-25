using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GuildInfo
{
	public GuildBasicInfo m_basicInfo = new GuildBasicInfo();

	public GuildMemberDSInfo m_memberInfo = new GuildMemberDSInfo();

	public GuildMomentDSInfo m_momentDsInfo = new GuildMomentDSInfo();

	public GuildMissionDSInfo m_missionInfo = new GuildMissionDSInfo();
}
