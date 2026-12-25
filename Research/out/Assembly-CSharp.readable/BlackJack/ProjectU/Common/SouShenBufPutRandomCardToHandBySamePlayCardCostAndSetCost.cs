using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufPutRandomCardToHandBySamePlayCardCostAndSetCost : SouShenBufTriggerEffect
{
	public SouShenBufPutRandomCardToHandBySamePlayCardCostAndSetCost(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		if (!(p1 is BattleEventAfterPlayCard battleEventAfterPlayCard))
		{
			return;
		}
		int cardCost = battleEventAfterPlayCard.Cost;
		int p2 = _0024IkA();
		SouShenCardType cardType = _0024jkA();
		Predicate<ConfigDataSouShenCardInfo> p3 = (ConfigDataSouShenCardInfo configDataSouShenCardInfo) =>
		{
			if (configDataSouShenCardInfo.IsNPCOnly || configDataSouShenCardInfo.IsDisabled)
			{
				return false;
			}
			BattleType p4 = m_env._0024iXC();
			if (p4._0024qEb())
			{
				if (!configDataSouShenCardInfo.IsSupportSouShen)
				{
					return false;
				}
			}
			else if (p4._0024QEb() && !configDataSouShenCardInfo.IsSupportXiyou)
			{
				return false;
			}
			if (configDataSouShenCardInfo.InitCost / 100 != cardCost)
			{
				return false;
			}
			return (cardType == SouShenCardType.SouShenCardType_None || configDataSouShenCardInfo.CardType == cardType) ? true : false;
		};
		foreach (BattleSouShenCard item in m_env._0024mXC(p2, p3))
		{
			item._0024rmA(NumericalId.NumericalId_CardCost, NumericalALG.NumericalALG_Set, Fix64.Zero);
			m_env._0024MXC(item, SouShenCardSrcType.Get);
		}
	}

	private int _0024IkA()
	{
		return m_conf.P1;
	}

	private SouShenCardType _0024jkA()
	{
		return (SouShenCardType)m_conf.P2;
	}
}
