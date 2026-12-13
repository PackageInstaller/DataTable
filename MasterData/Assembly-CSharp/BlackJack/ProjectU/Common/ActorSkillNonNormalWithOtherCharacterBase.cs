using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillNonNormalWithOtherCharacterBase(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected readonly List<BattleActorChar> m_targetsPassiveMove = new List<BattleActorChar>();

	protected override void _0024uoC()
	{
		base._0024uoC();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(item._0024EbC());
		}
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToSelectGrid && !_1._0024fH((BattleActorChar)m_owner))
		{
			return false;
		}
		return true;
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_None)
		{
			return true;
		}
		return !m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override void _0024ZoC(bool _1)
	{
		ActorSkillHelper._0024EFA(this, m_targetsPassiveMove, _1);
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_targetsPassiveMove.Clear();
	}
}
