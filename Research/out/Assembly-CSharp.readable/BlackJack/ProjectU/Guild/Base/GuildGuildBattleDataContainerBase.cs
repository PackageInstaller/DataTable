namespace BlackJack.ProjectU.Guild.Base;

public class GuildGuildBattleDataContainerBase : IGuildGuildBattleDataContainerBase
{
	protected GuildGuildBattleDataSectionBase m_dsBase;

	public virtual void Init(GuildGuildBattleDataSectionBase p1)
	{
		m_dsBase = p1;
	}
}
