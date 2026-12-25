using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillAttachBufExtraActive : ActorSkillAttachBuf
{
	public ActorSkillAttachBufExtraActive(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		BattleActorChar battleActorChar = p1._0024JH();
		if (battleActorChar == null || battleActorChar._0024iGC())
		{
			return false;
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		base._0024eTC(p1, p2, p3);
		BattleActorChar battleActorChar = _0024qeA();
		if (battleActorChar != null && !battleActorChar._0024iGC())
		{
			if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
			{
				_0024wdA()._0024oAb(battleActorChar, ProcessImmuneType.ExtraActive);
				return;
			}
			battleActorChar._0024qI(p1: false, m_owner);
			m_owner._0024DAb(m_owner, battleActorChar, (m_castProcess != null) ? m_castProcess.m_id : 0, 0);
		}
	}
}
