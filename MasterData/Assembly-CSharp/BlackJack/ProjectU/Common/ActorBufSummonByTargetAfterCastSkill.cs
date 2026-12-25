using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonByTargetAfterCastSkill : ActorBufSummon
{
	public ActorBufSummonByTargetAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override Grid2D _0024ZnC()
	{
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill != null)
		{
			if (m_confInfo.FuncParams.get_Item(9) == 0)
			{
				return activeSkill._0024CEA()._0024DH();
			}
			if (m_confInfo.FuncParams.get_Item(9) == 1)
			{
				List<BattleActorBase> list = activeSkill._0024cEA();
				if (list != null && list.Count > 0)
				{
					int index = ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(list.Count);
					return list.get_Item(index)._0024GGC();
				}
			}
		}
		return m_owner._0024GGC();
	}

	protected override void _0024ANC(int p1)
	{
		if (m_confInfo.FuncParams.Count > 10)
		{
			m_inheritGodDemon = m_confInfo.FuncParams.get_Item(10) > 0;
		}
	}

	protected override bool _0024bNC()
	{
		return false;
	}
}
