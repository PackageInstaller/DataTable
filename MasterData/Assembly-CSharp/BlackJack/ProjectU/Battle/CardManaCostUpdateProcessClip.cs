using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class CardManaCostUpdateProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
		}
		else if (!(m_actionProcess is ActionProcessCardManaCostUpdate actionProcessCardManaCostUpdate))
		{
			End();
		}
		else if (actionProcessCardManaCostUpdate.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			End();
		}
		else
		{
			Singleton<EventManager>.Instance._0024COb<int, Action, bool>(EventID.SouShenBattleCardCostUpdate, actionProcessCardManaCostUpdate.m_card._0024imA(), End, isInstant);
		}
	}
}
