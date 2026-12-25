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

	private void PlayerProcess(ActionProcessHandCardRemove p1)
	{
		Singleton<EventManager>.Instance._0024COb<List<BattleSouShenCard>, SouShenCardRemoveSrcType, Action>(EventID.SouShenBattleRemoveCardFromHand, p1.m_cards, p1.m_srcType, OnPlayerProcessEnd);
	}

	private void OnPlayerProcessEnd()
	{
		End();
	}

	private void NonePlayerProcess(ActionProcessHandCardRemove p1)
	{
		foreach (BattleSouShenCard card in p1.m_cards)
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardFromHand(p1.m_controllerId, card._0024imA());
		}
		End();
	}
}
