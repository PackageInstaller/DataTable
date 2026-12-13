using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SixXuanXuTalismanTaskProcessClip : ActionProcessClip
{
	private const float CompleteEffectDuration = 1.7f;

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		ActionProcessSixXuanXuTalismanTask actionProcessSixXuanXuTalismanTask = m_actionProcess as ActionProcessSixXuanXuTalismanTask;
		BattleUITask uITask = BattleUITask.GetUITask();
		if (actionProcessSixXuanXuTalismanTask == null || uITask == null)
		{
			End();
			return;
		}
		uITask.UpdateTalismanTaskCount(actionProcessSixXuanXuTalismanTask.m_talismanId, actionProcessSixXuanXuTalismanTask.m_currentProgress, actionProcessSixXuanXuTalismanTask.m_isCompleted, isInstant, ShowEnd);
		DelayEnd(1.7f);
	}

	private void ShowEnd(bool _1)
	{
		End();
	}
}
