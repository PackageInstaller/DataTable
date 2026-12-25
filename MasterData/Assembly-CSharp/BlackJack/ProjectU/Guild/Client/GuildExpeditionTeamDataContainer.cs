using System.Collections.Generic;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildExpeditionTeamDataContainer : GuildExpeditionTeamDataContainerBase, IGuildExpeditionTeamDataContainer, IGuildExpeditionTeamDataContainerBase
{
	private GuildExpeditionTeamDataSection m_ds;

	public override void Init(GuildExpeditionTeamDataSectionBase p1)
	{
		base.Init(p1);
		m_ds = p1 as GuildExpeditionTeamDataSection;
	}

	public GuildMemberExpeditionTeamInfo GetUserTeam()
	{
		return m_ds.m_userTeamInfo;
	}

	public void SetUserTeam(int p1, List<int> p2)
	{
		m_ds.m_userTeamInfo._0024Bh(p1, p2);
		m_ds._0024wHd();
	}

	public void SetTeamCD(int p1)
	{
		m_ds.m_userTeamInfo._0024ch(p1, p2: true);
		m_ds._0024wHd();
	}
}
