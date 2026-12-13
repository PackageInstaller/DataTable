namespace BlackJack.ProjectU.Common;

public abstract class StaticActorCompBase : CommonActorCompBase
{
	protected new readonly IStaticActorCompOwner m_owner;

	protected readonly IGamePlayerActorEnv m_env;

	protected StaticActorCompBase(IStaticActorCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
		m_env = m_owner._0024vNd();
	}

	protected void _0024Wrb(string _1, params object[] _1)
	{
		m_owner._0024VNd()._0024wNd(_1, _1);
	}

	protected void _0024xrb(string _1, params object[] _1)
	{
		m_owner._0024VNd()._0024WNd(_1, _1);
	}

	protected void _0024Xrb(string _1, params object[] _1)
	{
		m_owner._0024VNd()._0024xNd(_1, _1);
	}
}
