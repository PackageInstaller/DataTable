using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CardBookGuideScript
{
	private GuideScriptManager _guideManager;

	private long _startTime;

	private CardItemV3Ctrl _firstItemCtrl;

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
		_guideManager.AddClickMask(component, OnClickOneLayer, new Vector2(-10f, 0f), new Vector2(8.5f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1403"), new Vector2(500f, 60f), new Vector2(-25f, 0f), 3, _guideManager.ClickBtnResponseArea);
	}

	private void OnClickOneLayer()
	{
		NeteaseLog.SendTutorialMessage("4_5", "点首页二层按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		_guideManager.HideClickMask();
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
		_guideManager.AddClickMask(btn, () =>
		{
			_guideManager.StartCoroutine(WaitGotoCardGroup());
		}, new Vector2(-10f, -10f), new Vector2(10f, 10f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1404"), new Vector2(470f, 60f), new Vector2(-27f, 0f), 3, _guideManager.ClickBtnResponseArea);
	}

	private IEnumerator WaitGotoCardGroup()
	{
		NeteaseLog.SendTutorialMessage("4_6", "点部队按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		_guideManager.HideClickMask();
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
		normalizedCheckCount = 0;
		while (ctrl._cardItemDic.Count == 0)
		{
			if (normalizedCheckCount > 3)
			{
				GuideFinish();
				yield break;
			}
			normalizedCheckCount++;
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
		_guideManager.AddClickMask(gameObject.GetComponent<RectTransform>(), () =>
		{
			_firstItemCtrl.OnPointerUp();
			_guideManager.StartCoroutine(WaitEnterCardInfo());
		}, new Vector2(-20f, 0f), new Vector2(0f, 15f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1332"), new Vector2(642f, 60f), new Vector2(28f, 62f), 4, _guideManager.ClickBtnResponseArea);
	}

	private IEnumerator WaitEnterCardInfo()
	{
		NeteaseLog.SendTutorialMessage("4_7", "点部队界面首位角色", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		_guideManager.HideClickMask();
		while (true)
		{
			GameObject levelUpBtn = WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardAttributePanel/UIRight/LevelUpBtn");
			if (levelUpBtn != null)
			{
				break;
			}
			yield return new WaitForSeconds(0.5f);
		}
		ShowClickTrain();
	}

	private void ShowClickTrain()
	{
		_guideManager.HideClickMask();
		CardAttributePanelCtrl hotComponent = WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardAttributePanel").GetHotComponent<CardAttributePanelCtrl>();
		if (hotComponent._isMaxLevel)
		{
			GuideFinish();
			return;
		}
		GameObject gameObject = WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardAttributePanel/UIRight/LevelUpBtn");
		_guideManager.AddClickMask(gameObject.GetComponent<RectTransform>(), () =>
		{
			_guideManager.StartCoroutine(WaitTrainMaterial());
		}, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1334"), new Vector2(944f, 60f), new Vector2(0f, 24f), 1, _guideManager.ClickBtnResponseArea);
	}

	private IEnumerator WaitTrainMaterial()
	{
		_guideManager.HideClickMask();
		CardAttributePanelCtrl ctrl = WMSceneManager.inst.CurScene.gameObject.FindChild("PanelsAnchor/CardAttributePanel").GetHotComponent<CardAttributePanelCtrl>();
		ctrl.OnClickLevelUpBtn();
		while (true)
		{
			GameObject lvPanel = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardLevelUpPanelV2");
			if (lvPanel != null)
			{
				break;
			}
			yield return new WaitForSeconds(0.5f);
		}
		yield return new WaitForSeconds(0.5f);
		ShowTrainMaterial();
	}

	private void ShowTrainMaterial()
	{
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardLevelUpPanelV2/Panel/DogFood/DogFoodsAnchor").gameObject;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.GetComponent<RectTransform>());
		GameObject btn = gameObject.transform.GetChild(0).gameObject.FindChild("icon_bg/iconColor");
		_guideManager.AddClickMask(btn.GetComponent<RectTransform>(), () =>
		{
			ShowTrainBtn(btn.transform.parent.parent.gameObject.GetHotComponent<DogFoodItemCtrl>());
		}, new Vector2(0f, 0f), new Vector2(0f, 0f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1335"), new Vector2(944f, 60f), new Vector2(0f, 18f), 1, _guideManager.ClickBtnResponseArea);
	}

	private void ShowTrainBtn(DogFoodItemCtrl ctrl)
	{
		NeteaseLog.SendTutorialMessage("4_9", "点训练界面-行动报告", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		_guideManager.HideClickMask();
		ctrl.OnClickContinueAdd();
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardLevelUpPanelV2/Panel/Btns/ConfirmBtn/Text").gameObject;
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		_guideManager.AddClickMask(gameObject.GetComponent<RectTransform>(), TrainFinish, new Vector2(-6f, -10f), new Vector2(6f, 6f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1336"), new Vector2(810f, 60f), new Vector2(0f, 21f), 1, _guideManager.ClickBtnResponseArea);
	}

	private void TrainFinish()
	{
		NeteaseLog.SendTutorialMessage("4_10", "点训练界面-训练按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.CardDevelop);
		_guideManager.HideClickMask();
		CardLevelUpPanelV2Ctrl hotComponent = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CardLevelUpPanelV2").GetHotComponent<CardLevelUpPanelV2Ctrl>();
		hotComponent.OnClickConfirmBtn();
		GuideFinish();
	}

	private void GuideFinish()
	{
		_guideManager.CanClick();
		if (!FeatureUnlockManager.ShouldGuideFeature(FeatureType.CardLevelUp) || FeatureUnlockManager.FinishFeatureGuide(FeatureType.CardLevelUp))
		{
		}
		Common.ClearChilds(_guideManager.ScreenMask.transform);
		_guideManager.GuideFinish();
	}
}
