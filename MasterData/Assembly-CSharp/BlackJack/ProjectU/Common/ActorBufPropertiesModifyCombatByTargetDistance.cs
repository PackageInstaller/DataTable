using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByTargetDistance : ActorBufPropertiesModifyCombatSingle
{
	public ActorBufPropertiesModifyCombatByTargetDistance(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	private int _0024nQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override PropertiesId _0024DLC()
	{
		return (PropertiesId)m_confInfo.FuncParams.get_Item(1);
	}

	protected override Fix64 _0024eLC()
	{
		int num = _0024NQ();
		if (num < _0024nQ())
		{
			return Fix64.Zero;
		}
		int num2 = ((_0024oQ() > num) ? num : _0024oQ());
		return (Fix64)(m_confInfo.FuncParams.get_Item(2) * (num2 - _0024nQ() + 1));
	}

	private int _0024NQ()
	{
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill == null)
		{
			return 0;
		}
		BattleActorBase battleActorBase;
		if (activeSkill._0024ysC() == m_owner)
		{
			List<BattleActorBase> list = activeSkill._0024XeA();
			if (list.Count == 0)
			{
				return 0;
			}
			battleActorBase = list.First();
		}
		else
		{
			battleActorBase = activeSkill._0024ysC();
		}
		return Grid2D._0024afb(m_owner._0024lFC(), battleActorBase._0024lFC());
	}

	private int _0024oQ()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
