using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CardEliteGuideScript : HotBehaviour
{
	private GuideScriptManager _guideManager;

	private RectTransform _clickMaskRect;

	private Button _maskBtn;

	private GameObject _tishi_ui;

	private GuidePointerCtrl _guideTipCtrl;

	private long _startTime;

	private int _beforeLevel;

	private CardItemV3Ctrl _firstItemCtrl;

	private UIGuideImage _guideImgCtrl;

	public void Start()
	{
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.BanClick();
		SendResFinish();
		_startTime = RpcClient.inst.ServerTime;
	}

	private void SendResFinish()
	{
		MainScene hotComponent = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		switch (hotComponent.GetNowLayer())
		{
		case 1:
			ForceClickTwoLayer();
			break;
		case 2:
			ForceClickArmyBtn();
			break;
		default:
			hotComponent.OnClickFirst();
			_guideManager.StartCoroutine(WaitStep1ContinueEnterFirstPage());
			break;
		}
	}

	private IEnumerator WaitStep1ContinueEnterFirstPage()
	{
		yield return new WaitForSeconds(1f);
		ForceClickTwoLayer();
	}

	private void ForceClickTwoLayer()
	{
		RectTransform component = WMSceneManager.inst.CurScene.gameObject.FindChild("UIPanel/Layers/Second").GetComponent<RectTransform>();
		AddClickMask(component, OnClickTwoLayer, new Vector2(-10f, 0f), new Vector2(8.5f, 0f));
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1439"), new Vector2(500f, 60f), new Vector2(-25f, 0f), 3, _clickMaskRect);
	}

	private void OnClickTwoLayer()
	{
		NeteaseLog.SendTutorialMessage("4_25", "点首页2层按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		MainScene hotComponent = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		hotComponent.OnClickSecond();
		ForceClickArmyBtn();
	}

	private void ForceClickArmyBtn()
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
		RectTransform btn = WMSceneManager.inst.CurScene.gameObject.FindChild("UIPanel/UIRight/RecruitLayer/Team/teambt").GetComponent<RectTransform>();
		AddClickMask(btn, () =>
		{
			_guideManager.StartCoroutine(WaitGotoCardGroup());
		}, new Vector2(-10f, -10f), new Vector2(10f, 10f));
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1404"), new Vector2(470f, 60f), new Vector2(-27f, 0f), 3, _clickMaskRect);
	}

	private IEnumerator WaitGotoCardGroup()
	{
		NeteaseLog.SendTutorialMessage("4_26", "点首页2层-部队按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		MainScene main = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		main.firstLayerPanelCtrl.OnClickTeam();
		while (!(WMSceneManager.inst.CurScene.gameObject.GetHotComponent<CardBookSceneCtrl>() != null))
		{
			yield return new WaitForSeconds(0.5f);
		}
		CardBookSceneCtrl ctrl = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<CardBookSceneCtrl>();
		while (ctrl._cardItemDic.Count == 0)
		{
			yield return new WaitForSeconds(0.5f);
		}
		_firstItemCtrl = ctrl._cardItemDic.First().Value;
		while (!(ctrl._cardItemDic.First().Value.gameObject.FindChild("mask/HeadIcon").GetComponent<RawImage>().texture != null))
		{
			yield return new WaitForSeconds(0.1f);
		}
		ShowClickBtn();
	}

	private void ShowClickBtn()
	{
		GameObject gameObject = _firstItemCtrl.gameObject;
		AddClickMask(gameObject.GetComponent<RectTransform>(), () =>
		{
			_firstItemCtrl.OnPointerUp();
			_guideManager.StartCoroutine(WaitEnterCardInfo());
		}, new Vector2(-20f, 0f), new Vector2(0f, 15f));
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1408"), new Vector2(642f, 60f), new Vector2(28f, 62f), 4, _clickMaskRect);
	}

	private IEnumerator WaitEnterCardInfo()
	{
		NeteaseLog.SendTutorialMessage("4_27", "点部队界面首位角色", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		while (true)
		{
			GameObject pannel = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel");
			if (pannel != null)
			{
				break;
			}
			yield return new WaitForSeconds(0.5f);
		}
		ShowClickStrength();
	}

	private void ShowClickStrength()
	{
		HideClickMask();
		RectTransform component = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel/buttom/Group").GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel/buttom/Group/strengthen").gameObject;
		AddClickMask(gameObject.GetComponent<RectTransform>(), () =>
		{
			_guideManager.StartCoroutine(WaitEliteScene());
		}, new Vector2(39f, -11f), new Vector2(-70f, 11f));
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1409"), new Vector2(944f, 60f), new Vector2(0f, 24f), 1, _clickMaskRect);
	}

	private IEnumerator WaitEliteScene()
	{
		NeteaseLog.SendTutorialMessage("4_28", "点总览界面-强化按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		while (!(UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel/ShowPanels/CardEliteScene") != null))
		{
			yield return new WaitForSeconds(0.5f);
		}
		ShowStrengthList();
	}

	private void ShowStrengthList()
	{
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel/ShowPanels/CardEliteScene/Content/UpPanel").gameObject;
		AddClickMask(gameObject.GetComponent<RectTransform>(), ShowMetarial, new Vector2(0f, 0f), new Vector2(0f, 0f), useFullScreen: true);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1410"), new Vector2(944f, 60f), new Vector2(-53f, 134f), 3, _clickMaskRect);
	}

	private void ShowMetarial()
	{
		NeteaseLog.SendTutorialMessage("4_29", "显示强化的解锁列表", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel/ShowPanels/CardEliteScene/Content/RequiredLvAndRes").gameObject;
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		AddClickMask(gameObject.GetComponent<RectTransform>(), ShowMetarial2, new Vector2(0f, 0f), new Vector2(0f, 0f), useFullScreen: true);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1411"), new Vector2(600f, 120f), new Vector2(-43f, 0f), 3, _clickMaskRect, overflow: false);
	}

	private void ShowMetarial2()
	{
		NeteaseLog.SendTutorialMessage("4_30", "当角色达到当前阶段等级最大值，消耗相应物资即可强化。", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel/ShowPanels/CardEliteScene/Content/RequiredLvAndRes").gameObject;
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		AddClickMask(gameObject.GetComponent<RectTransform>(), ShowStrengthBtn, new Vector2(0f, 0f), new Vector2(0f, 0f), useFullScreen: true);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1412"), new Vector2(600f, 120f), new Vector2(-43f, 0f), 3, _clickMaskRect, overflow: false);
	}

	private void ShowStrengthBtn()
	{
		NeteaseLog.SendTutorialMessage("4_31", "强化完成后，角色阶段提升一级，角色属性保持不变且等级重置为1级，解锁下一阶段训练，等级最大值提升。", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardAllDevelopPanel/ShowPanels/CardEliteScene/Content/RequiredLvAndRes/Btns/BtnEliteUp").gameObject;
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		AddClickMask(gameObject.GetComponent<RectTransform>(), GuideFinish, new Vector2(0f, 0f), new Vector2(0f, 0f), useFullScreen: true);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1413"), new Vector2(600f, 120f), new Vector2(-43f, 0f), 3, _clickMaskRect, overflow: false);
	}

	private void HideClickMask()
	{
		if (_clickMaskRect != null)
		{
			_clickMaskRect.gameObject.SetActive(value: false);
			_tishi_ui.SetActive(value: false);
		}
	}

	private void GuideFinish()
	{
		NeteaseLog.SendTutorialMessage("4_32", "当前置等级以及物资都达到要求，点击强化即可完成阶段提升", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		_guideManager.CanClick();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("featrue", (object)13);
		RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
		LocalPlayer.inst.model.FinishGuide(FeatureType.CardElite);
		Common.ClearChilds(_guideManager.ScreenMask.transform);
		_guideManager.GuideFinish();
	}

	private void AddClickMask(RectTransform Rect, UnityAction clickEvent, Vector2 appendLeftBottom, Vector2 appendRightTop, bool useFullScreen = false)
	{
		_guideManager.ScreenMask.GetComponent<CanvasGroup>().alpha = 0f;
		if (_clickMaskRect == null)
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
		_clickMaskRect.sizeDelta = Rect.sizeDelta;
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
		_guideManager.ScreenMask.GetComponent<CanvasGroup>().DOFade(1f, 1f).SetEase(Ease.InOutQuad);
	}
}
