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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Bu(), _0024cu(), 0, _1: false, _1: false, _0024Cu());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive) || m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return false;
		}
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		List<BattleActorBase> list = _0024nFC();
		if (list != null && list.Count > 0)
		{
			int index = ((IBattleActorCompOwner)m_owner)._0024tNC()._0024NAd(list.Count);
			BattleActorBase battleActorBase = list.get_Item(index);
			_0024bu(battleActorBase as BattleActorChar);
		}
	}

	public override List<BattleActorBase> _0024nFC()
	{
		m_targets.Clear();
		foreach (BattleActorBase item in m_bufEffectTargetsCollector._0024YGC())
		{
			if (BattleTeamTypeRelationship._0024FyA(m_owner, item) || !m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
			{
				m_targets.Add(item);
			}
		}
		return m_targets;
	}

	private void _0024bu(BattleActorChar _1)
	{
		int num = 0;
		ActorSkillBase currentContextSkill = _0024El()._0024SYC().CurrentContextSkill;
		if (currentContextSkill != null)
		{
			num = currentContextSkill._0024toC();
		}
		BattlePassiveMoveHelper._0024zcb(_0024El(), m_owner, _1, num);
	}

	private int _0024Bu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024cu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private bool _0024Cu()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}
}
