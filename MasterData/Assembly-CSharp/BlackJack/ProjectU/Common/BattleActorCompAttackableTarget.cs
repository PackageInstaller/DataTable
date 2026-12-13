using System;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompAttackableTarget : BattleActorCompBase, IBattleActorCompAttackableTarget, IBattleActorComp, ICommonActorComp, IBattleActorAttackableTarget
{
	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected BattleActorCompAttackableTarget(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compPropertiesCalc = m_owner._0024UNC();
		return true;
	}

	public void _0024ueC(DamageInfo _1)
	{
		throw new NotImplementedException();
	}
}
