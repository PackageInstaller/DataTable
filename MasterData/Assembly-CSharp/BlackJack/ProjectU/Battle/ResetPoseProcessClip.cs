using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ResetPoseProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessResetPose actionProcessResetPose = m_actionProcess as ActionProcessResetPose;
		BattleHelper._0024FUb(actionProcessResetPose.m_owner._0024AFC(), actionProcessResetPose.Location, !isInstant);
		End();
	}
}
