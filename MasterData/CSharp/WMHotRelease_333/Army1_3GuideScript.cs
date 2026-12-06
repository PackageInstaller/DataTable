using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Army1_3GuideScript
{
	private GuideScriptManager _guideManager;

	private RectTransform _clickMaskRect;

	private Button _maskBtn;

	private GameObject _guideObject;

	private GameObject _tishi_ui;

	private GuidePointerCtrl _guideTipCtrl;

	private long _startTime;

	private int _beforeLevel;

	private UIGuideImage _guideImgCtrl;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.BanClick();
		_beforeLevel = LocalPlayer.inst.model.level;
		_startTime = RpcClient.inst.ServerTime;
		MainScene hotComponent = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		if (hotComponent.GetNowLayer() != 1)
		{
			GotoLayer1(hotComponent);
		}
		else
		{
			_guideManager.StartCoroutine(WaitMainSceneAnim());
		}
	}

	private void GotoLayer1(MainScene main)
	{
		main.OnClickFirst();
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
		Vector2 size = btn.sizeDelta;
		AddClickMask(btn, OnClickToTrunk, Vector2.zero, Vector2.zero);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1373"), new Vector2(418f, 60f), new Vector2(-48f, 0f), 3, _clickMaskRect);
	}

	private void OnClickToTrunk()
	{
	}

	private IEnumerator ForceEnterChapterOne()
	{
		RectTransform btn = WMSceneManager.inst.CurScene.transform.gameObject.FindChild("ShowScene/StoryContent").GetComponent<RectTransform>();
		int childCount = btn.GetChild(0).childCount;
		int checkCount = 0;
		while (childCount < 1)
		{
			if (checkCount == 100)
			{
				GuideFinish();
				yield break;
			}
			yield return new WaitForSeconds(0.1f);
			childCount = btn.GetChild(0).childCount;
			checkCount++;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(btn.GetChild(0).GetComponent<RectTransform>());
		Transform chapTexture = btn.GetChild(0).transform.GetChild(2);
		btn.GetChild(0).GetComponent<RectTransform>().localPosition = new Vector2(-1660f, btn.GetChild(0).GetComponent<RectTransform>().localPosition.y);
		Animator animator = WMSceneManager.inst.CurScene.gameObject.GetComponent<Animator>();
		int normalizedCheckCount = 0;
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (normalizedCheckCount > 4 && info.normalizedTime >= 1f && info.IsName("SelectChapterDialog"))
			{
				break;
			}
			normalizedCheckCount++;
			yield return new WaitForSeconds(0.2f);
		}
		AddClickMask(chapTexture.GetComponent<RectTransform>(), () =>
		{
			_guideManager.StartCoroutine(OnClickEnterOne());
		}, new Vector2(-30f, 20f), new Vector2(0f, 20f));
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1326"), new Vector2(418f, 60f), new Vector2(-56f, 177f), 3, _clickMaskRect);
	}

	private IEnumerator OnClickEnterOne()
	{
		NeteaseLog.SendTutorialMessage("7_9", "点篇章界面第一章空军线按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		HideClickMask();
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, "1_2_3");
		while (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.ChapterStoryLineScene))
		{
			yield return new WaitForSeconds(0.1f);
		}
		while (!(WMSceneManager.inst.CurScene.gameObject.FindChild("Content/Panel/NodChosePanel/NodeListGroup") != null))
		{
			yield return new WaitForSeconds(0.5f);
		}
		Transform btn = WMSceneManager.inst.CurScene.gameObject.FindChild("Content/Panel/NodChosePanel/NodeListGroup").transform;
		int childCount = btn.childCount;
		int checkCount = 0;
		while (childCount < 1)
		{
			if (checkCount == 100)
			{
				GuideFinish();
				yield break;
			}
			yield return new WaitForSeconds(0.1f);
			childCount = btn.childCount;
			checkCount++;
		}
		Animator animator = WMSceneManager.inst.CurScene.gameObject.GetComponent<Animator>();
		int normalizedCheckCount = 0;
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (normalizedCheckCount > 4 && info.normalizedTime >= 1f && info.IsName("ChapterStoryLineScene"))
			{
				break;
			}
			normalizedCheckCount++;
			yield return new WaitForSeconds(0.2f);
		}
		ShowChangeStoryLineBtn();
	}

	private void ShowChangeStoryLineBtn()
	{
		RectTransform component = WMSceneManager.inst.CurScene.gameObject.FindChild("Content/Panel/Group").GetComponent<RectTransform>();
		AddClickMask(component, ShowChapterBtn, new Vector2(47f, 0f), new Vector2(-100f, 0f), useFullScreen: true);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1375"), new Vector2(418f, 60f), new Vector2(107f, 33f), 1, _clickMaskRect);
	}

	private void ShowChapterBtn()
	{
		NeteaseLog.SendTutorialMessage("7_10", "点击对应按钮切换空军线/陆军线", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		RectTransform component = WMSceneManager.inst.CurScene.gameObject.FindChild("Content/Panel/NodChosePanel").GetComponent<RectTransform>();
		AddClickMask(component, GuideFinish, new Vector2(0f, 30f), new Vector2(-123f, -10f), useFullScreen: true);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1376"), new Vector2(418f, 60f), new Vector2(61f, 295f), 4, _clickMaskRect);
	}

	private void HideClickMask()
	{
		if (_guideObject != null)
		{
			Object.Destroy(_guideObject);
			_guideObject = null;
		}
		if (_clickMaskRect != null)
		{
			_clickMaskRect.gameObject.SetActive(value: false);
			_tishi_ui.SetActive(value: false);
		}
	}

	private void GuideFinish()
	{
		NeteaseLog.SendTutorialMessage("7_11", "点击，打开第一章图钉行动，空军线", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		_guideManager.CanClick();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("featrue", (object)34);
		RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
		LocalPlayer.inst.model.FinishGuide(FeatureType.AirForceLine);
		Common.ClearChilds(_guideManager.ScreenMask.transform);
		_guideManager.GuideFinish();
	}

	private void AddClickMask(RectTransform Rect, UnityAction clickEvent, Vector2 appendLeftBottom, Vector2 appendRightTop, bool useFullScreen = false)
	{
		if (_maskBtn == null)
		{
			GameObject gameObject = LogicUtils.AddGameObjectChild(_guideManager.ScreenMask.transform, "ScenePrefabs/Guide/GuideClickMask.prefab", -1, string.Empty);
			_clickMaskRect = gameObject.transform as RectTransform;
			_maskBtn = gameObject.transform.GetChild(0).GetComponent<Button>();
		}
		Vector3 localPosition = UIRootCtrl.inst.defaultCanvas.transform.InverseTransformPoint(Rect.position);
		_clickMaskRect.localPosition = localPosition;
		if (_tishi_ui == null)
		{
			_tishi_ui = LogicUtils.AddGameObjectChild(_guideManager.ScreenMask.transform, "ScenePrefabs/Guide/GuideRectRange.prefab", -1, string.Empty);
			_tishi_ui.GetComponent<RectTransform>().sizeDelta = _guideManager.ScreenMask.GetComponent<RectTransform>().sizeDelta;
		}
		_guideImgCtrl = _tishi_ui.GetComponent<UIGuideImage>();
		_clickMaskRect.SetAsLastSibling();
		_clickMaskRect.gameObject.SetActive(value: true);
		_clickMaskRect.pivot = Rect.pivot;
		_clickMaskRect.sizeDelta = new Vector2(Rect.rect.width, Rect.rect.height);
		_clickMaskRect.offsetMax += appendRightTop;
		_clickMaskRect.offsetMin += appendLeftBottom;
		_maskBtn.onClick.RemoveAllListeners();
		if (clickEvent != null)
		{
			_maskBtn.onClick.AddListener(clickEvent);
		}
		_guideImgCtrl.SetRangeWithUI(_clickMaskRect);
		_tishi_ui.SetActive(value: true);
		if (useFullScreen)
		{
			_maskBtn.transform.SetParent(_guideManager.ScreenMask.transform);
			_maskBtn.GetComponent<RectTransform>().offsetMax = new Vector2(0f, 0f);
			_maskBtn.GetComponent<RectTransform>().offsetMin = new Vector2(0f, 0f);
		}
		else
		{
			_maskBtn.transform.SetParent(_clickMaskRect.transform);
			_maskBtn.GetComponent<RectTransform>().offsetMax = new Vector2(0f, 0f);
			_maskBtn.GetComponent<RectTransform>().offsetMin = new Vector2(0f, 0f);
		}
	}
}
