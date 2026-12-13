namespace BlackJack.ProjectU.Common;

public class BattleActorCompControl : BattleActorCompBase, IBattleActorCompControl, IBattleActorComp, ICommonActorComp, IBattleActorControl
{
	private ControllerId _0024AN;

	public BattleActorCompControl(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public ControllerId _0024UJC()
	{
		return m_compBasicCtx._0024GFC()._0024oHA();
	}

	public void _0024vJC(ControllerId _1)
	{
		_0024AN = _1;
	}
}
