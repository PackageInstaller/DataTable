using System.Collections;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Army2_1GuideScript
{
	private GuideScriptManager _guideManager;

	private RectTransform _clickMaskRect;

	private Button _maskBtn;

	private GameObject _tishi_ui;

	private long _startTime;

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
			ForceClickArmyBtn();
			break;
		case 2:
			ForceClickFirstLayer();
			break;
		default:
			Debug.LogError("层级错误");
			break;
		}
	}

	private void ForceClickFirstLayer()
	{
		RectTransform component = WMSceneManager.inst.CurScene.gameObject.FindChild("UIPanel/Layers/First").GetComponent<RectTransform>();
		AddClickMask(component, OnClickOneLayer, new Vector2(-10f, 0f), new Vector2(8.5f, 0f));
	}

	private void OnClickOneLayer()
	{
		NeteaseLog.SendTutorialMessage("4_14", "点首页2层按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		MainScene hotComponent = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		hotComponent.OnClickFirst();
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
		RectTransform btn = WMSceneManager.inst.CurScene.gameObject.FindChild("UIPanel/UIRight/FirstLayerPanel/Team/teambt").GetComponent<RectTransform>();
		AddClickMask(btn, () =>
		{
			_guideManager.StartCoroutine(WaitGotoCardGroup());
		}, new Vector2(-10f, -10f), new Vector2(10f, 10f));
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1404"), new Vector2(470f, 60f), new Vector2(-27f, 0f), 3, _clickMaskRect);
	}

	private IEnumerator WaitGotoCardGroup()
	{
		NeteaseLog.SendTutorialMessage("4_15", "点首页2层-部队按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		MainScene main = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		main.firstLayerPanelCtrl.OnClickTeam();
		while (!(WMSceneManager.inst.CurScene.gameObject.GetHotComponent<CardBookSceneCtrl>() != null))
		{
			yield return new WaitForSeconds(0.5f);
		}
		Animator animator = WMSceneManager.inst.CurScene.gameObject.GetComponent<Animator>();
		int normalizedCheckCount = 0;
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (normalizedCheckCount > 4 && info.normalizedTime >= 1f && info.IsName("CardBookScene"))
			{
				break;
			}
			normalizedCheckCount++;
			yield return new WaitForSeconds(0.2f);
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
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		AddClickMask(gameObject.GetComponent<RectTransform>(), () =>
		{
			_firstItemCtrl.OnPointerUp();
			_guideManager.StartCoroutine(WaitEnterCardInfo());
		}, new Vector2(-15f, 0f), new Vector2(0f, 15f));
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1364"), new Vector2(642f, 60f), new Vector2(28f, 62f), 4, _clickMaskRect);
	}

	private IEnumerator WaitEnterCardInfo()
	{
		NeteaseLog.SendTutorialMessage("4_16", "点部队界面首位角色", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		while (true)
		{
			GameObject btn = WMSceneManager.inst.CurScene.gameObject.FindChild("BaseInfo/UILeft/Tabs/TabsGroup/Skill");
			if (btn != null)
			{
				break;
			}
			yield return new WaitForSeconds(0.5f);
		}
		ShowClickSkill();
	}

	private void ShowClickSkill()
	{
		HideClickMask();
		RectTransform component = WMSceneManager.inst.CurScene.gameObject.FindChild("BaseInfo/UILeft/Tabs/TabsGroup").GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		GameObject gameObject = WMSceneManager.inst.CurScene.gameObject.FindChild("BaseInfo/UILeft/Tabs/TabsGroup/Skill");
		AddClickMask(gameObject.GetComponent<RectTransform>(), () =>
		{
			_guideManager.StartCoroutine(WaitSkillPanel());
		}, new Vector2(65f, 0f), new Vector2(0f, 0f));
		_guideImgCtrl.TipText.gameObject.SetActive(value: false);
		_guideImgCtrl.TextBase.gameObject.SetActive(value: false);
	}

	private IEnumerator WaitSkillPanel()
	{
		NeteaseLog.SendTutorialMessage("4_17", "点总览界面-技能按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		WMSceneManager.inst.CurScene.gameObject.GetHotComponent<CardDevelopSceneCtrl>().SkillTg.isOn = true;
		HideClickMask();
		while (!(WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardSkillPanel") != null))
		{
			yield return new WaitForSeconds(0.5f);
		}
		ShowCardSkill();
	}

	private void ShowCardSkill()
	{
		GameObject gameObject = WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardSkillPanel/SkillGroup/Group").gameObject;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.GetComponent<RectTransform>());
		GameObject skill1 = gameObject.transform.GetChild(0).gameObject;
		AddClickMask(skill1.GetComponent<RectTransform>(), () =>
		{
			_guideManager.StartCoroutine(ShowSkill(skill1));
		}, new Vector2(0f, 0f), new Vector2(0f, 0f), useFullScreen: true);
	}

	private IEnumerator ShowSkill(GameObject skillItemObj)
	{
		skillItemObj.GetComponent<Toggle>().isOn = true;
		while (!(WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardSkillPanel/SkillInfo") != null) || !WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardSkillPanel/SkillInfo").activeSelf)
		{
			yield return new WaitForSeconds(0.5f);
		}
		yield return new WaitForSeconds(0.5f);
		ShowSkillInfo();
	}

	private void ShowSkillInfo()
	{
		NeteaseLog.SendTutorialMessage("4_20", "当前选择技能的详细属性", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		HideClickMask();
		GameObject gameObject = WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardSkillPanel/SkillInfo/Content/LevelUp");
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		AddClickMask(gameObject.GetComponent<RectTransform>(), ShowLevelUpPanel, new Vector2(0f, 0f), new Vector2(0f, 10f));
	}

	private void ShowLevelUpPanel()
	{
		_guideManager.StartCoroutine(GuideFinish());
	}

	private void HideClickMask()
	{
		if (_clickMaskRect != null)
		{
			_clickMaskRect.gameObject.SetActive(value: false);
			_tishi_ui.SetActive(value: false);
		}
	}

	private IEnumerator GuideFinish()
	{
		Common.ClearChilds(_guideManager.ScreenMask.transform);
		CardSkillPanelCtrl ctrl = WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardSkillPanel").GetHotComponent<CardSkillPanelCtrl>();
		ctrl.ShowLevelUpDialog();
		yield return new WaitForSeconds(0.5f);
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.CardSkill))
		{
			if (FeatureUnlockManager.FinishFeatureGuide(FeatureType.CardSkill))
			{
				FeatureUnlockManager.ShowGuideDictionary(FeatureType.CardSkill);
			}
		}
		else
		{
			FeatureUnlockManager.ShowGuideDictionary(FeatureType.CardSkill);
		}
		_guideManager.CanClick();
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
