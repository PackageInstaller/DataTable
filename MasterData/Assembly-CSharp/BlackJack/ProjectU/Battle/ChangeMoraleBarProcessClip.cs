using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ChangeMoraleBarProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessChangeMoraleBar actionProcessChangeMoraleBar))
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
		uITask.ChangeMoraleBar(actionProcessChangeMoraleBar.m_moralConfId);
		uITask.UpdateMoraleInfo(actionProcessChangeMoraleBar.m_value, actionProcessChangeMoraleBar.m_value);
		End();
	}
}
