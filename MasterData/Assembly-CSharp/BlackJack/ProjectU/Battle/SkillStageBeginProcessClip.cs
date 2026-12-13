namespace BlackJack.ProjectU.Battle;

public class SkillStageBeginProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
		}
		else if (!SkillStageHelper.PlaySkillStageOnStartOrEndDrama(_1: true, this, m_actionProcess, delegate
		{
			End();
		}))
		{
			End();
		}
	}
}
