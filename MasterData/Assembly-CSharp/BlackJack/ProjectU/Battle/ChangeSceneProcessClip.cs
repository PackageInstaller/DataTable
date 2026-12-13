using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ChangeSceneProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		if (!(m_actionProcess is ActionProcessChangeMap { m_mapResIndex: var mapResIndex }))
		{
			End();
		}
		else if (BattleSceneTask.Instance != null && BattleSceneTask.Instance.IsMultiScene)
		{
			BattleSceneTask.Instance.ChangeSceneByIndex(mapResIndex, End);
		}
	}
}
