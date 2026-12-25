namespace BlackJack.ProjectU.Battle;

public class SkillStageBeginProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
		}
		else if (!SkillStageHelper.PlaySkillStageOnStartOrEndDrama(p1: true, this, m_actionProcess, (int p1, int p2) =>
		{
			End();
		}))
		{
			End();
		}
	}
}
