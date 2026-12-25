using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByTargetDistance : ActorBufPropertiesModifyCombatSingle
{
	public ActorBufPropertiesModifyCombatByTargetDistance(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	private int _0024oQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override PropertiesId _0024bMC()
	{
		return (PropertiesId)m_confInfo.FuncParams.get_Item(1);
	}

	protected override Fix64 _0024BMC()
	{
		int num = _0024OQ();
		if (num < _0024oQ())
		{
			return Fix64.Zero;
		}
		int num2 = ((_0024pQ() > num) ? num : _0024pQ());
		return (Fix64)(m_confInfo.FuncParams.get_Item(2) * (num2 - _0024oQ() + 1));
	}

	private int _0024OQ()
	{
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill == null)
		{
			return 0;
		}
		BattleActorBase battleActorBase;
		if (activeSkill._0024WtC() == m_owner)
		{
			List<BattleActorBase> list = activeSkill._0024cEA();
			if (list.Count == 0)
			{
				return 0;
			}
			battleActorBase = list.First();
		}
		else
		{
			battleActorBase = activeSkill._0024WtC();
		}
		return Grid2D._0024gFb(m_owner._0024GGC(), battleActorBase._0024GGC());
	}

	private int _0024pQ()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
