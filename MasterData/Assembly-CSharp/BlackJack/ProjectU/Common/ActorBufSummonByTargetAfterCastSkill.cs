using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonByTargetAfterCastSkill : ActorBufSummon
{
	public ActorBufSummonByTargetAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override Grid2D _0024cMC()
	{
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill != null)
		{
			if (m_confInfo.FuncParams.get_Item(9) == 0)
			{
				return activeSkill._0024yeA()._0024DH();
			}
			if (m_confInfo.FuncParams.get_Item(9) == 1)
			{
				List<BattleActorBase> list = activeSkill._0024XeA();
				if (list != null && list.Count > 0)
				{
					int index = ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(list.Count);
					return list.get_Item(index)._0024lFC();
				}
			}
		}
		return m_owner._0024lFC();
	}

	protected override void _0024dMC(int _1)
	{
		if (m_confInfo.FuncParams.Count > 10)
		{
			m_inheritGodDemon = m_confInfo.FuncParams.get_Item(10) > 0;
		}
	}

	protected override bool _0024DMC()
	{
		return false;
	}
}
