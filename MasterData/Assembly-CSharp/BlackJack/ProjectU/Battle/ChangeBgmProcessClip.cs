using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ChangeBgmProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessChangeBgm actionProcessChangeBgm)
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.Change_BattleBgm, actionProcessChangeBgm.m_paramStr);
		}
		End();
	}
}
