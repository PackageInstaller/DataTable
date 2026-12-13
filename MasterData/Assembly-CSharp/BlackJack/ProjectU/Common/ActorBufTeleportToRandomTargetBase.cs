using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTeleportToRandomTargetBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected readonly List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected ActorBufTeleportToRandomTargetBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024bu(), _0024Bu(), 0, _1: false, _1: false, _0024cu());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) || m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return false;
		}
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		List<BattleActorBase> list = _0024JkC();
		if (list != null && list.Count > 0)
		{
			int index = ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(list.Count);
			BattleActorBase battleActorBase = list.get_Item(index);
			_0024Au(battleActorBase as BattleActorChar);
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		m_targets.Clear();
		foreach (BattleActorBase item in m_bufEffectTargetsCollector._0024vlC())
		{
			if (BattleTeamTypeRelationship._0024hyA(m_owner, item) || !m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
			{
				m_targets.Add(item);
			}
		}
		return m_targets;
	}

	private void _0024Au(BattleActorChar _1)
	{
		int num = 0;
		ActorSkillBase currentContextSkill = _0024El()._0024Udd().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			num = currentContextSkill._0024qSC();
		}
		BattlePassiveMoveHelper._0024ACb(_0024El(), m_owner, _1, num);
	}

	private int _0024bu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Bu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private bool _0024cu()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}
}
