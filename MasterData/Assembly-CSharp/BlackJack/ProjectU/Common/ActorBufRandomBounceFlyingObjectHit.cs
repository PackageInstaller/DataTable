using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRandomBounceFlyingObjectHit : ActorBufBounceFlyingObjectHit
{
	public ActorBufRandomBounceFlyingObjectHit(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill != null)
		{
			BattleActorChar battleActorChar = activeSkill._0024LeA();
			if (battleActorChar != null)
			{
				m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTargetActor(this, battleActorChar, battleActorChar, _0024EL(), _0024fL(), -1);
			}
		}
	}

	protected override List<int> _0024PKC()
	{
		List<int> list = new List<int>(m_confInfo.FuncParams);
		int num = list.get_Item(1);
		int num2 = list.get_Item(30);
		int num3 = _0024El()._0024Pfd(num2 - num + 1);
		list.set_Item(1, num + num3 - 1);
		return list;
	}

	protected override bool _0024qKC()
	{
		if (m_confInfo.FuncParams.Count > 31)
		{
			return m_confInfo.FuncParams.get_Item(31) > 0;
		}
		return false;
	}

	protected override bool _0024QKC()
	{
		return false;
	}

	protected override bool _0024rKC()
	{
		return false;
	}
}
