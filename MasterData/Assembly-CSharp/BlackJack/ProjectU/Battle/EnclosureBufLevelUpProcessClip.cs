using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class EnclosureBufLevelUpProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessEnclosureBufLevelUp actionProcessEnclosureBufLevelUp && !isInstant)
		{
			Singleton<EventManager>.Instance._0024COb(EventID.BattleEvent_EnclosureSkillChange, actionProcessEnclosureBufLevelUp.m_curEnclosureBuf, (int)actionProcessEnclosureBufLevelUp.m_level, (int)actionProcessEnclosureBufLevelUp.m_lifeTime);
		}
		End();
	}
}
