namespace BlackJack.ProjectU.Guild.Base;

public class GuildBattlePveDataContainerBase : IGuildBattlePveDataContainerBase
{
	protected GuildBattlePveDataSectionBase m_dsBase;

	public virtual void Init(GuildBattlePveDataSectionBase p1)
	{
		m_dsBase = p1;
	}
}
