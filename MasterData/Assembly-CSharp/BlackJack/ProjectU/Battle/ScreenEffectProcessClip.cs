using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ScreenEffectProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessScreenEffect actionProcessScreenEffect && (!isInstant || actionProcessScreenEffect.m_isLoop || actionProcessScreenEffect.m_effectId == 0) && BattlePerformUITask.HasInstance)
		{
			BattlePerformUITask.Instance.PlayScreenEffect(actionProcessScreenEffect.m_effectId, actionProcessScreenEffect.m_isLoop);
		}
		End();
	}
}
