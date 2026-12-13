namespace BlackJack.ProjectU.Common;

public class SouShenBufCopyOpponentPlayedCardIntoHand(int _1, ISouShenBufEnv _1) : SouShenBufBase(_1, _1)
{
	private int _0024CQ = -1;

	protected override void _0024VvC(BattleEvent _1)
	{
		if (_1 is BattleEventAfterPlayCard battleEventAfterPlayCard && battleEventAfterPlayCard.Turn != _0024CQ && battleEventAfterPlayCard.Card != null && _0024MJA() is BattlePlayerCardGroup battlePlayerCardGroup)
		{
			IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = battlePlayerCardGroup._0024elA();
			if (battlePlayerCardGroupEnv != null)
			{
				battlePlayerCardGroupEnv._0024cwC(battlePlayerCardGroup._0024iWC(), battleEventAfterPlayCard.Card._0024rLA(), SouShenCardSrcType.Get);
				_0024CQ = battleEventAfterPlayCard.Turn;
			}
		}
	}
}
