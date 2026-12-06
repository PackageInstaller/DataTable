using UnityEngine;

public class BeginnerGuideScene : WMBaseScene
{
	private PlayerGuideCtrl _playerGuideCtrl;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Check();
	}

	private void Check()
	{
		if (WMSceneManager.inst.CurScene != this)
		{
			Debug.LogError("WMSceneManager.inst.CurScene != this");
			return;
		}
		if (_playerGuideCtrl == null)
		{
			_playerGuideCtrl = new PlayerGuideCtrl();
		}
		if (PlayerGuideCtrl.IsSkipGuide)
		{
			ForwardToMainScene();
		}
		else if (!PlayerGuideCtrl.HasFinished(LocalPlayer.inst.model.guide_stage))
		{
			ForwardToGuideScene();
		}
		else
		{
			ForwardToMainScene();
		}
	}

	private void ForwardToMainScene()
	{
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			WMSceneManager.inst.ReplaceScene(Scenes.MainScene);
		});
	}

	private void ForwardToGuideScene()
	{
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			_playerGuideCtrl.CheckGuideStage(LocalPlayer.inst.model.guide_stage, Check);
		});
	}
}
