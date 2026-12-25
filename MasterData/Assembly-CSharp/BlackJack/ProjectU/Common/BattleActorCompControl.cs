namespace BlackJack.ProjectU.Common;

public class BattleActorCompControl : BattleActorCompBase, IBattleActorCompControl, IBattleActorComp, ICommonActorComp, IBattleActorControl
{
	private ControllerId _0024gN;

	public BattleActorCompControl(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public ControllerId _0024sKC()
	{
		return m_compBasicCtx._0024cGC()._0024CiA();
	}

	public void _0024SKC(ControllerId p1)
	{
		_0024gN = p1;
	}
}
