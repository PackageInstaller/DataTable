namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompOperationalActivityBase : GuildCompBase, IGuildCompOperationalActivityBase, IGuildCompBase, IGuildOperationalActivityBase
{
	protected IGuildOperationalActivityDataContainerBase m_dcBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected GuildCompOperationalActivityBase(IGuildCompOwner p1, IGuildOperationalActivityDataContainerBase p2)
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
		m_compBasicBase = m_owner._0024cdC();
		return true;
	}

	public int _0024zCC(ulong p1)
	{
		return m_dcBase._0024NeC(p1);
	}
}
