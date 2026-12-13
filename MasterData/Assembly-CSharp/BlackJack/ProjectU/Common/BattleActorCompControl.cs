namespace BlackJack.ProjectU.Common;

public class BattleActorCompControl : BattleActorCompBase, IBattleActorCompControl, IBattleActorComp, ICommonActorComp, IBattleActorControl
{
	private ControllerId _0024fN;

	public BattleActorCompControl(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public ControllerId _0024yfC()
	{
		return m_compBasicCtx._0024KbC()._0024rHA();
	}

	public void _0024YfC(ControllerId _1)
	{
		_0024fN = _1;
	}
}
