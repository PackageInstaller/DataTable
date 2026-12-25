using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ResumeActorMaterialProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessResumeActorMaterial)
		{
			BattleSceneActorManager.Instance.RevertAllActorActionState(BattleCamp.Invalid);
		}
		End();
	}
}
