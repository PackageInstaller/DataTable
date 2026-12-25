namespace BlackJack.ProjectU.Common;

public abstract class StaticActorCompBase : CommonActorCompBase
{
	protected new readonly IStaticActorCompOwner m_owner;

	protected readonly IGamePlayerActorEnv m_env;

	protected StaticActorCompBase(IStaticActorCompOwner p1)
		: base(p1)
	{
		m_owner = p1;
		m_env = m_owner._0024xOd();
	}

	protected void _0024esb(string p1, params object[] p2)
	{
		m_owner._0024XOd()._0024yOd(p1, p2);
	}

	protected void _0024Esb(string p1, params object[] p2)
	{
		m_owner._0024XOd()._0024YOd(p1, p2);
	}

	protected void _0024fsb(string p1, params object[] p2)
	{
		m_owner._0024XOd()._0024zOd(p1, p2);
	}
}
