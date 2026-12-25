using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class GetKillExpProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		if (!(m_actionProcess is ActionProcessGetKillExp p) || isInstant)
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
		uITask.PlayCtriditionalStyleAni(p, null);
		End();
	}
}
