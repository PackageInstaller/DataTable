using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildExpeditionTeamDataSection : GuildExpeditionTeamDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public GuildMemberExpeditionTeamInfo m_userTeamInfo = new GuildMemberExpeditionTeamInfo();

	public override void ClearInitedData()
	{
		m_userTeamInfo._0024Dh();
	}

	public void InitFromPB(object p1)
	{
		ClearInitedData();
		foreach (ProGuildMemberExpeditionTeamInfo teamInfo in (p1 as ProGuildExpeditionTeamDSInfo).TeamInfos)
		{
			m_userTeamInfo._0024ZG(PBTransformer._0024lbB(teamInfo));
		}
	}
}
