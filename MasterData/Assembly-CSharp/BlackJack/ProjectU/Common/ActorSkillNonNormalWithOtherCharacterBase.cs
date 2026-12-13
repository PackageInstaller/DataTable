using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillNonNormalWithOtherCharacterBase(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected readonly List<BattleActorChar> m_targetsPassiveMove = new List<BattleActorChar>();

	protected override void _0024rSC()
	{
		base._0024rSC();
		foreach (BattleActorChar item in m_targetsPassiveMove)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(item._0024AFC());
		}
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_TeleportToSelectGrid && !_1._0024FH((BattleActorChar)m_owner))
		{
			return false;
		}
		return true;
	}

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
		{
			return false;
		}
		if (m_conf.PositiveMove == PositveMoveType.PositveMoveType_None)
		{
			return true;
		}
		return !m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override void _0024wSC(bool _1)
	{
		ActorSkillHelper._0024CFA(this, m_targetsPassiveMove, _1);
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_targetsPassiveMove.Clear();
	}
}
