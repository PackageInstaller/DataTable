using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompEventDispatcher(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompEventDispatcher, IBattleActorEventDispatcher, IBattleActorComp, ICommonActorComp
{
	protected List<IBattleActorEventListener> m_listenerList = new List<IBattleActorEventListener>();

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024SbA();
		return true;
	}

	protected void _0024SbA()
	{
	}

	public void _0024DjC(IBattleActorEventListener p1)
	{
		if (!m_listenerList.Contains(p1))
		{
			m_listenerList.Add(p1);
		}
	}

	public void _0024ejC(IBattleActorEventListener p1)
	{
		m_listenerList.Remove(p1);
	}

	public void _0024EjC(BattleActorChar p1)
	{
		BattleEventOnActorMove p2 = new BattleEventOnActorMove(p1);
		m_env._0024tgd(p2);
	}

	public void _0024fjC(int p1)
	{
		BattleEventOnActorTeleportBySkill p2 = new BattleEventOnActorTeleportBySkill(p1);
		m_env._0024tgd(p2);
	}

	public void _0024FjC(int p1)
	{
		BattleEventOnActorExtraActive p2 = new BattleEventOnActorExtraActive(p1);
		m_env._0024tgd(p2);
	}

	public void _0024gjC(CooperateDefendEventInfo p1)
	{
		BattleEventOnActorOnCooperateDefend p2 = new BattleEventOnActorOnCooperateDefend(p1.m_defender, p1);
		m_env._0024tgd(p2);
	}

	public void _0024GjC(CooperateAttackEventInfo p1)
	{
		BattleEventOnActorOnCooperateAttack p2 = new BattleEventOnActorOnCooperateAttack(p1.m_cooperateAttacker, p1);
		m_env._0024tgd(p2);
	}

	public void _0024hjC(BattleActorChar p1, int p2)
	{
		BattleEventOnActorUseSkill p3 = new BattleEventOnActorUseSkill(p1, p2);
		m_env._0024tgd(p3);
	}

	public void _0024HjC(BattleActorChar p1)
	{
		BattleEventOnActorEnterBattle p2 = new BattleEventOnActorEnterBattle(p1);
		m_env._0024tgd(p2);
	}

	public void _0024ijC(BattleActorChar p1)
	{
		BattleEventOnActorLeaveBattle p2 = new BattleEventOnActorLeaveBattle(p1);
		m_env._0024tgd(p2);
	}

	public void _0024IjC(BattleActorChar p1)
	{
		BattleEventOnGuardAttackTrigger p2 = new BattleEventOnGuardAttackTrigger(p1);
		m_env._0024tgd(p2);
	}

	public void _0024jjC(BattleActorChar p1)
	{
		TeleportToFarPassThroughInfo teleportToFarPassThrough = m_owner._0024OtC()._0024Wed().TeleportToFarPassThrough;
		BattleEventTeleportToFar p2 = new BattleEventTeleportToFar(p1, teleportToFarPassThrough._0024GYA());
		m_env._0024tgd(p2);
	}

	protected void _0024tbA(BattleActorBase p1, List<ActionProcess> p2)
	{
		m_listenerList.ForEach((IBattleActorEventListener battleActorEventListener) =>
		{
			battleActorEventListener._0024nsC(p1, p2);
		});
	}
}
