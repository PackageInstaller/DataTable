using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class SouShenBufAttachBufToCardOrTrigger : SouShenBufBase
{
	public SouShenBufAttachBufToCardOrTrigger(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		if (!(p1 is BattleEventAfterPlayCard))
		{
			return;
		}
		int bufId = m_conf.P1;
		List<BattleSouShenCard> list = m_env._0024eXC();
		List<SouShenBufBase> list2 = m_env._0024fXC().ToList();
		foreach (BattleSouShenCard card in list)
		{
			SouShenBufBase souShenBufBase = list2.Find((SouShenBufBase souShenBufBase2) => souShenBufBase2._0024bkA() == bufId && souShenBufBase2._0024ckA() == card);
			if (souShenBufBase != null)
			{
				souShenBufBase._0024EkA(p1);
			}
			else
			{
				m_env._0024GXC(bufId, card);
			}
		}
	}
}
