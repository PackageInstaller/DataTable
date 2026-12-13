using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class SkillPredictEndProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessSkillPredictEnd actionProcessSkillPredictEnd))
		{
			End();
			return;
		}
		Debug.LogError("技能预警结束：" + actionProcessSkillPredictEnd.m_skillPredictInfoId);
		Singleton<BattlePredictManager>.Instance.RemovePredictEffect(actionProcessSkillPredictEnd.m_skillPredictInfoId);
		Singleton<EventManager>.Instance._0024tNb(EventID.BattleEvent_BossSkillWarning, actionProcessSkillPredictEnd.m_skillPredictInfoId, _1: false, string.Empty);
		End();
	}
}
