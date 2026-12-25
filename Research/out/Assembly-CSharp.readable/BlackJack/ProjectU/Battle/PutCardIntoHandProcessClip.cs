using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PutCardIntoHandProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessPutCardIntoHand actionProcessPutCardIntoHand))
		{
			Debug.LogError("PutCardIntoHandProcessClip process is null");
			End();
		}
		else if (isInstant)
		{
			End();
		}
		else if (actionProcessPutCardIntoHand.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			Singleton<SouShenBattleClientManager>.Instance.AddCardToHand(actionProcessPutCardIntoHand.m_controllerId, actionProcessPutCardIntoHand.m_card._0024imA());
			Singleton<EventManager>.Instance._0024bOb(EventID.SouShenBattlePlayerInfoChange);
			End();
		}
		else
		{
			Debug.Log("PutCardIntoHandProcessClip start");
			bool p = actionProcessPutCardIntoHand.m_src != SouShenCardSrcType.Get;
			Singleton<EventManager>.Instance._0024COb<BattleSouShenCard, bool, Action>(EventID.SouShenBattlePutCardIntoHand, actionProcessPutCardIntoHand.m_card, p, OnPlayEnd);
		}
	}

	private void OnPlayEnd()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.SouShenBattlePlayerInfoChange);
		End();
	}
}
