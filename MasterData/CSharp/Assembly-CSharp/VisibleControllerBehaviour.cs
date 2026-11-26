using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;

public class VisibleControllerBehaviour : PlayableBehaviour
{
	private bool isCtrlWorldScene;

	public override void OnPlayableCreate(Playable playable)
	{
		if (Singleton<WorldSceneManager>.isInstanced && WorldSceneManager.IsVisible())
		{
			isCtrlWorldScene = true;
			AzurWorld.visbleMgr.SetArtSceneVisible(visible: false, VisibleConst.EArtSceneHideReason.PlayableBehaviour);
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (isCtrlWorldScene && Singleton<WorldSceneManager>.isInstanced && !WorldSceneManager.IsVisible())
		{
			AzurWorld.visbleMgr.SetArtSceneVisible(visible: true, VisibleConst.EArtSceneHideReason.PlayableBehaviour);
		}
	}
}
