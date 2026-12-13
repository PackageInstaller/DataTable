using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufActiveCondSelfHpPercent : SouShenBufActiveCondBase
{
	public SouShenBufActiveCondSelfHpPercent(ConfigDataSouShenActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024RQC(SouShenBufBase _1)
	{
		if (!(_1._0024HJA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024SLA();
		if (battleActorBase == null || battleActorBase._0024QbC())
		{
			return false;
		}
		int hpPercent = battleActorBase.GetHpPercent();
		int p = m_conf.P1;
		int p2 = m_conf.P2;
		return p switch
		{
			0 => hpPercent >= p2, 
			1 => hpPercent > p2, 
			2 => hpPercent <= p2, 
			3 => hpPercent < p2, 
			_ => false, 
		};
	}
}
