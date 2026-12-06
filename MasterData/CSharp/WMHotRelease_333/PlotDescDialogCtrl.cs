using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlotDescDialogCtrl : WMBaseDialog
{
	public RawImage BG;

	public RawImage BeforeUnLock;

	public Text MapNameBefore;

	public TextMeshProUGUI PlotDesc;

	private string _beforeBattle;

	private string _storyTableName;

	private int _storyLineID;

	private int _storyType;

	private CallbackVoid _callback;

	private CallbackVoid _closeBack;

	private CallBackBool _closeSmoke;

	public static void Show(string storyTableName, string beforeBattle, string afterBattle, int storyLineID, string mapName, string PlotDesc, CallbackVoid callback, CallbackVoid closeBack, CallBackBool closeSmoke = null)
	{
		PlotDescDialogCtrl plotDescDialogCtrl = LogicUtils.AddChild<PlotDescDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterStoryLine/PlotDescDialog.prefab", -1, string.Empty);
		plotDescDialogCtrl.Init(storyTableName, beforeBattle, afterBattle, storyLineID, mapName, PlotDesc, callback, closeBack, closeSmoke);
	}

	public void Init(string storyTableName, string beforeBattle, string afterBattle, int storyLineID, string mapName, string PlotDescStr, CallbackVoid callback, CallbackVoid closeBack, CallBackBool closeSmoke)
	{
		EffectUtils.ShowBlurEffect(gameObject, BG);
		_storyTableName = storyTableName;
		_beforeBattle = beforeBattle;
		_storyLineID = storyLineID;
		_callback = callback;
		_closeBack = closeBack;
		_closeSmoke = closeSmoke;
		MapNameBefore.text = mapName;
		PlotDesc.text = PlotDescStr;
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			PlotDesc.alignment = TextAlignmentOptions.TopLeft;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_beforeBattle, LogicCache.DicSynopsisConfig);
		string text = ((!string.IsNullOrEmpty(dicByKey.get_Item("image_name"))) ? dicByKey.get_Item("image_name") : "unlock-common");
		WMResourcesHelper.LoadTextureToRawImage(BeforeUnLock, "Textures/FileScene/" + text + ".png", (Texture tex) =>
		{
			BeforeUnLock.SetNativeSize();
		});
	}

	public void OnClickBeforeBattle()
	{
		_storyType = 1;
		if (_closeSmoke != null)
		{
			_closeSmoke(value: false);
		}
		StoryManager.Inst.ShowStoryDialog(_storyTableName, _beforeBattle, _storyLineID, _storyType, MapNameBefore.text, string.Empty, () =>
		{
			if (_callback != null)
			{
				_callback();
			}
			if (_closeBack != null)
			{
				_closeBack();
			}
			HotBehaviour.Destroy(gameObject);
		}, isOnlyStory: true);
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
