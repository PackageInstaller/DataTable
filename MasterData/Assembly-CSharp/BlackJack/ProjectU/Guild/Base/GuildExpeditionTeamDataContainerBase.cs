namespace BlackJack.ProjectU.Guild.Base;

public class GuildExpeditionTeamDataContainerBase : IGuildExpeditionTeamDataContainerBase
{
	protected GuildExpeditionTeamDataSectionBase m_dsBase;

	public virtual void Init(GuildExpeditionTeamDataSectionBase p1)
	{
		m_dsBase = p1;
	}
}
