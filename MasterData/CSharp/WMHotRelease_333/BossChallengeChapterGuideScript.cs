using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BossChallengeChapterGuideScript
{
	private GuideScriptManager _guideManager;

	private MainScene _main;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		if (!_guideManager.IsInGuide)
		{
			_guideManager.IsInGuide = true;
			_guideManager.ShowScreenClickMask();
			_guideManager.BanClick();
			CheckOneLayer();
		}
	}

	private void CheckOneLayer()
	{
		_main = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		int nowLayer = _main.GetNowLayer();
		if (nowLayer == 1)
		{
			_guideManager.StartCoroutine(WaitMainSceneAnim());
			return;
		}
		_main.OnClickFirst();
		_guideManager.StartCoroutine(WaitToOneLayer());
	}

	private IEnumerator WaitToOneLayer()
	{
		while (_main.GetNowLayer() != 1)
		{
			yield return new WaitForSeconds(0.5f);
		}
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
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1806"), new Vector2(0f, 0f), new Vector2(0f, -18f), 2, _guideManager.ClickBtnResponseArea);
	}

	private void OnClickToTrunk()
	{
		_main.firstLayerPanelCtrl.OnClickMainChapter();
		_guideManager.StartCoroutine(WaitForwardChapterFinish());
		_guideManager.HideClickMask();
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
		GameObject btn = component.GetChild(3).gameObject;
		_guideManager.AddClickMask(btn.GetComponent<RectTransform>(), () =>
		{
			_guideManager.StartCoroutine(WaitChapterLoad(btn.GetHotComponent<ChapterTypeItemCtrl>()));
		}, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1807"), new Vector2(0f, 0f), new Vector2(0f, 40f), 1, _guideManager.ClickBtnResponseArea);
	}

	private IEnumerator WaitChapterLoad(ChapterTypeItemCtrl typeItem)
	{
		_guideManager.HideClickMask();
		typeItem.OnSelect();
		Animator animator = WMSceneManager.inst.CurScene.gameObject.FindChild("Panel/ChallengePanel/GeneralChapterPage").GetComponent<Animator>();
		int normalizedCheckCount = 0;
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (normalizedCheckCount > 4 && info.normalizedTime >= 1f && info.IsName("ChapterPage"))
			{
				break;
			}
			normalizedCheckCount++;
			yield return new WaitForSeconds(0.2f);
		}
		ShowEnterChapterBtn();
	}

	private void ShowEnterChapterBtn()
	{
		RectTransform component = WMSceneManager.inst.CurScene.gameObject.FindChild("Panel/ChallengePanel/GeneralChapterPage/Right/Inter").GetComponent<RectTransform>();
		_guideManager.AddClickMask(component, ClickEnter, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1808"), new Vector2(0f, 0f), new Vector2(0f, 40f), 1, _guideManager.ClickBtnResponseArea);
	}

	private void ClickEnter()
	{
		_guideManager.HideClickMask();
		ChallengePanelCtrl hotComponent = WMSceneManager.inst.CurScene.gameObject.FindChild("Panel/ChallengePanel").GetHotComponent<ChallengePanelCtrl>();
		hotComponent.OnClickInter();
		_guideManager.StartCoroutine(GuideToClickGuideDic());
	}

	private IEnumerator GuideToClickGuideDic()
	{
		while (!(WMSceneManager.inst.CurScene.transform.gameObject.GetHotComponent<SelectBossChapterSceneCtrl>() != null))
		{
			yield return new WaitForSeconds(0.5f);
		}
		while (true)
		{
			GameObject content = WMSceneManager.inst.CurScene.gameObject.FindChild("BossChapterLoadRect/Content");
			if (content != null && content.transform.childCount >= 1)
			{
				break;
			}
			yield return new WaitForSeconds(0.5f);
		}
		yield return new WaitForEndOfFrame();
		RectTransform btnRect = WMSceneManager.inst.CurScene.gameObject.FindChild("Menu/Tips").GetComponent<RectTransform>();
		_guideManager.AddClickMask(btnRect, ClickGuideDic, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key2024"), new Vector2(0f, 0f), new Vector2(0f, -15f), 2, _guideManager.ClickBtnResponseArea);
	}

	private void ClickGuideDic()
	{
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.BossChallengeChapter) && FeatureUnlockManager.FinishFeatureGuide(FeatureType.BossChallengeChapter))
		{
			FeatureUnlockManager.ShowGuideDictionary(FeatureType.BossChallengeChapter);
		}
		GuideFinish();
	}

	private void GuideFinish()
	{
		_guideManager.CanClick();
		_guideManager.Clear();
		_guideManager.GuideFinish();
	}
}
