using System.Collections.Generic;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildExpeditionTeamDataContainer : GuildExpeditionTeamDataContainerBase, IGuildExpeditionTeamDataContainer, IGuildExpeditionTeamDataContainerBase
{
	private GuildExpeditionTeamDataSection m_ds;

	public override void Init(GuildExpeditionTeamDataSectionBase _1)
	{
		base.Init(_1);
		m_ds = _1 as GuildExpeditionTeamDataSection;
	}

	public GuildMemberExpeditionTeamInfo GetUserTeam()
	{
		return m_ds.m_userTeamInfo;
	}

	public void SetUserTeam(int _1, List<int> _1)
	{
		m_ds.m_userTeamInfo._0024bh(_1, _1);
		m_ds._0024scd();
	}

	public void SetTeamCD(int _1)
	{
		m_ds.m_userTeamInfo._0024Bh(_1, _1: true);
		m_ds._0024scd();
	}
}
