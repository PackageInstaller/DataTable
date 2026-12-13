using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SouShenBufFactory
{
	public static SouShenBufBase _0024UJA(int _1, ISouShenBufEnv _1, ISouShenBufOwner _1 = null)
	{
		SouShenBufBase souShenBufBase = null;
		ConfigDataSouShenBufInfo configDataSouShenBufInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(_1);
		if (configDataSouShenBufInfo != null)
		{
			switch (configDataSouShenBufInfo.BufType)
			{
			case SouShenBufType.SouShenBufType_NumericalFix:
				souShenBufBase = new SouShenBufNumericalFix(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_CounterCard:
				souShenBufBase = new SouShenBufCounterCard(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_GetEmptyManaCrystal:
				souShenBufBase = new SouShenBufGetEmptyManaCrystal(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_AttachCardBufToSelf:
				souShenBufBase = new SouShenBufAttachCardBufToSelf(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_CopyOpponentPlayedCardIntoHand:
				souShenBufBase = new SouShenBufCopyOpponentPlayedCardIntoHand(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_TriggerEffect:
				souShenBufBase = new SouShenBufTriggerEffect(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_PutRandomCardToHandBySamePlayCardCostAndSetCost:
				souShenBufBase = new SouShenBufPutRandomCardToHandBySamePlayCardCostAndSetCost(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_DrawCardWhenFriendlyActorDoubleOrChaseAttack:
				souShenBufBase = new SouShenBufDrawCardWhenFriendlyActorDoubleOrChaseAttack(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_FixSelfCardCost:
				souShenBufBase = new SouShenBufFixSelfCardCost(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_Deathrattle:
				souShenBufBase = new SouShenBufDeathrattle(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_AttachBufToCardOrTrigger:
				souShenBufBase = new SouShenBufAttachBufToCardOrTrigger(_1, _1);
				break;
			case SouShenBufType.SouShenBufType_AccumCardCostFix:
				souShenBufBase = new SouShenBufAccumCardCostFix(_1, _1);
				break;
			}
		}
		souShenBufBase?._0024KJA(_1);
		return souShenBufBase;
	}
}
