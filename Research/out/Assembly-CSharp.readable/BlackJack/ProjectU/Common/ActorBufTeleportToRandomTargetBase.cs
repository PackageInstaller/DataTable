using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTeleportToRandomTargetBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected readonly List<BattleActorBase> m_targets = new List<BattleActorBase>();

	protected ActorBufTeleportToRandomTargetBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Cu(), _0024du(), 0, p5: false, p6: false, _0024Du());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) || m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return false;
		}
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		List<BattleActorBase> list = _0024hlC();
		if (list != null && list.Count > 0)
		{
			int index = ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(list.Count);
			BattleActorBase battleActorBase = list.get_Item(index);
			_0024cu(battleActorBase as BattleActorChar);
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		m_targets.Clear();
		foreach (BattleActorBase item in m_bufEffectTargetsCollector._0024SmC())
		{
			if (BattleTeamTypeRelationship._0024bYA(m_owner, item) || !m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
			{
				m_targets.Add(item);
			}
		}
		return m_targets;
	}

	private void _0024cu(BattleActorChar p1)
	{
		int p2 = 0;
		ActorSkillBase currentContextSkill = _0024El()._0024Wed().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			p2 = currentContextSkill._0024PTC();
		}
		BattlePassiveMoveHelper._0024Fdb(_0024El(), m_owner, p1, p2);
	}

	private int _0024Cu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024du()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private bool _0024Du()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}
}
