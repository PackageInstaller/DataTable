namespace BlackJack.ProjectU.Common;

public abstract class StaticActorCompBase : CommonActorCompBase
{
	protected new readonly IStaticActorCompOwner m_owner;

	protected readonly IGamePlayerActorEnv m_env;

	protected StaticActorCompBase(IStaticActorCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
		m_env = m_owner._0024sjd();
	}

	protected void _0024Trb(string _1, params object[] _1)
	{
		m_owner._0024Sjd()._0024tjd(_1, _1);
	}

	protected void _0024urb(string _1, params object[] _1)
	{
		m_owner._0024Sjd()._0024Tjd(_1, _1);
	}

	protected void _0024Urb(string _1, params object[] _1)
	{
		m_owner._0024Sjd()._0024ujd(_1, _1);
	}
}
