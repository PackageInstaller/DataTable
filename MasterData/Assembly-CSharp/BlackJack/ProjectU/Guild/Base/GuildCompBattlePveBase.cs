namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompBattlePveBase : GuildCompBase, IGuildCompBattlePveBase, IGuildCompBase, IGuildBattlePveBase
{
	protected IGuildBattlePveDataContainerBase m_dcBase;

	protected GuildCompBattlePveBase(IGuildCompOwner p1, IGuildBattlePveDataContainerBase p2)
		: base(p1)
	{
		m_dcBase = p2;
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
