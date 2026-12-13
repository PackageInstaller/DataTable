using System.Collections.Generic;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class SceneActorMaterialGrayStateProcessClip : ProcessClip
{
	public List<int> exceptSet;

	public bool isGray;

	public static SceneActorMaterialGrayStateProcessClip Create(List<int> _1, bool _1)
	{
		SceneActorMaterialGrayStateProcessClip sceneActorMaterialGrayStateProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SceneActorMaterialGrayStateProcessClip>();
		sceneActorMaterialGrayStateProcessClip.exceptSet = _1;
		sceneActorMaterialGrayStateProcessClip.isGray = _1;
		return sceneActorMaterialGrayStateProcessClip;
	}

	protected override void OnStartClip()
	{
		BattleSceneActorManager.Instance.SetBattleSceneActorGrayStateExcept(exceptSet, isGray);
		End();
	}
}
