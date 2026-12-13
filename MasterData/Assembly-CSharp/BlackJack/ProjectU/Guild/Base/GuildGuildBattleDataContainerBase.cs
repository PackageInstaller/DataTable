namespace BlackJack.ProjectU.Guild.Base;

public class GuildGuildBattleDataContainerBase : IGuildGuildBattleDataContainerBase
{
	protected GuildGuildBattleDataSectionBase m_dsBase;

	public virtual void Init(GuildGuildBattleDataSectionBase _1)
	{
		m_dsBase = _1;
	}
}
