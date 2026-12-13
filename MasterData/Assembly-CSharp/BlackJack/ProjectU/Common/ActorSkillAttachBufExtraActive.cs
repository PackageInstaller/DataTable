using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufExtraActive : ActorSkillAttachBuf
{
	public ActorSkillAttachBufExtraActive(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024JH();
		if (battleActorChar == null || battleActorChar._0024MFC())
		{
			return false;
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024FSC(_1, _1, _1);
		BattleActorChar battleActorChar = _0024LeA();
		if (battleActorChar != null && !battleActorChar._0024MFC())
		{
			if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
			{
				_0024rdA()._0024Jab(battleActorChar, ProcessImmuneType.ExtraActive);
				return;
			}
			battleActorChar._0024qI(_1: false, m_owner);
			m_owner._0024zZA(m_owner, battleActorChar, (m_castProcess != null) ? m_castProcess.m_id : 0, 0);
		}
	}
}
