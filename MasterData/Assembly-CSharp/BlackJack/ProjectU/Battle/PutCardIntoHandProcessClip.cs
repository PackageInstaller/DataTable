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
			Singleton<SouShenBattleClientManager>.Instance.AddCardToHand(actionProcessPutCardIntoHand.m_controllerId, actionProcessPutCardIntoHand.m_card._0024NLA());
			Singleton<EventManager>.Instance._0024RNb(EventID.SouShenBattlePlayerInfoChange);
			End();
		}
		else
		{
			Debug.Log("PutCardIntoHandProcessClip start");
			bool flag = actionProcessPutCardIntoHand.m_src != SouShenCardSrcType.Get;
			Singleton<EventManager>.Instance._0024tNb<BattleSouShenCard, bool, Action>(EventID.SouShenBattlePutCardIntoHand, actionProcessPutCardIntoHand.m_card, flag, OnPlayEnd);
		}
	}

	private void OnPlayEnd()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.SouShenBattlePlayerInfoChange);
		End();
	}
}
