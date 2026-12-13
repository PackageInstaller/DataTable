using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufActiveCondSelfLastTurnBeDamaged : SouShenBufActiveCondBase
{
	public SouShenBufActiveCondSelfLastTurnBeDamaged(ConfigDataSouShenActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024uvC(SouShenBufBase _1)
	{
		if (!(_1._0024mJA() is BattleSouShenCard battleSouShenCard) || battleSouShenCard._0024xLA() == null)
		{
			return false;
		}
		if (!(_1._0024MJA() is BattlePlayerCardGroup battlePlayerCardGroup))
		{
			return false;
		}
		IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = battlePlayerCardGroup._0024elA();
		if (battlePlayerCardGroupEnv == null)
		{
			return false;
		}
		SouShenCardStat souShenCardStat = battlePlayerCardGroupEnv._0024nwC(battleSouShenCard._0024sLA());
		if (souShenCardStat == null || souShenCardStat.PlayedTurn == battlePlayerCardGroupEnv._0024EwC())
		{
			return false;
		}
		int num = 0;
		foreach (SouShenCardDamageInfo beHitDamageInfo in souShenCardStat.BeHitDamageInfoList)
		{
			if (beHitDamageInfo.Turn == battlePlayerCardGroupEnv._0024EwC() - 1)
			{
				num += beHitDamageInfo.Damage;
			}
		}
		int p = m_conf.P1;
		int p2 = m_conf.P2;
		return p switch
		{
			0 => num <= p2, 
			1 => num < p2, 
			2 => num >= p2, 
			3 => num > p2, 
			_ => false, 
		};
	}
}
