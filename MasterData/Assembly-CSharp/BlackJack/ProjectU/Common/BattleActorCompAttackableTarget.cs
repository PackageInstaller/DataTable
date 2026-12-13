using System;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompAttackableTarget : BattleActorCompBase, IBattleActorCompAttackableTarget, IBattleActorComp, ICommonActorComp, IBattleActorAttackableTarget
{
	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected BattleActorCompAttackableTarget(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compPropertiesCalc = m_owner._0024RsC();
		return true;
	}

	public void _0024qIC(DamageInfo _1)
	{
		throw new NotImplementedException();
	}
}
