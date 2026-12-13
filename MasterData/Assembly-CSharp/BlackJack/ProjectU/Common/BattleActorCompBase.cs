namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompBase : CommonActorCompBase, IBattleActorComp, ICommonActorComp
{
	protected new readonly IBattleActorCompOwner m_owner;

	protected readonly IBattleActorEnv m_env;

	protected IBattleActorCompBasicCtx m_compBasicCtx;

	protected IBattleCompMap m_compMap;

	protected BattleActorCompBase(IBattleActorCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
		m_env = _1._0024tNC();
		m_compMap = ((IBattleCompOwner)m_env)._0024OyC();
	}

	public override bool _0024GIC()
	{
		m_compBasicCtx = m_owner._0024uNC();
		return true;
	}

	public override bool _0024hIC()
	{
		return true;
	}
}
