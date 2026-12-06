using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ArmylineGuideScript
{
	private GuideScriptManager _guideManager;

	private RectTransform _clickMaskRect;

	private Button _maskBtn;

	private GameObject _guideObject;

	private GameObject _tishi_ui;

	private GuidePointerCtrl _guideTipCtrl;

	private long _startTime;

	private int _beforeLevel;

	private ChapterStoryLineSceneCtrl _storyLineDialogCtrl;

	public void Start(ChapterStoryLineSceneCtrl ctrl)
	{
		if (!ctrl._nodeListItems.ContainsKey(2))
		{
			Debug.LogError("节点2尚未加载，无法引导");
			return;
		}
		_storyLineDialogCtrl = ctrl;
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_beforeLevel = LocalPlayer.inst.model.level;
		InitGuideTip();
		WaitTalker();
	}

	private void WaitTalker()
	{
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1166") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.M3lee, ShowClickBtn);
	}

	private void ShowClickBtn()
	{
		GameObject gameObject = _storyLineDialogCtrl._nodeListItems.get_Item(2).gameObject;
		Vector2 sizeDelta = _storyLineDialogCtrl._nodeListItems.get_Item(2).gameObject.GetComponent<RectTransform>().sizeDelta;
		GameObject guideObject = Object.Instantiate(gameObject.gameObject);
		AddClickMask(gameObject.transform.position, sizeDelta, guideObject, NextTalker);
	}

	private void NextTalker()
	{
		_storyLineDialogCtrl._nodeListItems.get_Item(2).OnClickNode();
		_storyLineDialogCtrl._nodeListItems.get_Item(2)._callbackNode?.Invoke(_storyLineDialogCtrl._nodeListItems.get_Item(2)._nodeId);
		HideClickMask();
		_guideTipCtrl.ShowTip(new List<string> { WMClientLanguage.GetString("Key1167") }, needMask: true, AnchorType.Right, new Vector3(-370f, 370f, 0f), GuideHeadType.M3lee, GuideFinish);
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
		dictionary.set_Item("featrue", (object)1);
		RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
		LocalPlayer.inst.model.FinishGuide(FeatureType.MainChapterNormal);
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
