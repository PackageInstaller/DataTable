namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompBattlePveBase : GuildCompBase, IGuildCompBattlePveBase, IGuildCompBase, IGuildBattlePveBase
{
	protected IGuildBattlePveDataContainerBase m_dcBase;

	protected GuildCompBattlePveBase(IGuildCompOwner _1, IGuildBattlePveDataContainerBase _1)
		: base(_1)
	{
		m_dcBase = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		return true;
	}
}
