namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompBase : CommonActorCompBase, IBattleActorComp, ICommonActorComp
{
	protected new readonly IBattleActorCompOwner m_owner;

	protected readonly IBattleActorEnv m_env;

	protected IBattleActorCompBasicCtx m_compBasicCtx;

	protected IBattleCompMap m_compMap;

	protected BattleActorCompBase(IBattleActorCompOwner p1)
		: base(p1)
	{
		m_owner = p1;
		m_env = p1._0024OtC();
		m_compMap = ((IBattleCompOwner)m_env)._0024SDd();
	}

	public override bool _0024BoC()
	{
		m_compBasicCtx = m_owner._0024PtC();
		return true;
	}

	public override bool _0024coC()
	{
		return true;
	}
}
