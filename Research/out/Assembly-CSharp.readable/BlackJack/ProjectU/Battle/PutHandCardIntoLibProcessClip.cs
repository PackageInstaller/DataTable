using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PutHandCardIntoLibProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessPutHandCardIntoLib actionProcessPutHandCardIntoLib))
		{
			Debug.LogError("PutHandCardIntoLibProcessClip process is null");
			End();
		}
		else if (actionProcessPutHandCardIntoLib.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardsFromHand(actionProcessPutHandCardIntoLib.m_controllerId, actionProcessPutHandCardIntoLib.m_cardInsIds);
			End();
		}
		else if (isInstant)
		{
			End();
		}
		else
		{
			Debug.Log("PutHandCardIntoLibProcessClip Start");
			Singleton<EventManager>.Instance._0024cOb<List<int>, Action>(EventID.SouShenBattlePutHandCardIntoLib, actionProcessPutHandCardIntoLib.m_cardInsIds, End);
		}
	}
}
