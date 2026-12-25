using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufActiveCondSelfLastTurnBeDamaged : SouShenBufActiveCondBase
{
	public SouShenBufActiveCondSelfLastTurnBeDamaged(ConfigDataSouShenActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024UwC(SouShenBufBase p1)
	{
		if (!(p1._0024ckA() is BattleSouShenCard battleSouShenCard) || battleSouShenCard._0024nmA() == null)
		{
			return false;
		}
		if (!(p1._0024CkA() is BattlePlayerCardGroup battlePlayerCardGroup))
		{
			return false;
		}
		IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = battlePlayerCardGroup._0024ulA();
		if (battlePlayerCardGroupEnv == null)
		{
			return false;
		}
		SouShenCardStat souShenCardStat = battlePlayerCardGroupEnv._0024NxC(battleSouShenCard._0024imA());
		if (souShenCardStat == null || souShenCardStat.PlayedTurn == battlePlayerCardGroupEnv._0024fxC())
		{
			return false;
		}
		int num = 0;
		foreach (SouShenCardDamageInfo beHitDamageInfo in souShenCardStat.BeHitDamageInfoList)
		{
			if (beHitDamageInfo.Turn == battlePlayerCardGroupEnv._0024fxC() - 1)
			{
				num += beHitDamageInfo.Damage;
			}
		}
		int p2 = m_conf.P1;
		int p3 = m_conf.P2;
		return p2 switch
		{
			0 => num <= p3, 
			1 => num < p3, 
			2 => num >= p3, 
			3 => num > p3, 
			_ => false, 
		};
	}
}
