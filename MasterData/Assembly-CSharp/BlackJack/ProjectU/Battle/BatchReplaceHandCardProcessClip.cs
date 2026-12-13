using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BatchReplaceHandCardProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessBatchReplaceHandCard actionProcessBatchReplaceHandCard))
		{
			Debug.LogError("BatchReplaceHandCardProcessClip process is null");
			End();
		}
		else if (isInstant)
		{
			End();
		}
		else if (actionProcessBatchReplaceHandCard.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(actionProcessBatchReplaceHandCard.m_controllerId, actionProcessBatchReplaceHandCard.m_removedCards);
			Singleton<SouShenBattleClientManager>.Instance.AddCardsToHand(actionProcessBatchReplaceHandCard.m_controllerId, actionProcessBatchReplaceHandCard.m_addedCards);
			Singleton<EventManager>.Instance._0024RNb(EventID.SouShenBattlePlayerInfoChange);
			End();
		}
		else
		{
			Singleton<EventManager>.Instance._0024tNb<List<BattleSouShenCard>, List<BattleSouShenCard>, Action>(EventID.SouShenBattleReplaceHandCards, actionProcessBatchReplaceHandCard.m_removedCards, actionProcessBatchReplaceHandCard.m_addedCards, OnPlayEnd);
		}
	}

	private void OnPlayEnd()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.SouShenBattlePlayerInfoChange);
		End();
	}
}
