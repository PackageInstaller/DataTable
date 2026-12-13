using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompEventDispatcher(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompEventDispatcher, IBattleActorEventDispatcher, IBattleActorComp, ICommonActorComp
{
	protected List<IBattleActorEventListener> m_listenerList = new List<IBattleActorEventListener>();

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024qbA();
		return true;
	}

	protected void _0024qbA()
	{
	}

	public void _0024mDC(IBattleActorEventListener _1)
	{
		if (!m_listenerList.Contains(_1))
		{
			m_listenerList.Add(_1);
		}
	}

	public void _0024MDC(IBattleActorEventListener _1)
	{
		m_listenerList.Remove(_1);
	}

	public void _0024nDC(BattleActorChar _1)
	{
		BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(_1);
		m_env._0024pAd(battleEventOnActorMove);
	}

	public void _0024NDC(int _1)
	{
		BattleEventOnActorTeleportBySkill battleEventOnActorTeleportBySkill = new BattleEventOnActorTeleportBySkill(_1);
		m_env._0024pAd(battleEventOnActorTeleportBySkill);
	}

	public void _0024oDC(int _1)
	{
		BattleEventOnActorExtraActive battleEventOnActorExtraActive = new BattleEventOnActorExtraActive(_1);
		m_env._0024pAd(battleEventOnActorExtraActive);
	}

	public void _0024ODC(CooperateDefendEventInfo _1)
	{
		BattleEventOnActorOnCooperateDefend battleEventOnActorOnCooperateDefend = new BattleEventOnActorOnCooperateDefend(_1.m_defender, _1);
		m_env._0024pAd(battleEventOnActorOnCooperateDefend);
	}

	public void _0024pDC(CooperateAttackEventInfo _1)
	{
		BattleEventOnActorOnCooperateAttack battleEventOnActorOnCooperateAttack = new BattleEventOnActorOnCooperateAttack(_1.m_cooperateAttacker, _1);
		m_env._0024pAd(battleEventOnActorOnCooperateAttack);
	}

	public void _0024PDC(BattleActorChar _1, int _1)
	{
		BattleEventOnActorUseSkill battleEventOnActorUseSkill = new BattleEventOnActorUseSkill(_1, _1);
		m_env._0024pAd(battleEventOnActorUseSkill);
	}

	public void _0024qDC(BattleActorChar _1)
	{
		BattleEventOnActorEnterBattle battleEventOnActorEnterBattle = new BattleEventOnActorEnterBattle(_1);
		m_env._0024pAd(battleEventOnActorEnterBattle);
	}

	public void _0024QDC(BattleActorChar _1)
	{
		BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle = new BattleEventOnActorLeaveBattle(_1);
		m_env._0024pAd(battleEventOnActorLeaveBattle);
	}

	public void _0024rDC(BattleActorChar _1)
	{
		BattleEventOnGuardAttackTrigger battleEventOnGuardAttackTrigger = new BattleEventOnGuardAttackTrigger(_1);
		m_env._0024pAd(battleEventOnGuardAttackTrigger);
	}

	public void _0024RDC(BattleActorChar _1)
	{
		TeleportToFarPassThroughInfo teleportToFarPassThrough = m_owner._0024tNC()._0024SYC().TeleportToFarPassThrough;
		BattleEventTeleportToFar battleEventTeleportToFar = new BattleEventTeleportToFar(_1, teleportToFarPassThrough._0024lyA());
		m_env._0024pAd(battleEventTeleportToFar);
	}

	protected void _0024QbA(BattleActorBase _1, List<ActionProcess> _1)
	{
		m_listenerList.ForEach((IBattleActorEventListener battleActorEventListener) =>
		{
			battleActorEventListener._0024sMC(_1, _1);
		});
	}
}
