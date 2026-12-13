namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompOperationalActivityBase : GuildCompBase, IGuildCompOperationalActivityBase, IGuildCompBase, IGuildOperationalActivityBase
{
	protected IGuildOperationalActivityDataContainerBase m_dcBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected GuildCompOperationalActivityBase(IGuildCompOwner _1, IGuildOperationalActivityDataContainerBase _1)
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
		m_compBasicBase = m_owner._0024lXc();
		return true;
	}

	public int _0024iXc(ulong _1)
	{
		return m_dcBase._0024WYc(_1);
	}
}
