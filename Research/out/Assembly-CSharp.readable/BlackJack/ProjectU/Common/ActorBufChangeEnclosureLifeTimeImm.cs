using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeEnclosureLifeTimeImm : ActorBufTriggerable
{
	public ActorBufChangeEnclosureLifeTimeImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024FlC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024Yed();
		if (battleActorEnclosureBuf == null)
		{
			return;
		}
		int num = m_confInfo.FuncParams.get_Item(2);
		if (num != 0 && battleActorEnclosureBuf.Config.ID != num)
		{
			return;
		}
		int num2 = m_confInfo.FuncParams.get_Item(0);
		bool flag = BattleTeamTypeRelationship._0024bYA(m_owner, battleActorEnclosureBuf);
		if (num2 != 2 && !((num2 == 1) & flag) && (num2 != 0 || flag))
		{
			return;
		}
		int num3 = m_confInfo.FuncParams.get_Item(1);
		int num4 = ((m_confInfo.FuncParams.Count > 3) ? m_confInfo.FuncParams.get_Item(3) : 0);
		if (num4 > 0)
		{
			if (battleActorEnclosureBuf.ElapseTurn > num4)
			{
				return;
			}
			if (num3 > 0)
			{
				num3 = Math.Min(num3, num4 - battleActorEnclosureBuf.ElapseTurn);
				if (num3 == 0)
				{
					return;
				}
			}
		}
		battleActorEnclosureBuf._0024RBA(num3, p2: true);
	}
}
