using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class HandCardRemoveProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessHandCardRemove actionProcessHandCardRemove))
		{
			Debug.LogError("HandCardRemoveProcessClip process is null");
			End();
		}
		else if (isInstant)
		{
			End();
		}
		else if (actionProcessHandCardRemove.m_cards == null)
		{
			Debug.LogError("HandCardRemoveProcessClip cards is null");
			End();
		}
		else if (actionProcessHandCardRemove.m_controllerId == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			PlayerProcess(actionProcessHandCardRemove);
		}
		else
		{
			NonePlayerProcess(actionProcessHandCardRemove);
		}
	}

	private void PlayerProcess(ActionProcessHandCardRemove _1)
	{
		Singleton<EventManager>.Instance._0024WNb<List<BattleSouShenCard>, SouShenCardRemoveSrcType, Action>(EventID.SouShenBattleRemoveCardFromHand, _1.m_cards, _1.m_srcType, OnPlayerProcessEnd);
	}

	private void OnPlayerProcessEnd()
	{
		End();
	}

	private void NonePlayerProcess(ActionProcessHandCardRemove _1)
	{
		foreach (BattleSouShenCard card in _1.m_cards)
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardFromHand(_1.m_controllerId, card._0024sLA());
		}
		End();
	}
}
