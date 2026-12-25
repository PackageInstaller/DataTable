using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SouShenBufFactory
{
	public static SouShenBufBase _0024KkA(int p1, ISouShenBufEnv p2, ISouShenBufOwner p3 = null)
	{
		SouShenBufBase souShenBufBase = null;
		ConfigDataSouShenBufInfo configDataSouShenBufInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(p1);
		if (configDataSouShenBufInfo != null)
		{
			switch (configDataSouShenBufInfo.BufType)
			{
			case SouShenBufType.SouShenBufType_NumericalFix:
				souShenBufBase = new SouShenBufNumericalFix(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_CounterCard:
				souShenBufBase = new SouShenBufCounterCard(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_GetEmptyManaCrystal:
				souShenBufBase = new SouShenBufGetEmptyManaCrystal(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_AttachCardBufToSelf:
				souShenBufBase = new SouShenBufAttachCardBufToSelf(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_CopyOpponentPlayedCardIntoHand:
				souShenBufBase = new SouShenBufCopyOpponentPlayedCardIntoHand(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_TriggerEffect:
				souShenBufBase = new SouShenBufTriggerEffect(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_PutRandomCardToHandBySamePlayCardCostAndSetCost:
				souShenBufBase = new SouShenBufPutRandomCardToHandBySamePlayCardCostAndSetCost(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_DrawCardWhenFriendlyActorDoubleOrChaseAttack:
				souShenBufBase = new SouShenBufDrawCardWhenFriendlyActorDoubleOrChaseAttack(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_FixSelfCardCost:
				souShenBufBase = new SouShenBufFixSelfCardCost(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_Deathrattle:
				souShenBufBase = new SouShenBufDeathrattle(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_AttachBufToCardOrTrigger:
				souShenBufBase = new SouShenBufAttachBufToCardOrTrigger(p1, p2);
				break;
			case SouShenBufType.SouShenBufType_AccumCardCostFix:
				souShenBufBase = new SouShenBufAccumCardCostFix(p1, p2);
				break;
			}
		}
		souShenBufBase?._0024AkA(p3);
		return souShenBufBase;
	}
}
