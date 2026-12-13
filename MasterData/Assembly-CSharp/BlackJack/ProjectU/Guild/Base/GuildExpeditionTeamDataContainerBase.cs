namespace BlackJack.ProjectU.Guild.Base;

public class GuildExpeditionTeamDataContainerBase : IGuildExpeditionTeamDataContainerBase
{
	protected GuildExpeditionTeamDataSectionBase m_dsBase;

	public virtual void Init(GuildExpeditionTeamDataSectionBase _1)
	{
		m_dsBase = _1;
	}
}
