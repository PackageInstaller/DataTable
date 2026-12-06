using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FinallyDialogManager : WMBaseDialog
{
	public AudioClip DefeatMusic;

	public AudioClip VictoryMusic;

	public RawImage BG;

	public GameObject WaitPage;

	public GameObject SkipWait;

	private BattleResult _result = BattleResult.None;

	private BattleMode _cuBattleMode;

	private List<ResultShow> _showList = new List<ResultShow>();

	private BaseFinallyDialog _currentFinallyPage;

	private SyncFinalData _syncData;

	private CallbackVoid _finishCallBack;

	private string _targetSceneCmd = string.Empty;

	private Dictionary<BattleMode, ResultShow[]> _dicResultShowList = new Dictionary<BattleMode, ResultShow[]> { 
	{
		BattleMode.Normal,
		new ResultShow[1]
	} };

	private Dictionary<ResultShow, string> _dicResultShowPath = new Dictionary<ResultShow, string>
	{
		{
			ResultShow.Common,
			"ScenePrefabs/FinallyDialog/CommonFinishDialog"
		},
		{
			ResultShow.Settlement,
			"ScenePrefabs/FinallyDialog/SettlementDialogNew"
		}
	};

	private List<WMCallBackVoid> _addCallBack = new List<WMCallBackVoid>();

	public static void ShowFinallyManager(SyncFinalData data, RenderTexture render, string targetSceneCmd, CallbackVoid finishCallBack)
	{
		BattleMode mode = BattleMode.Normal;
		FinallyDialogManager hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/FinallyDialog/FinallyDialogManager.prefab", -1, string.Empty).GetHotComponent<FinallyDialogManager>();
		hotComponent.gameObject.GetComponent<RectTransform>().offsetMax = Vector2.zero;
		hotComponent.gameObject.GetComponent<RectTransform>().offsetMin = Vector2.zero;
		hotComponent.init(data, mode, render, targetSceneCmd, finishCallBack);
	}

	private void init(SyncFinalData data, BattleMode mode, RenderTexture render, string targetSceneCmd, CallbackVoid finishCallBack)
	{
		BG.texture = render;
		_syncData = data;
		_result = data.result;
		_cuBattleMode = mode;
		_targetSceneCmd = targetSceneCmd;
		_finishCallBack = finishCallBack;
		_showList.Clear();
		_showList.AddRange(_dicResultShowList.get_Item(_cuBattleMode));
		ShowModeFinally();
	}

	private void ShowModeFinally()
	{
		ShowModeFinallyWhithSettlementData(_result);
	}

	private void ShowModeFinallyWhithSettlementData(BattleResult result)
	{
		ResultShow resultShow = _showList.get_Item(0);
		string text = _dicResultShowPath.get_Item(resultShow);
		BaseFinallyDialog baseFinallyDialog;
		if (resultShow == ResultShow.Common)
		{
			text += ((result != BattleResult.Victory) ? "Fail.prefab" : "Win.prefab");
			GameObject gameObject = WMResources.Load<GameObject>(text);
			baseFinallyDialog = ((result != BattleResult.Victory) ? ((BaseFinallyDialog)LogicUtils.AddGameObjectChild(transform, text, -1, string.Empty, isSetSizeZero: true).GetHotComponent<CommonFinallyDialogFail>()) : ((BaseFinallyDialog)LogicUtils.AddGameObjectChild(transform, text, -1, string.Empty, isSetSizeZero: true).GetHotComponent<CommonFinallyDialogWin>()));
		}
		else
		{
			GameObject gameObject2 = WMResources.Load<GameObject>(text);
			baseFinallyDialog = LogicUtils.AddGameObjectChild(transform, text, -1, string.Empty, isSetSizeZero: true).GetHotComponent<BaseFinallyDialog>();
		}
		baseFinallyDialog.ShowDialog(result, _syncData);
		_currentFinallyPage = baseFinallyDialog;
		_showList.RemoveAt(0);
	}

	public void OnClickSkipWait()
	{
		StopAllCoroutines();
		OnBack();
	}

	public void ContinueCallBack()
	{
		BG.raycastTarget = false;
		ResFinalData resFinalData = new ResFinalData();
		resFinalData.CardIdList = new List<int>();
		resFinalData.NewCardIdList = new List<int>();
		resFinalData.ResList = new List<object>();
		List<int> guideCardRewards = GetGuideCardRewards();
		if (_syncData.resList != null)
		{
			if (_syncData.resList.Count == 0)
			{
				CheckClickContinue();
				return;
			}
			for (int i = 0; i < _syncData.resList.Count; i++)
			{
				Dictionary<string, object> dictionary = _syncData.resList.get_Item(i) as Dictionary<string, object>;
				int num = int.Parse(dictionary.get_Item("r_type").ToString());
				switch (num)
				{
				case 1:
				case 2:
				{
					int item = int.Parse(dictionary.get_Item("r_id").ToString());
					resFinalData.CardIdList.Add(item);
					if (num == 1)
					{
						resFinalData.NewCardIdList.Add(item);
					}
					else if (guideCardRewards.Contains(item))
					{
						resFinalData.NewCardIdList.Add(item);
					}
					break;
				}
				case 7:
				{
					int exp = int.Parse(dictionary.get_Item("r_num").ToString());
					resFinalData.Exp = exp;
					break;
				}
				default:
					resFinalData.ResList.Add(dictionary);
					break;
				}
			}
			CommonResSceneCtrl.inst.ShowAll(resFinalData, (bool isBoo) =>
			{
				CheckClickContinue();
			}, isDrawCard: false);
		}
		else
		{
			CheckClickContinue();
		}
	}

	private List<int> GetGuideCardRewards()
	{
		List<int> list = new List<int>();
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBeginnerGuideStoryConfig = LogicCache.DicBeginnerGuideStoryConfig;
		int count = dicBeginnerGuideStoryConfig.Count;
		for (int i = 1; i <= count; i++)
		{
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(i, dicBeginnerGuideStoryConfig);
			string text = dicByKey.get_Item("map_id");
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array = LogicCache.GetMapsDicByKey(text).get_Item("first_winReward").Split(';');
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split('-');
				if (array2[0] == "1")
				{
					list.Add(int.Parse(array2[1]));
				}
			}
		}
		return list;
	}

	private void CheckClickContinue()
	{
		if (_showList.Count == 0)
		{
			if (_addCallBack.Count > 0)
			{
				_addCallBack.get_Item(0)();
				_addCallBack.RemoveAt(0);
			}
			else
			{
				OnBack();
			}
		}
		else
		{
			HotBehaviour.Destroy(_currentFinallyPage.gameObject);
			_currentFinallyPage = null;
			ShowModeFinallyWhithSettlementData(_result);
		}
	}

	private void OnBack()
	{
		if (!string.IsNullOrEmpty(_targetSceneCmd))
		{
			BaseBattleScene.inst.BattleModeCtrl.OnBack(_result, _targetSceneCmd);
		}
		HideDialog();
		if (_finishCallBack != null)
		{
			_finishCallBack();
		}
	}
}
