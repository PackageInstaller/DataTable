using System.Collections;
using UnityEngine;

public class BeginnerGuideStandAloneScene : WMBaseScene
{
	private PlayerGuideCtrl _playerGuideCtrl;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Check();
	}

	public void Check()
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
			StartCoroutine(WaitForwardSceneFinish());
			return;
		}
		StoryManager.Inst.ShowStoryDialog("1", "10067", 1, 1, string.Empty, string.Empty, () =>
		{
			StartCoroutine(WaitForwardSceneFinish());
		});
	}

	private IEnumerator WaitForwardSceneFinish(bool gotoCreateRole = true)
	{
		while (WMSceneManager.inst.isLoading)
		{
			yield return new WaitForSeconds(0.1f);
		}
		if (gotoCreateRole)
		{
			LocalPlayer.inst.CrateNewRole();
			yield break;
		}
		_playerGuideCtrl.CheckGuideStage(int.Parse(Cookie.GetPublic(LocalPlayer.inst.model.userID + "guidestage", "0")), () =>
		{
			Check();
		});
	}
}
