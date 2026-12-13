using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalExtraActive : ActorSkillNonNormalAttackBase
{
	public ActorSkillNonNormalExtraActive(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024IoC(_1, _1, _1);
		BattleActorChar battleActorChar = _0024NeA();
		if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
		{
			_0024TdA()._0024iab(battleActorChar, ProcessImmuneType.ExtraActive);
			return;
		}
		battleActorChar._0024qI(_1: false, m_owner);
		_0024NFA(battleActorChar, (m_castProcess != null) ? m_castProcess.m_id : 0);
	}

	private void _0024NFA(BattleActorChar _1, int _1)
	{
		m_owner._0024XZA(m_owner, _1, _1, 0);
	}
}
