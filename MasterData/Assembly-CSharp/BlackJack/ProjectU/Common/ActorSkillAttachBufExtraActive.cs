using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufExtraActive : ActorSkillAttachBuf
{
	public ActorSkillAttachBufExtraActive(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024jH();
		if (battleActorChar == null || battleActorChar._0024QbC())
		{
			return false;
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024IoC(_1, _1, _1);
		BattleActorChar battleActorChar = _0024NeA();
		if (battleActorChar != null && !battleActorChar._0024QbC())
		{
			if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
			{
				_0024TdA()._0024iab(battleActorChar, ProcessImmuneType.ExtraActive);
				return;
			}
			battleActorChar._0024qI(_1: false, m_owner);
			m_owner._0024XZA(m_owner, battleActorChar, (m_castProcess != null) ? m_castProcess.m_id : 0, 0);
		}
	}
}
