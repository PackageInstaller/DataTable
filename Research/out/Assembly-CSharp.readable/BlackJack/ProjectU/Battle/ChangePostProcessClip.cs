using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ChangePostProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessUpdatePostProcess { m_mapIndex: var mapIndex }))
		{
			End();
			return;
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.ChangePostProfileByIndex(mapIndex);
		End();
	}
}
