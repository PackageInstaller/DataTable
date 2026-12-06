using UnityEngine;

public class ChapterStarAwardGuideScript
{
	private GuideScriptManager _guideManager;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		if (!_guideManager.IsInGuide)
		{
			_guideManager.ShowScreenClickMask();
			_guideManager.BanClick();
			Step1();
		}
	}

	private void Step1()
	{
		RectTransform component = WMSceneManager.inst.CurScene.gameObject.FindChild("Panel/TrunkPanel/Stars").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, GuideFinish, new Vector2(0f, 0f), new Vector2(0f, 0f), useFullScreen: true);
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1805"), Vector2.zero, new Vector2(-60f, 0f), 3, _guideManager.ClickBtnResponseArea);
	}

	private void GuideFinish()
	{
		_guideManager.CanClick();
		_guideManager.Clear();
		_guideManager.GuideFinish();
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.ChaperStarAward))
		{
			FeatureUnlockManager.FinishFeatureGuide(FeatureType.ChaperStarAward);
		}
	}
}
