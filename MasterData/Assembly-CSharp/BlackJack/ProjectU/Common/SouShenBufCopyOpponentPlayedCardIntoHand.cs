namespace BlackJack.ProjectU.Common;

public class SouShenBufCopyOpponentPlayedCardIntoHand(int _1, ISouShenBufEnv _1) : SouShenBufBase(_1, _1)
{
	private int _0024Yq = -1;

	protected override void _0024tQC(BattleEvent _1)
	{
		if (_1 is BattleEventAfterPlayCard battleEventAfterPlayCard && battleEventAfterPlayCard.Turn != _0024Yq && battleEventAfterPlayCard.Card != null && _0024iJA() is BattlePlayerCardGroup battlePlayerCardGroup)
		{
			IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = battlePlayerCardGroup._0024ZKA();
			if (battlePlayerCardGroupEnv != null)
			{
				battlePlayerCardGroupEnv._0024ZrC(battlePlayerCardGroup._0024FsC(), battleEventAfterPlayCard.Card._0024MLA(), SouShenCardSrcType.Get);
				_0024Yq = battleEventAfterPlayCard.Turn;
			}
		}
	}
}
