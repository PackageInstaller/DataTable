using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ResetPoseProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		ActionProcessResetPose actionProcessResetPose = m_actionProcess as ActionProcessResetPose;
		BattleHelper._0024nvb(actionProcessResetPose.m_owner._0024wgC(), actionProcessResetPose.Location, !isInstant);
		End();
	}
}
