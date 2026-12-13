using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeEnclosureLifeTimeImm : ActorBufTriggerable
{
	public ActorBufChangeEnclosureLifeTimeImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected override void _0024LFC()
	{
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024El()._0024UYC();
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
		bool flag = BattleTeamTypeRelationship._0024FyA(m_owner, battleActorEnclosureBuf);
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
		battleActorEnclosureBuf._0024pBA(num3, _1: true);
	}
}
