using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class WaitProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
		}
		else if (m_actionProcess is ActionProcessWait { m_duration: >float.Epsilon } actionProcessWait)
		{
			DelayEnd(actionProcessWait.m_duration);
		}
		else
		{
			DelayEnd(BattlePipelineTimeSetting.Instance.m_waitTimeBeforeFinish);
		}
	}
}
