using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Army1_1GuideScript
{
	private GuideScriptManager _guideManager;

	private RectTransform _clickMaskRect;

	private Button _maskBtn;

	private GameObject _guideObject;

	private GameObject _tishi_ui;

	private GuidePointerCtrl _guideTipCtrl;

	private long _startTime;

	private int _beforeLevel;

	private string _mapId;

	private UIGuideImage _guideImgCtrl;

	public void Start(string mapId = null)
	{
		_mapId = mapId;
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.BanClick();
		_beforeLevel = LocalPlayer.inst.model.level;
		ShowReturnClickBtn();
	}

	private void ShowReturnClickBtn()
	{
		string id = ReturnStr(_mapId, "1_33", "4_2", "4_11");
		string name = ReturnStr(_mapId, "陆军线1-1战斗结算", "陆军线1-2战斗结算", "陆军线或空军线2-1战斗结算");
		NeteaseLog.SendTutorialMessage(id, name, _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		Transform transform = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("FinallyDialogManagerV2/CommonFinishDialog/MiddleBottom/BtnReturn").transform;
		Vector2 sizeDelta = transform.GetComponent<RectTransform>().sizeDelta;
		AddClickMask(transform.transform.position, sizeDelta, () =>
		{
			_guideManager.StartCoroutine(WaitForwardChapterFinish());
		}, Vector2.zero, Vector2.zero);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1328"), new Vector2(110f, 60f), new Vector2(6f, 29f), 1, _clickMaskRect);
	}

	private IEnumerator WaitForwardChapterFinish()
	{
		HideClickMask();
		CommonFinallyDialog ctrl = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("FinallyDialogManagerV2/CommonFinishDialog").gameObject.GetHotComponent<CommonFinallyDialog>();
		while (ctrl._disableBtns)
		{
			yield return new WaitForSeconds(0.1f);
		}
		ctrl.OnClickReturn();
		while (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.ChapterStoryLineScene))
		{
			yield return new WaitForSeconds(0.1f);
		}
		ShowReturnClickBtn2();
	}

	private void ShowReturnClickBtn2()
	{
		string id = ReturnStr(_mapId, "1_34", "4_3", "4_12");
		NeteaseLog.SendTutorialMessage(id, "点击返回关卡按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		Transform transform = WMSceneManager.inst.CurScene.gameObject.FindChild("Content/Panel/RightTop/ReturnMainScene").transform;
		Vector2 sizeDelta = transform.GetComponent<RectTransform>().sizeDelta;
		AddClickMask(transform.transform.position, sizeDelta, () =>
		{
			WMSceneManager.inst.CurScene.gameObject.GetHotComponent<ChapterStoryLineSceneCtrl>().OnClickReturnMainscene();
			GuideFinish();
		}, Vector2.zero, Vector2.zero);
		_guideImgCtrl.SetText(WMClientLanguage.GetString("Key1329"), new Vector2(310f, 60f), new Vector2(0f, -28f), 2, _clickMaskRect);
		_guideManager.CanClick();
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
		string id = ReturnStr(_mapId, "1_35", "4_4", "4_13");
		NeteaseLog.SendTutorialMessage(id, "点击主界面按钮", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (_mapId == "010101")
		{
			dictionary.set_Item("featrue", (object)59);
			LocalPlayer.inst.model.FinishGuide(FeatureType.principalline1_1End);
			NeteaseLog.SendTutorialMessage("3_2", "功能解锁", _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.Mainscene);
		}
		else if (_mapId == "010102")
		{
			dictionary.set_Item("featrue", (object)63);
			LocalPlayer.inst.model.FinishGuide(FeatureType.principalline1_2End);
		}
		else if (_mapId == "010201" || _mapId == "020201")
		{
			dictionary.set_Item("featrue", (object)64);
			LocalPlayer.inst.model.FinishGuide(FeatureType.ArmyorAirline2_1End);
		}
		RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
		Common.ClearChilds(_guideManager.ScreenMask.transform);
		_guideManager.GuideFinish();
	}

	private string ReturnStr(string _mapId, string result1, string result2, string result3)
	{
		switch (_mapId)
		{
		case "010101":
			return result1;
		case "010102":
			return result2;
		case "010201":
		case "020201":
			return result3;
		default:
			return string.Empty;
		}
	}

	private void AddClickMask(Vector3 originPos, Vector2 size, UnityAction clickEvent, Vector2 appendLeftBottom, Vector2 appendRightTop)
	{
		_guideManager.ScreenMask.GetComponent<CanvasGroup>().alpha = 0f;
		if (_maskBtn == null)
		{
			GameObject gameObject = LogicUtils.AddGameObjectChild(_guideManager.ScreenMask.transform, "ScenePrefabs/Guide/GuideClickMask.prefab", -1, string.Empty);
			_clickMaskRect = gameObject.transform as RectTransform;
			_maskBtn = gameObject.transform.GetChild(0).GetComponent<Button>();
		}
		Vector3 localPosition = UIRootCtrl.inst.defaultCanvas.transform.InverseTransformPoint(originPos);
		_clickMaskRect.localPosition = localPosition;
		if (_tishi_ui == null)
		{
			_tishi_ui = LogicUtils.AddGameObjectChild(_guideManager.ScreenMask.transform, "ScenePrefabs/Guide/GuideRectRange.prefab", -1, string.Empty);
			_tishi_ui.GetComponent<RectTransform>().sizeDelta = _guideManager.ScreenMask.GetComponent<RectTransform>().sizeDelta;
		}
		_guideImgCtrl = _tishi_ui.GetComponent<UIGuideImage>();
		_clickMaskRect.SetAsLastSibling();
		_clickMaskRect.gameObject.SetActive(value: true);
		_clickMaskRect.sizeDelta = size;
		_clickMaskRect.offsetMax += appendRightTop;
		_clickMaskRect.offsetMin += appendLeftBottom;
		_maskBtn.onClick.RemoveAllListeners();
		if (clickEvent != null)
		{
			_maskBtn.onClick.AddListener(clickEvent);
		}
		_guideImgCtrl.SetRangeWithUI(_clickMaskRect);
		_tishi_ui.SetActive(value: true);
		_guideManager.ScreenMask.GetComponent<CanvasGroup>().DOFade(1f, 1f).SetEase(Ease.InOutQuad);
	}
}
