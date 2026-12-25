using System;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompAttackableTarget : BattleActorCompBase, IBattleActorCompAttackableTarget, IBattleActorComp, ICommonActorComp, IBattleActorAttackableTarget
{
	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected BattleActorCompAttackableTarget(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compPropertiesCalc = m_owner._0024qtC();
		return true;
	}

	public void _0024mJC(DamageInfo p1)
	{
		throw new NotImplementedException();
	}
}
