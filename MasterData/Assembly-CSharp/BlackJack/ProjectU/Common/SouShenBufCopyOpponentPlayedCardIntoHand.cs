namespace BlackJack.ProjectU.Common;

public class SouShenBufCopyOpponentPlayedCardIntoHand(int p1, ISouShenBufEnv p2) : SouShenBufBase(p1, p2)
{
	private int _0024MQ = -1;

	protected override void _0024wwC(BattleEvent p1)
	{
		if (p1 is BattleEventAfterPlayCard battleEventAfterPlayCard && battleEventAfterPlayCard.Turn != _0024MQ && battleEventAfterPlayCard.Card != null && _0024CkA() is BattlePlayerCardGroup battlePlayerCardGroup)
		{
			IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = battlePlayerCardGroup._0024ulA();
			if (battlePlayerCardGroupEnv != null)
			{
				battlePlayerCardGroupEnv._0024CxC(battlePlayerCardGroup._0024IXC(), battleEventAfterPlayCard.Card._0024hmA(), SouShenCardSrcType.Get);
				_0024MQ = battleEventAfterPlayCard.Turn;
			}
		}
	}
}
