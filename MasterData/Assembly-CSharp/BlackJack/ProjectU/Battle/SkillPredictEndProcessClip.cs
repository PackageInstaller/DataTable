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
		Singleton<EventManager>.Instance._0024COb(EventID.BattleEvent_BossSkillWarning, actionProcessSkillPredictEnd.m_skillPredictInfoId, p3: false, string.Empty);
		End();
	}
}
