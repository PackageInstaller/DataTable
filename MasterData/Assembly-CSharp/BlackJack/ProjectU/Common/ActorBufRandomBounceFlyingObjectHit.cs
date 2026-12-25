using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRandomBounceFlyingObjectHit : ActorBufBounceFlyingObjectHit
{
	public ActorBufRandomBounceFlyingObjectHit(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill != null)
		{
			BattleActorChar battleActorChar = activeSkill._0024qeA();
			if (battleActorChar != null)
			{
				m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTargetActor(this, battleActorChar, battleActorChar, _0024EL(), _0024fL(), -1);
			}
		}
	}

	protected override List<int> _0024nLC()
	{
		List<int> list = new List<int>(m_confInfo.FuncParams);
		int num = list.get_Item(1);
		int num2 = list.get_Item(30);
		int num3 = _0024El()._0024Rgd(num2 - num + 1);
		list.set_Item(1, num + num3 - 1);
		return list;
	}

	protected override bool _0024NLC()
	{
		if (m_confInfo.FuncParams.Count > 31)
		{
			return m_confInfo.FuncParams.get_Item(31) > 0;
		}
		return false;
	}

	protected override bool _0024oLC()
	{
		return false;
	}

	protected override bool _0024OLC()
	{
		return false;
	}
}
