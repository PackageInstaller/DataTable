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

	private int _0024NQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override PropertiesId _0024hhC()
	{
		return (PropertiesId)m_confInfo.FuncParams.get_Item(1);
	}

	protected override Fix64 _0024HhC()
	{
		int num = _0024oQ();
		if (num < _0024NQ())
		{
			return Fix64.Zero;
		}
		int num2 = ((_0024OQ() > num) ? num : _0024OQ());
		return (Fix64)(m_confInfo.FuncParams.get_Item(2) * (num2 - _0024NQ() + 1));
	}

	private int _0024oQ()
	{
		ActorSkillBase activeSkill = _0024El()._0024SYC().ActiveSkill;
		if (activeSkill == null)
		{
			return 0;
		}
		BattleActorBase battleActorBase;
		if (activeSkill._0024boC() == m_owner)
		{
			List<BattleActorBase> list = activeSkill._0024ZeA();
			if (list.Count == 0)
			{
				return 0;
			}
			battleActorBase = list.First();
		}
		else
		{
			battleActorBase = activeSkill._0024boC();
		}
		return Grid2D._0024YEb(m_owner._0024pbC(), battleActorBase._0024pbC());
	}

	private int _0024OQ()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
