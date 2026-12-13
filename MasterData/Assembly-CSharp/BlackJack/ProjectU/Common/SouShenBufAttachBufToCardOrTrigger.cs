using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class SouShenBufAttachBufToCardOrTrigger : SouShenBufBase
{
	public SouShenBufAttachBufToCardOrTrigger(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024VvC(BattleEvent _1)
	{
		if (!(_1 is BattleEventAfterPlayCard))
		{
			return;
		}
		int bufId = m_conf.P1;
		List<BattleSouShenCard> list = m_env._0024DWC();
		List<SouShenBufBase> list2 = m_env._0024EWC().ToList();
		foreach (BattleSouShenCard card in list)
		{
			SouShenBufBase souShenBufBase = list2.Find((SouShenBufBase souShenBufBase2) => souShenBufBase2._0024lJA() == bufId && souShenBufBase2._0024mJA() == card);
			if (souShenBufBase != null)
			{
				souShenBufBase._0024OJA(_1);
			}
			else
			{
				m_env._0024gWC(bufId, card);
			}
		}
	}
}
