using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GoodsChapterGuideScript
{
	private GuideScriptManager _guideManager;

	private long _startTime;

	private ResAndChallengeItemCtrl _itemCtrl;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		if (!_guideManager.IsInGuide)
		{
			_guideManager.IsInGuide = true;
			_guideManager.BanClick();
			MainScene hotComponent = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
			if (hotComponent.GetNowLayer() != 1)
			{
				GotoLayer1(hotComponent);
			}
			else
			{
				ForceClickTrunkMission();
			}
		}
	}

	private void GotoLayer1(MainScene main)
	{
		main.OnClickFirst();
		ForceClickTrunkMission();
	}

	private void ForceClickTrunkMission()
	{
		_guideManager.StartCoroutine(WaitMainSceneAnim());
	}

	private IEnumerator WaitMainSceneAnim()
	{
		Animator animator = WMSceneManager.inst.CurScene.gameObject.GetComponent<Animator>();
		int normalizedCheckCount = 0;
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (normalizedCheckCount > 4 && info.normalizedTime >= 1f && info.IsName("MainScene_BG"))
			{
				break;
			}
			normalizedCheckCount++;
			yield return new WaitForSeconds(0.2f);
		}
		RectTransform btn = WMSceneManager.inst.CurScene.gameObject.FindChild("UIPanel/UIRight/FirstLayerPanel/battle/firstbj").GetComponent<RectTransform>();
		_guideManager.AddClickMask(btn, OnClickToTrunk, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1440"), new Vector2(418f, 60f), new Vector2(0f, -18f), 2, _guideManager.ClickBtnResponseArea);
	}

	private void OnClickToTrunk()
	{
		NeteaseLog.SendTutorialMessage("3_5", "点击战役", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		_guideManager.HideClickMask();
		MainScene hotComponent = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		hotComponent.firstLayerPanelCtrl.OnClickMainChapter();
		_guideManager.StartCoroutine(WaitForwardChapterFinish());
	}

	private IEnumerator WaitForwardChapterFinish()
	{
		while (!(WMSceneManager.inst.CurScene.transform.gameObject.GetHotComponent<ChapterSceneCtrl>() != null))
		{
			yield return new WaitForSeconds(0.5f);
		}
		yield return new WaitForSeconds(0.2f);
		ShowGoodsChapterBtn();
	}

	private void ShowGoodsChapterBtn()
	{
		RectTransform component = WMSceneManager.inst.CurScene.transform.gameObject.FindChild("Left/LeftList").GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		GameObject btn = component.GetChild(2).gameObject;
		_guideManager.AddClickMask(btn.GetComponent<RectTransform>(), () =>
		{
			_guideManager.StartCoroutine(WaitChapterLoad(btn.GetHotComponent<ChapterTypeItemCtrl>()));
		}, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1441"), new Vector2(200f, 60f), new Vector2(0f, 40f), 1, _guideManager.ClickBtnResponseArea);
	}

	private IEnumerator WaitChapterLoad(ChapterTypeItemCtrl typeItem)
	{
		_guideManager.HideClickMask();
		NeteaseLog.SendTutorialMessage("3_6", "点篇章界面-物资按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		typeItem.OnSelect();
		GameObject panel;
		while (true)
		{
			panel = WMSceneManager.inst.CurScene.gameObject.FindChild("Panel/ResourcesPanel");
			if (panel != null && panel.transform.childCount >= 1)
			{
				break;
			}
			yield return new WaitForSeconds(0.5f);
		}
		Animator animator = panel.GetComponent<Animator>();
		int normalizedCheckCount = 0;
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (normalizedCheckCount > 4 && info.normalizedTime >= 1f && info.IsName("ResourcesPanel"))
			{
				break;
			}
			normalizedCheckCount++;
			yield return new WaitForSeconds(0.2f);
		}
		while (WMSceneManager.inst.CurScene.gameObject.FindChild("Panel/ResourcesPanel/Scroll/group").transform.childCount < 1)
		{
			yield return new WaitForSeconds(0.2f);
		}
		_itemCtrl = WMSceneManager.inst.CurScene.gameObject.FindChild("Panel/ResourcesPanel/Scroll/group").transform.GetChild(0).gameObject.GetHotComponent<ResAndChallengeItemCtrl>();
		ShowGoodsChapterOne();
	}

	private void ShowGoodsChapterOne()
	{
		_guideManager.AddClickMask(_itemCtrl.GetComponent<RectTransform>(), GuideFinish, new Vector2(0f, 114f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1442"), new Vector2(450f, 60f), new Vector2(50f, 230f), 4, _guideManager.ClickBtnResponseArea, overflow: false);
	}

	private void GuideFinish()
	{
		_itemCtrl.OnClick();
		NeteaseLog.SendTutorialMessage("3_8", "点物资选择界面-抢夺制空按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		_guideManager.CanClick();
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.GoodsChapter))
		{
			FeatureUnlockManager.FinishFeatureGuide(FeatureType.GoodsChapter);
		}
		Common.ClearChilds(_guideManager.ScreenMask.transform);
		_guideManager.GuideFinish();
	}
}
