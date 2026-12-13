using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PlayCardEndProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessPlayCardEnd actionProcessPlayCardEnd))
		{
			Debug.LogError("PlayCardEndProcessClip OnStartClip process is null");
			End();
			return;
		}
		if (Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId != actionProcessPlayCardEnd.m_controllerId)
		{
			Singleton<EventManager>.Instance._0024vNb(EventID.SouShenBattlePlayerInfoChange);
			End();
			return;
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			Debug.LogError("PlayCardEndProcessClip OnStartClip battleUITask is null");
			End();
		}
		else
		{
			uITask.TryUpdateCardCost(OnCardCostUpdateEnd);
		}
	}

	private void OnCardCostUpdateEnd()
	{
		ActionProcessPlayCardEnd actionProcessPlayCardEnd = m_actionProcess as ActionProcessPlayCardEnd;
		Singleton<EventManager>.Instance._0024VNb(EventID.SouShenBattlePlayCardEnd, actionProcessPlayCardEnd.m_card);
		Singleton<EventManager>.Instance._0024vNb(EventID.SouShenBattlePlayerInfoChange);
		End();
	}
}
