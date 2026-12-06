using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ForceGuideScript
{
	private GuideScriptManager _guideManager;

	private RectTransform _clickMaskRect;

	private Button _maskBtn;

	private GameObject _guideObject;

	private GameObject _tishi_ui;

	private GuidePointerCtrl _guideTipCtrl;

	private long _startTime;

	private int _beforeLevel;

	private CardItemV3Ctrl _firstItemCtrl;

	public void Start(CardBookSceneCtrl ctrl)
	{
		if (ctrl._cardItemDic.Count == 0)
		{
			Debug.LogError("此时还没有卡牌，结束引导");
		}
		_firstItemCtrl = ctrl._cardItemDic.First().Value;
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_beforeLevel = LocalPlayer.inst.model.level;
		InitGuideTip();
		WaitTalker();
	}

	private void WaitTalker()
	{
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1177") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.Alan, ShowClickBtn);
	}

	private void ShowClickBtn()
	{
		GameObject gameObject = _firstItemCtrl.gameObject;
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		GameObject guideObject = Object.Instantiate(gameObject.gameObject);
		AddClickMask(gameObject.transform.position, sizeDelta, guideObject, WaitTalker2);
	}

	private void WaitTalker2()
	{
		HideClickMask();
		_firstItemCtrl.OnPointerUp();
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1178") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.Alan, ShowFileBtn);
	}

	private void ShowFileBtn()
	{
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.FindChild("CardAllDevelopPanel/ShowPanels/CardAttributePanel/LeftTop/BtnsGrid/FileBtn");
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		GameObject guideObject = Object.Instantiate(gameObject.gameObject);
		AddClickMask(gameObject.transform.position, sizeDelta, guideObject, WaitFileTalker);
	}

	private void WaitFileTalker()
	{
	}

	private void ShowReturnBtn()
	{
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.FindChild("CardFileDialog/Return");
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		GameObject guideObject = Object.Instantiate(gameObject.gameObject);
		AddClickMask(gameObject.transform.position, sizeDelta, guideObject, ShowTrainBtn);
	}

	private void ShowTrainBtn()
	{
		HideClickMask();
		UIRootCtrl.inst.defaultPanel.FindChild("CardFileDialog").GetHotComponent<CardFileDialogCtrl>().OnClickReturn();
	}

	private void WaitTalker3()
	{
		HideClickMask();
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1180") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.Alan, ShowReturnBtn2);
	}

	private void ShowReturnBtn2()
	{
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.FindChild("CardAllDevelopPanel/Return");
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		GameObject guideObject = Object.Instantiate(gameObject.gameObject);
		AddClickMask(gameObject.transform.position, sizeDelta, guideObject, ShowStrengthBtn);
	}

	private void ShowStrengthBtn()
	{
		HideClickMask();
	}

	private void WaitTalker4()
	{
		HideClickMask();
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1191") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.Alan, ShowReturnBtn3);
	}

	private void ShowReturnBtn3()
	{
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.FindChild("CardAllDevelopPanel/Return");
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		GameObject guideObject = Object.Instantiate(gameObject.gameObject);
		AddClickMask(gameObject.transform.position, sizeDelta, guideObject, ShowSkillBtn);
	}

	private void ShowSkillBtn()
	{
		HideClickMask();
	}

	private void WaitTalker5()
	{
		HideClickMask();
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1181") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.Alan, ShowReturnBtn4);
	}

	private void ShowReturnBtn4()
	{
		GameObject gameObject = UIRootCtrl.inst.defaultPanel.FindChild("CardAllDevelopPanel/Return");
		Vector2 sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
		GameObject guideObject = Object.Instantiate(gameObject.gameObject);
		AddClickMask(gameObject.transform.position, sizeDelta, guideObject, ShowPotenBtn);
	}

	private void ShowPotenBtn()
	{
		HideClickMask();
	}

	private void WaitTalker6()
	{
		HideClickMask();
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1182") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.Alan, GuideFinish);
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
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("featrue", (object)5);
		RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
		LocalPlayer.inst.model.FinishGuide(FeatureType.CardBook);
		_guideManager.GuideFinish();
		Object.Destroy(_guideTipCtrl.gameObject);
	}

	private void AddClickMask(Vector3 originPos, Vector2 size, GameObject guideObject, UnityAction clickEvent)
	{
		if (_maskBtn == null)
		{
			GameObject gameObject = LogicUtils.AddGameObjectChild(_guideManager.ScreenMask.transform, "ScenePrefabs/Guide/GuideClickMask.prefab", -1, string.Empty);
			_clickMaskRect = gameObject.transform as RectTransform;
			_maskBtn = gameObject.transform.GetChild(0).GetComponent<Button>();
		}
		Vector3 localPosition = UIRootCtrl.inst.defaultCanvas.transform.InverseTransformPoint(originPos);
		_clickMaskRect.localPosition = localPosition;
		_guideObject = guideObject;
		_guideObject.transform.SetParent(_guideManager.ScreenMask.transform);
		_guideObject.transform.localPosition = localPosition;
		_guideObject.transform.localScale = Vector2.one;
		_tishi_ui = LogicUtils.AddGameObjectChild(_guideManager.ScreenMask.transform, "Effect/UIEffect/tishi_ui.prefab", -1, string.Empty);
		_clickMaskRect.SetAsLastSibling();
		_clickMaskRect.gameObject.SetActive(value: true);
		_clickMaskRect.sizeDelta = size;
		_maskBtn.onClick.RemoveAllListeners();
		if (clickEvent != null)
		{
			_maskBtn.onClick.AddListener(clickEvent);
		}
		_tishi_ui.transform.localPosition = localPosition;
		_tishi_ui.SetActive(value: true);
	}

	private void InitGuideTip()
	{
		GameObject gameObject = LogicUtils.CreatePrefab(_guideManager.ScreenMask.transform, "ScenePrefabs/Guide/GuidePointer.prefab");
		gameObject.transform.localEulerAngles = Vector3.zero;
		_guideTipCtrl = gameObject.GetHotComponent<GuidePointerCtrl>();
		_guideTipCtrl.Hide();
	}
}
