using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class MoralePointChangeProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessChangeMoralePoint actionProcessChangeMoralePoint))
		{
			End();
			return;
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			End();
			return;
		}
		uITask.UpdateMoraleInfo(actionProcessChangeMoralePoint.m_newValue, actionProcessChangeMoralePoint.m_oldValue);
		End();
	}
}
