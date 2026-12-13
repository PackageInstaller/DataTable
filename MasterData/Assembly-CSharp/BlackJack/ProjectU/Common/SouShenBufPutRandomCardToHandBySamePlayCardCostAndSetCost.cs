using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class SouShenBufPutRandomCardToHandBySamePlayCardCostAndSetCost : SouShenBufTriggerEffect
{
	public SouShenBufPutRandomCardToHandBySamePlayCardCostAndSetCost(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024tQC(BattleEvent _1)
	{
		if (!(_1 is BattleEventAfterPlayCard battleEventAfterPlayCard))
		{
			return;
		}
		int cardCost = battleEventAfterPlayCard.Cost;
		int num = _0024oJA();
		SouShenCardType cardType = _0024OJA();
		Predicate<ConfigDataSouShenCardInfo> predicate = (ConfigDataSouShenCardInfo configDataSouShenCardInfo) =>
		{
			if (configDataSouShenCardInfo.IsNPCOnly || configDataSouShenCardInfo.IsDisabled)
			{
				return false;
			}
			BattleType battleType = m_env._0024fsC();
			if (battleType._0024jeb())
			{
				if (!configDataSouShenCardInfo.IsSupportSouShen)
				{
					return false;
				}
			}
			else if (battleType._0024Jeb() && !configDataSouShenCardInfo.IsSupportXiyou)
			{
				return false;
			}
			if (configDataSouShenCardInfo.InitCost / 100 != cardCost)
			{
				return false;
			}
			return (cardType == SouShenCardType.SouShenCardType_None || configDataSouShenCardInfo.CardType == cardType) ? true : false;
		};
		foreach (BattleSouShenCard item in m_env._0024jsC(num, predicate))
		{
			item._0024WLA(NumericalId.NumericalId_CardCost, NumericalALG.NumericalALG_Set, Fix64.Zero);
			m_env._0024JsC(item, SouShenCardSrcType.Get);
		}
	}

	private int _0024oJA()
	{
		return m_conf.P1;
	}

	private SouShenCardType _0024OJA()
	{
		return (SouShenCardType)m_conf.P2;
	}
}
