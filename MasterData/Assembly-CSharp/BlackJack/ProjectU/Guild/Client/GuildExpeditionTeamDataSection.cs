using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildExpeditionTeamDataSection : GuildExpeditionTeamDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public GuildMemberExpeditionTeamInfo m_userTeamInfo = new GuildMemberExpeditionTeamInfo();

	public override void ClearInitedData()
	{
		m_userTeamInfo._0024dh();
	}

	public void InitFromPB(object _1)
	{
		ClearInitedData();
		foreach (ProGuildMemberExpeditionTeamInfo teamInfo in (_1 as ProGuildExpeditionTeamDSInfo).TeamInfos)
		{
			m_userTeamInfo._0024zG(PBTransformer._0024yaB(teamInfo));
		}
	}
}
