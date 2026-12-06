using System.Collections.Generic;
using UnityEngine;

public class FinallyDialogManagerV2 : WMBaseDialog
{
	private SyncFinalDataV2 _syncData;

	private string _targetSceneCmd = string.Empty;

	private CommonFinallyDialog _finallyDialogCtrl;

	private MapRecord _mapRecord;

	private GameObject _mask;

	private bool _isQuit;

	private bool _isQuitCardGroup;

	private Dictionary<string, string> _guideLogId = new Dictionary<string, string>
	{
		{ "10001", "1_9" },
		{ "10002", "1_16" },
		{ "10003", "1_20" },
		{ "10004", "1_24" }
	};

	private Dictionary<string, string> _guideLogName = new Dictionary<string, string>
	{
		{ "10001", "0-1战斗结算" },
		{ "10002", "0-2战斗结算" },
		{ "10003", "0-3关卡结算" },
		{ "10004", "0-4战斗结算(新功能解锁)" }
	};

	private long _startTime;

	private List<string> _donotNeedShowAwadMapList = new List<string> { "10001", "10002", "10003" };

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged += RefreshStrength;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged -= RefreshStrength;
	}

	public static void ShowFinallyManager(SyncFinalDataV2 data, string targetSceneCmd, MapRecord mapRecord, GameObject Mask = null, bool isQuit = false, bool isQuitCardGroup = false)
	{
		FinallyDialogManagerV2 hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/FinallyDialog/FinallyDialogManagerV2.prefab", -1, string.Empty).GetHotComponent<FinallyDialogManagerV2>();
		hotComponent.gameObject.GetComponent<RectTransform>().offsetMax = Vector2.zero;
		hotComponent.gameObject.GetComponent<RectTransform>().offsetMin = Vector2.zero;
		hotComponent.Init(data, targetSceneCmd, mapRecord, Mask, isQuit, isQuitCardGroup);
	}

	private void Init(SyncFinalDataV2 data, string targetSceneCmd, MapRecord mapRecord, GameObject Mask, bool isQuit, bool isQuitCardGroup)
	{
		_isQuit = isQuit;
		_isQuitCardGroup = isQuitCardGroup;
		_startTime = RpcClient.inst.ServerTime;
		if (PlayerGuideCtrl.IsInGuideBattle && _guideLogId.ContainsKey(mapRecord.MapId))
		{
			NeteaseLog.SendTutorialMessage(_guideLogId.get_Item(mapRecord.MapId), _guideLogName.get_Item(mapRecord.MapId), _startTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
		}
		_mask = Mask;
		_syncData = data;
		_targetSceneCmd = targetSceneCmd;
		_mapRecord = mapRecord;
		GameAudioManger.Inst.UnloadCharBattleSound();
		RefreshAllAudio();
		NeteaseLog.SendPlayerGuideBattleFinishMessage(GameCtrl.inst.MapInfo.id, "step5");
		if (_donotNeedShowAwadMapList.Contains(mapRecord.MapId) && PlayerGuideCtrl.IsInGuideBattle)
		{
			NeteaseLog.SendPlayerGuideBattleFinishMessage(GameCtrl.inst.MapInfo.id, "step6");
			OnClickReturnCallBack();
			if (PlayerGuideCtrl.IsInGuideBattle && _guideLogId.ContainsKey(_mapRecord.MapId))
			{
				NeteaseLog.SendTutorialMessage(_guideLogId.get_Item(_mapRecord.MapId), _guideLogName.get_Item(_mapRecord.MapId), _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
			}
		}
		else
		{
			ArrangeAndShowCardsGet();
		}
	}

	private void RefreshAllAudio(string eventName = "default")
	{
		bool flag = bool.Parse(Cookie.GetPublic("MusicSet", "true"));
		bool flag2 = bool.Parse(Cookie.GetPublic("AudioSet", "true"));
		bool flag3 = bool.Parse(Cookie.GetPublic("VoiceSet", "true"));
		if (flag)
		{
			GameAudioManger.Inst.PlayResultMusic(_syncData.stars, eventName);
		}
		else
		{
			GameAudioManger.Inst.StopBGM();
		}
		if (flag2)
		{
			GameAudioManger.Inst.OpenBattleSoundEffect();
		}
		else
		{
			GameAudioManger.Inst.CloseBattleSoundEffect();
		}
		if (!flag3)
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
		}
		GameAudioManger.Inst.SetBGMVolume(float.Parse(Cookie.GetPublic("MusicVolume", "1")));
		GameAudioManger.Inst.SetBattleSoundEffectVolume(float.Parse(Cookie.GetPublic("AudioVolume", "1")));
		GameAudioManger.Inst.SetVoiceVolume(float.Parse(Cookie.GetPublic("VoiceVolume", "1")));
	}

	private void ArrangeAndShowCardsGet()
	{
		ResFinalData cardsData = new ResFinalData();
		cardsData.CardIdList = new List<int>();
		cardsData.NewCardIdList = new List<int>();
		AddCardsData(ref cardsData, _syncData.commonRewardList);
		AddCardsData(ref cardsData, _syncData.firstWinRewardList);
		AddCardsData(ref cardsData, _syncData.threeStarsRewardList);
		if (_syncData.showFeatureType != null && _syncData.showFeatureType.Count != 0)
		{
			cardsData.ShowFeatureType = _syncData.showFeatureType;
		}
		CommonResSceneCtrl.inst.ShowAll(cardsData, (bool isDrawAgain) =>
		{
			if (_mask != null)
			{
				HotBehaviour.Destroy(_mask);
				_mask = null;
			}
			ShowModeFinally();
		}, isDrawCard: false);
	}

	private void ShowModeFinally()
	{
		ShowModeFinallyWhithSettlementData();
	}

	private void ShowModeFinallyWhithSettlementData()
	{
		bool flag = GameCtrl.inst.MapInfo.type == MapType.BossChallenge || GameCtrl.inst.MapInfo.isLockUnits;
		if (_isQuitCardGroup)
		{
			ChallengeAgain(GameCtrl.inst.MapInfo);
		}
		else if (_isQuit && !flag && LocalPlayer.inst.model.asyn_strength >= GameCtrl.inst.MapInfo.strength)
		{
			ChallengeAgain(GameCtrl.inst.MapInfo);
		}
		else
		{
			_finallyDialogCtrl = CommonFinallyDialog.Show(transform, _syncData, _mapRecord, (object mapDataObj) =>
			{
				ChallengeAgain((MapData)mapDataObj);
			}, OnClickReturnCallBack);
		}
		if (PlayerGuideCtrl.IsInGuideBattle && _guideLogId.ContainsKey(_mapRecord.MapId))
		{
			NeteaseLog.SendTutorialMessage(_guideLogId.get_Item(_mapRecord.MapId), _guideLogName.get_Item(_mapRecord.MapId), _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide);
		}
	}

	private void OnClickReturnCallBack()
	{
		NeteaseLog.SendPlayerGuideBattleFinishMessage(GameCtrl.inst.MapInfo.id, "step7");
		if (_mask != null)
		{
			HotBehaviour.Destroy(_mask);
			_mask = null;
		}
		if (!string.IsNullOrEmpty(_targetSceneCmd))
		{
			MapData mapInfo = GameCtrl.inst.MapInfo;
			if (mapInfo.type == MapType.Main || mapInfo.type == MapType.Elite || mapInfo.type == MapType.Gainden || mapInfo.type == MapType.GaindenElite || mapInfo.type == MapType.Secret || mapInfo.type == MapType.SecretElite || mapInfo.type == MapType.Activity)
			{
				string param = (int)mapInfo.type + "_" + mapInfo.chapterId + "_" + mapInfo.storyLineID;
				BaseBattleScene.inst.BattleModeCtrl.OnBack(_syncData.result, _targetSceneCmd, param);
			}
			else
			{
				BaseBattleScene.inst.BattleModeCtrl.OnBack(_syncData.result, _targetSceneCmd);
			}
		}
		Debug.Log("AudioResult: " + _finallyDialogCtrl);
		HideDialog();
	}

	private void ChallengeAgain(MapData mapData)
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (LocalPlayer.inst.model.asyn_strength >= mapData.strength)
		{
			Cookie.SetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString());
			CheckEnterCardGroup(mapData);
		}
		else
		{
			StrengthPanelContral item = StrengthPanelContral.GetItem();
			item.Show();
		}
	}

	private void CheckEnterCardGroup(MapData mapData)
	{
		if (mapData.type == MapType.Novice || mapData.type == MapType.Branch)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("typeId", (object)(int)mapData.type);
			dictionary.set_Item("mapId", (object)mapData.id);
			dictionary.set_Item("teamId", (object)1);
			RpcClient.inst.RpcWait("main.logic_chapter.on_battle_Map", dictionary, (object rst) =>
			{
				BaseBattleScene.inst.OnSceneForwarded();
				HideDialog();
			}, (string ex) =>
			{
				AlertManager.ShowMini(ex.ToString());
			});
			return;
		}
		Cookie.SetPrivate("JumpChapter", "true");
		IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(mapData.id);
		if (mapData.type == MapType.BossChallenge)
		{
			WMSceneManager.inst.ReturnScene();
		}
		else if (mapData.type == MapType.MultiRaid || mapData.type == MapType.MultiRaidHard)
		{
			WMSceneManager.inst.Forward(Scenes.MultiRaidScene, (int)mapData.type + "_" + mapData.chapterId + "_" + mapData.storyLineID + "_" + mapData.nodeId + "_" + mapData.id);
			if (MultiRaidSceneCtrl.RaidMapRecordDic.ContainsKey(mapData.id))
			{
				_mapRecord = MultiRaidSceneCtrl.RaidMapRecordDic.get_Item(mapData.id);
			}
			else
			{
				_mapRecord = new MapRecord();
				_mapRecord.TeamId = 1;
				_mapRecord.CardPosInBattle = string.Empty;
				_mapRecord.DicNormalGroups = new Dictionary<int, CardGroupModel>();
				_mapRecord.FinishStar1State = false;
				_mapRecord.FinishStar2State = false;
				_mapRecord.FinishStar3State = false;
			}
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			List<object> value = new List<object>();
			dictionary2.set_Item("cardList", (object)value);
			CardGroupManager.Inst.UpdateNormalGroup(1, dictionary2);
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, (int)mapData.type + "_" + mapData.chapterId + "_" + mapData.storyLineID + "_" + mapData.nodeId + "_" + mapData.id);
		}
		CardGroupV3Ctrl.Show(mapData, _mapRecord, null, isFromMapEditor: false);
	}

	public static void EnterNoCardGroupBattle(MapRecord mapRecord, MapType mapType)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)(int)mapType);
		dictionary.set_Item("mapId", (object)mapRecord.MapId);
		dictionary.set_Item("teamId", (object)1);
		RpcClient.inst.RpcWait("main.logic_chapter.on_battle_Map", dictionary, (object rst) =>
		{
			MapData.wzdServerRecord = mapRecord.wzdGetRecord;
			MapData.starsRecord.Clear();
			MapData.starsRecord.Add(mapRecord.FinishStar1State);
			MapData.starsRecord.Add(mapRecord.FinishStar2State);
			MapData.starsRecord.Add(mapRecord.FinishStar3State);
			bool flag = mapRecord.LastTime == "0";
			Dictionary<string, object> objParam = new Dictionary<string, object>
			{
				["mapId"] = mapRecord.MapId,
				["teamId"] = 1,
				["teamUnitPos"] = string.Empty,
				["isFirst"] = flag,
				["haveWin"] = mapRecord.HaveWin
			};
			WMSceneManager.inst.Forward(Scenes.BattleScene, objParam);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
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

	private void AddCardsData(ref ResFinalData cardsData, List<object> resList)
	{
		if (resList == null)
		{
			return;
		}
		for (int i = 0; i < resList.Count; i++)
		{
			Dictionary<string, object> dictionary = resList.get_Item(i) as Dictionary<string, object>;
			int num = int.Parse(dictionary.get_Item("r_type").ToString());
			if (num == 1 || num == 2)
			{
				int item = int.Parse(dictionary.get_Item("r_id").ToString());
				cardsData.CardIdList.Add(item);
				if (num == 1)
				{
					cardsData.NewCardIdList.Add(item);
				}
			}
		}
	}

	private void RefreshStrength(int strength, int maxStrength)
	{
		if ((object)_finallyDialogCtrl != null)
		{
			_finallyDialogCtrl.RefreshSelfStrength(strength, maxStrength);
		}
	}
}
