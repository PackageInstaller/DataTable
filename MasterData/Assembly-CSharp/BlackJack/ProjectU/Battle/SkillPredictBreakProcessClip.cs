using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class SkillPredictBreakProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessSkillPredictBreak actionProcessSkillPredictBreak))
		{
			End();
			return;
		}
		Debug.LogError("技能预警打断：" + actionProcessSkillPredictBreak.m_skillPredictInfoId);
		Singleton<BattlePredictManager>.Instance.RemovePredictEffect(actionProcessSkillPredictBreak.m_skillPredictInfoId);
		Singleton<EventManager>.Instance._0024tNb(EventID.BattleEvent_BossSkillWarning, actionProcessSkillPredictBreak.m_skillPredictInfoId, _1: false, string.Empty);
		End();
	}
}
