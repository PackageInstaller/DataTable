using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class SouShenBufAttachBufToCardOrTrigger : SouShenBufBase
{
	public SouShenBufAttachBufToCardOrTrigger(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024tQC(BattleEvent _1)
	{
		if (!(_1 is BattleEventAfterPlayCard))
		{
			return;
		}
		int bufId = m_conf.P1;
		List<BattleSouShenCard> list = m_env._0024bsC();
		List<SouShenBufBase> list2 = m_env._0024csC().ToList();
		foreach (BattleSouShenCard card in list)
		{
			SouShenBufBase souShenBufBase = list2.Find((SouShenBufBase souShenBufBase2) => souShenBufBase2._0024GJA() == bufId && souShenBufBase2._0024HJA() == card);
			if (souShenBufBase != null)
			{
				souShenBufBase._0024kJA(_1);
			}
			else
			{
				m_env._0024DsC(bufId, card);
			}
		}
	}
}
