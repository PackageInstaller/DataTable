using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompEventDispatcher(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompEventDispatcher, IBattleActorEventDispatcher, IBattleActorComp, ICommonActorComp
{
	protected List<IBattleActorEventListener> m_listenerList = new List<IBattleActorEventListener>();

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024ObA();
		return true;
	}

	protected void _0024ObA()
	{
	}

	public void _0024HiC(IBattleActorEventListener _1)
	{
		if (!m_listenerList.Contains(_1))
		{
			m_listenerList.Add(_1);
		}
	}

	public void _0024iiC(IBattleActorEventListener _1)
	{
		m_listenerList.Remove(_1);
	}

	public void _0024IiC(BattleActorChar _1)
	{
		BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(_1);
		m_env._0024rfd(battleEventOnActorMove);
	}

	public void _0024jiC(int _1)
	{
		BattleEventOnActorTeleportBySkill battleEventOnActorTeleportBySkill = new BattleEventOnActorTeleportBySkill(_1);
		m_env._0024rfd(battleEventOnActorTeleportBySkill);
	}

	public void _0024JiC(int _1)
	{
		BattleEventOnActorExtraActive battleEventOnActorExtraActive = new BattleEventOnActorExtraActive(_1);
		m_env._0024rfd(battleEventOnActorExtraActive);
	}

	public void _0024kiC(CooperateDefendEventInfo _1)
	{
		BattleEventOnActorOnCooperateDefend battleEventOnActorOnCooperateDefend = new BattleEventOnActorOnCooperateDefend(_1.m_defender, _1);
		m_env._0024rfd(battleEventOnActorOnCooperateDefend);
	}

	public void _0024KiC(CooperateAttackEventInfo _1)
	{
		BattleEventOnActorOnCooperateAttack battleEventOnActorOnCooperateAttack = new BattleEventOnActorOnCooperateAttack(_1.m_cooperateAttacker, _1);
		m_env._0024rfd(battleEventOnActorOnCooperateAttack);
	}

	public void _0024liC(BattleActorChar _1, int _1)
	{
		BattleEventOnActorUseSkill battleEventOnActorUseSkill = new BattleEventOnActorUseSkill(_1, _1);
		m_env._0024rfd(battleEventOnActorUseSkill);
	}

	public void _0024LiC(BattleActorChar _1)
	{
		BattleEventOnActorEnterBattle battleEventOnActorEnterBattle = new BattleEventOnActorEnterBattle(_1);
		m_env._0024rfd(battleEventOnActorEnterBattle);
	}

	public void _0024miC(BattleActorChar _1)
	{
		BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle = new BattleEventOnActorLeaveBattle(_1);
		m_env._0024rfd(battleEventOnActorLeaveBattle);
	}

	public void _0024MiC(BattleActorChar _1)
	{
		BattleEventOnGuardAttackTrigger battleEventOnGuardAttackTrigger = new BattleEventOnGuardAttackTrigger(_1);
		m_env._0024rfd(battleEventOnGuardAttackTrigger);
	}

	public void _0024niC(BattleActorChar _1)
	{
		TeleportToFarPassThroughInfo teleportToFarPassThrough = m_owner._0024qsC()._0024Udd().TeleportToFarPassThrough;
		BattleEventTeleportToFar battleEventTeleportToFar = new BattleEventTeleportToFar(_1, teleportToFarPassThrough._0024MyA());
		m_env._0024rfd(battleEventTeleportToFar);
	}

	protected void _0024pbA(BattleActorBase _1, List<ActionProcess> _1)
	{
		m_listenerList.ForEach((IBattleActorEventListener battleActorEventListener) =>
		{
			battleActorEventListener._0024OrC(_1, _1);
		});
	}
}
