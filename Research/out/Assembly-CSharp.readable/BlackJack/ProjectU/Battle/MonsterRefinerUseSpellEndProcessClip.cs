using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class MonsterRefinerUseSpellEndProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		if (!(m_actionProcess is ActionProcessMonsterRefinerUseSpellEnd actionProcessMonsterRefinerUseSpellEnd))
		{
			Debug.LogError("ActionProcessMonsterRefinerUseSpellEnd is null");
			End();
			return;
		}
		if (Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId != actionProcessMonsterRefinerUseSpellEnd.m_controllerId)
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.SouShenBattlePlayerInfoChange);
			End();
			return;
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			Debug.LogError("MonsterRefinerUseSpellEndProcessClip OnStartClip battleUITask is null");
			End();
		}
		else
		{
			uITask.TryUpdateCardCost(OnCardCostUpdateEnd);
		}
	}

	private void OnCardCostUpdateEnd()
	{
		ActionProcessMonsterRefinerUseSpellEnd actionProcessMonsterRefinerUseSpellEnd = m_actionProcess as ActionProcessMonsterRefinerUseSpellEnd;
		Singleton<EventManager>.Instance._0024BOb(EventID.SouShenBattlePlayRefinerSkillEnd, actionProcessMonsterRefinerUseSpellEnd.m_controllerId);
		Singleton<EventManager>.Instance._0024bOb(EventID.SouShenBattlePlayerInfoChange);
		End();
	}
}
