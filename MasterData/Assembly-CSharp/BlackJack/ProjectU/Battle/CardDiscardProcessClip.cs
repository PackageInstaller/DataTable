using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class CardDiscardProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessCardDiscard actionProcessCardDiscard))
		{
			Debug.LogError("CardDiscardProcessClip process is null");
			End();
			return;
		}
		if (actionProcessCardDiscard.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			End();
			return;
		}
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024YQC(actionProcessCardDiscard.m_controllerId, actionProcessCardDiscard.m_cardInstanceId);
		if (battleSouShenCard == null)
		{
			Debug.LogError("CardDiscardProcessClip cardInstance is null");
			End();
		}
		else
		{
			Debug.Log("CardDiscardProcessClip start");
			Singleton<EventManager>.Instance._0024SNb<BattleSouShenCard, Action>(EventID.SouShenBattleCardDiscard, battleSouShenCard, OnPlayEnd);
		}
	}

	private void OnPlayEnd()
	{
		End();
	}
}
