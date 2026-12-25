using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufActiveCondSelfHpPercent : SouShenBufActiveCondBase
{
	public SouShenBufActiveCondSelfHpPercent(ConfigDataSouShenActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024UwC(SouShenBufBase p1)
	{
		if (!(p1._0024ckA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024nmA();
		if (battleActorBase == null || battleActorBase._0024iGC())
		{
			return false;
		}
		int hpPercent = battleActorBase.GetHpPercent();
		int p2 = m_conf.P1;
		int p3 = m_conf.P2;
		return p2 switch
		{
			0 => hpPercent >= p3, 
			1 => hpPercent > p3, 
			2 => hpPercent <= p3, 
			3 => hpPercent < p3, 
			_ => false, 
		};
	}
}
