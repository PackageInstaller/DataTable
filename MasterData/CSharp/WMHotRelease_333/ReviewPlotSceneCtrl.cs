using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReviewPlotSceneCtrl : WMBaseDialog
{
	public GameObject BeforeBtn;

	public GameObject AfterBtn;

	public RectTransform Base;

	public RawImage BG;

	public RawImage BeforeUnLock;

	public RawImage BeforeLock1;

	public Text MapNameBefore;

	public RawImage AfterUnLock;

	public RawImage AfterLock1;

	public Text MapNameAfter;

	private string _beforeBattle;

	private string _afterBattle;

	private string _storyTableName;

	private int _storyLineID;

	private int _storyType;

	private bool _beforeBattleNoPass;

	private bool _afterBattleNoPass;

	private CallbackVoid _storyStartCallback;

	private CallbackVoid _closeBack;

	private string _mapName;

	private string _mapId;

	public static Transform Show(string storyTableName, string beforeBattle, string afterBattle, int storyLineID, string mapName, bool beforeBattleBool, bool afterBattleBool, string mapId, CallbackVoid callback, CallbackVoid closeBack)
	{
		ReviewPlotSceneCtrl reviewPlotSceneCtrl = LogicUtils.AddChild<ReviewPlotSceneCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterStoryLine/ReviewPlotScene.prefab", -1, string.Empty);
		reviewPlotSceneCtrl.Init(storyTableName, beforeBattle, afterBattle, storyLineID, mapName, beforeBattleBool, afterBattleBool, mapId, callback, closeBack);
		return reviewPlotSceneCtrl.transform;
	}

	public void Init(string storyTableName, string beforeBattle, string afterBattle, int storyLineID, string mapName, bool beforeBattleBool, bool afterBattleBool, string mapId, CallbackVoid callback, CallbackVoid closeBack)
	{
		_storyTableName = storyTableName;
		_beforeBattle = beforeBattle;
		_afterBattle = afterBattle;
		_storyLineID = storyLineID;
		_storyStartCallback = callback;
		_closeBack = closeBack;
		_mapName = mapName;
		_mapId = mapId;
		_beforeBattleNoPass = beforeBattleBool;
		_afterBattleNoPass = afterBattleBool;
		MapNameBefore.text = mapName + " " + HotBehaviour.LANG("833");
		MapNameAfter.text = mapName + " " + HotBehaviour.LANG("834");
		EffectUtils.ShowBlurEffect(gameObject, BG);
		if (_beforeBattle == "-1")
		{
			BeforeBtn.SetActive(value: false);
		}
		else if (_beforeBattleNoPass)
		{
			BeforeUnLock.gameObject.SetActive(value: false);
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_beforeBattle, LogicCache.DicSynopsisConfig);
			string text = ((!string.IsNullOrEmpty(dicByKey.get_Item("image_name"))) ? dicByKey.get_Item("image_name") : "unlock-common");
			WMResourcesHelper.LoadTextureToRawImage(BeforeLock1, "Textures/FileScene/" + text + ".png", (Texture tex) =>
			{
				BeforeLock1.SetNativeSize();
			});
			BeforeLock1.gameObject.SetActive(value: true);
		}
		else
		{
			IReadOnlyDictionary<string, string> dicByKey2 = LogicCache.GetDicByKey(_beforeBattle, LogicCache.DicSynopsisConfig);
			string text2 = ((!string.IsNullOrEmpty(dicByKey2.get_Item("image_name"))) ? dicByKey2.get_Item("image_name") : "unlock-common");
			WMResourcesHelper.LoadTextureToRawImage(BeforeUnLock, "Textures/FileScene/" + text2 + ".png", (Texture tex) =>
			{
				BeforeUnLock.SetNativeSize();
			});
		}
		if (_afterBattle == "-1")
		{
			AfterBtn.SetActive(value: false);
		}
		else if (_afterBattleNoPass)
		{
			AfterUnLock.gameObject.SetActive(value: false);
			IReadOnlyDictionary<string, string> dicByKey3 = LogicCache.GetDicByKey(_afterBattle, LogicCache.DicSynopsisConfig);
			string text3 = ((!string.IsNullOrEmpty(dicByKey3.get_Item("image_name"))) ? dicByKey3.get_Item("image_name") : "unlock-common");
			WMResourcesHelper.LoadTextureToRawImage(AfterLock1, "Textures/FileScene/" + text3 + ".png", (Texture tex) =>
			{
				AfterLock1.SetNativeSize();
			});
			AfterLock1.gameObject.SetActive(value: true);
		}
		else
		{
			IReadOnlyDictionary<string, string> dicByKey4 = LogicCache.GetDicByKey(_afterBattle, LogicCache.DicSynopsisConfig);
			string text4 = ((!string.IsNullOrEmpty(dicByKey4.get_Item("image_name"))) ? dicByKey4.get_Item("image_name") : "unlock-common");
			WMResourcesHelper.LoadTextureToRawImage(AfterUnLock, "Textures/FileScene/" + text4 + ".png", (Texture tex) =>
			{
				AfterUnLock.SetNativeSize();
			});
		}
	}

	public void OnClickBeforeBattle()
	{
		_storyType = 1;
		if (_storyStartCallback != null)
		{
			_storyStartCallback();
		}
		StoryManager.Inst.ShowStoryDialog(_storyTableName, _beforeBattle, _storyLineID, _storyType, _mapName, _mapId, () =>
		{
			OnClickClose();
		});
	}

	public void OnClickAfterBattle()
	{
		_storyType = 2;
		if (_storyStartCallback != null)
		{
			_storyStartCallback();
		}
		StoryManager.Inst.ShowStoryDialog(_storyTableName, _afterBattle, _storyLineID, _storyType, _mapName, _mapId, () =>
		{
			OnClickClose();
		});
	}

	public void OnClickClose()
	{
		if (_closeBack != null)
		{
			_closeBack();
		}
		HotBehaviour.Destroy(gameObject);
	}
}
