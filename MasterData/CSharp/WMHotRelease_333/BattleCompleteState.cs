using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleCompleteState : BattleBaseState
{
	private string _winTip;

	private bool _alreadyDestroyFinish;

	private bool _forceDestroyInThisState;

	private bool _isLockUnits;

	private BattleWinTipCtrl _battleUI;

	private bool _isVectory;

	private SyncFinalDataV2 _data;

	public override void Begin(BattleStateEventParam param)
	{
		BattleTimeScale.inst.BackToOne();
		if (GameCtrl.inst != null)
		{
			GameCtrl.inst.isBattleFinished = true;
		}
		else
		{
			Debug.LogError("Error, 进入完成状态后GameCtrl不存在了???");
		}
		BattleVideoManager.Inst.Recorder.RecordBattleFinish();
		BattleCompleteEventParam completeParam = param as BattleCompleteEventParam;
		bool isVictory = completeParam.IsVictory;
		string storyTableName = completeParam.StoryTableName;
		string winStoryId = completeParam.WinStoryId;
		float delay = completeParam.Delay;
		_winTip = completeParam.WinTip;
		if (completeParam.IsForceDestroy)
		{
			if (completeParam.IsClearClient)
			{
				BeginUnloadBattle();
			}
			else
			{
				BaseBattleScene.inst.StartCoroutine(ForceDestroy(completeParam));
			}
		}
		else
		{
			WMTimer.Delay(completeParam.Delay, () =>
			{
				EndBattle(isVictory, completeParam.IsQuit, storyTableName, winStoryId, completeParam.IsQuitCardGroup);
			});
		}
	}

	public override void End()
	{
	}

	private void EndBattle(bool isVictory, bool isQuit, string storyTableName, string winStoryId, bool isQuitCardGroup)
	{
		BattleEventParam.BattleEndEvtParam.isVictory = isVictory;
		BattleEventSystem.Inst.DispatchEvent(66, BattleEventParam.BattleEndEvtParam);
		_isVectory = isVictory;
		BattleUI.inst.FieldUIAnchor.gameObject.SetActive(value: false);
		_isLockUnits = MapCtrl.inst.mapData.isLockUnits;
		if (_battleUI != null)
		{
			_battleUI.DestorySelf();
			_battleUI = null;
		}
		if (isQuitCardGroup)
		{
			_battleUI = BattleWinTipCtrl.GetWinTip(UIRootCtrl.inst.defaultPanel.transform);
			GameAudioManger.Inst.StopBattleSoundEffect();
			BaseBattleScene.inst.BattleStory.TriggerStoryEvent(33, null, () =>
			{
				ShowUIInfo(isVictory, isQuit, isQuitCardGroup);
			});
			return;
		}
		if (isVictory)
		{
			if (MapCtrl.inst.mapData.useNewStarRules)
			{
				GameCtrl.inst.MapRecord.Star1State = BattleStarManager.Inst.GetStarState(1);
				GameCtrl.inst.MapRecord.Star2State = BattleStarManager.Inst.GetStarState(2);
				GameCtrl.inst.MapRecord.Star3State = BattleStarManager.Inst.GetStarState(3);
			}
			_battleUI = BattleWinTipCtrl.GetWinTip(UIRootCtrl.inst.defaultPanel.transform);
			_battleUI.ShowInfo(isVictory, () =>
			{
				GameAudioManger.Inst.StopBattleSoundEffect();
				if (!_forceDestroyInThisState)
				{
					BaseBattleScene.inst.BattleStory.TriggerStoryEvent(32, null, () =>
					{
						bool flag = false;
						if (LocalPlayer.inst.model.CheckPlayerIsExist())
						{
							flag = bool.Parse(Cookie.GetPrivate("MapHaveWinBattle", "false"));
						}
						if (winStoryId != "-1" && !flag)
						{
							int storyLineID = GameCtrl.inst.MapInfo.storyLineID;
							int storyType = 2;
							string mapName = GameCtrl.inst.MapInfo.mapName;
							string id = GameCtrl.inst.MapInfo.id;
							_battleUI.FadeCtrl.alpha = 0f;
							StoryManager.Inst.ShowStoryDialog(storyTableName, winStoryId, storyLineID, storyType, mapName, id, () =>
							{
								ShowUIInfo(isVictory, isQuit);
							});
						}
						else
						{
							ShowUIInfo(isVictory, isQuit);
						}
					});
				}
			});
			return;
		}
		_battleUI = BattleWinTipCtrl.GetWinTip(UIRootCtrl.inst.defaultPanel.transform);
		_battleUI.ShowInfo(isVictory, () =>
		{
			GameAudioManger.Inst.StopBattleSoundEffect();
			BaseBattleScene.inst.BattleStory.TriggerStoryEvent(33, null, () =>
			{
				ShowUIInfo(isVictory, isQuit);
			});
		});
	}

	private void DestoryWinTip()
	{
		if (_battleUI != null)
		{
			_battleUI.DestorySelf();
			_battleUI = null;
		}
	}

	private void ShowUIInfo(bool isVictory, bool isQuit, bool isQuitCardGroup = false)
	{
		if (_forceDestroyInThisState)
		{
			DestoryWinTip();
			return;
		}
		int result = (isVictory ? 1 : 0);
		SyncFinalDataV2 data = new SyncFinalDataV2();
		data.result = (BattleResult)result;
		data.cardList = GameCtrl.inst.EnterBattleCardList;
		List<int> list = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_isLockUnits)
		{
			for (int i = 0; i < data.cardList.Count; i++)
			{
				CardBaseModel cardBaseModel = data.cardList.get_Item(i);
				if (!list.Contains(cardBaseModel.CardId))
				{
					list.Add(cardBaseModel.CardId);
				}
				if (!dictionary.ContainsKey(cardBaseModel.CardId))
				{
					dictionary.Add(cardBaseModel.CardId, cardBaseModel.SkinId);
				}
			}
		}
		else
		{
			List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList;
			for (int j = 0; j < cardList.Count; j++)
			{
				if (!list.Contains(cardList.get_Item(j)))
				{
					list.Add(cardList.get_Item(j));
				}
				CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardList.get_Item(j));
				if (!dictionary.ContainsKey(cardByCardId.CardId))
				{
					dictionary.Add(cardByCardId.CardId, cardByCardId.SkinId);
				}
			}
		}
		data.mvpCardId = BattleStatisticsCtrl.Inst.GetMVPCardId(list);
		data.mvpCardSkinId = ((!dictionary.ContainsKey(data.mvpCardId)) ? 1 : dictionary.get_Item(data.mvpCardId));
		_battleUI.BG.color = Color.black;
		AsyncOperation asyncOperation = BeginUnloadBattle();
		UIRootCtrl.inst.ShowLoadingMaskWhenUnloading(asyncOperation, () =>
		{
			WMResources.ClearCache(unloadUnusedAssets: true);
			if (!LocalPlayer.inst.model.CheckPlayerIsExist())
			{
				string forwardCmd = BaseBattleScene.inst.mapData.forwardCmd;
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string[] array = LogicCache.DicMapInfos.get_Item(BaseBattleScene.inst.mapData.id).get_Item("first_winReward").Split('-');
				data.firstWinRewardList = new List<object>();
				data.commonRewardList = new List<object>();
				data.threeStarsRewardList = new List<object>();
				if (array.Length == 3)
				{
					dictionary2.Add("r_type", array[0]);
					dictionary2.Add("r_id", array[1]);
					dictionary2.Add("r_num", array[2]);
					dictionary2.Add("remainCount", 0);
					data.firstWinRewardList.Add(dictionary2);
				}
				data.stars = 3;
				FinallyDialogManagerV2.ShowFinallyManager(data, forwardCmd, GameCtrl.inst.MapRecord, _battleUI.gameObject);
				if (BaseBattleScene.inst.mapData.id == "10006")
				{
					Cookie.SetPublic(LocalPlayer.inst.model.userID + "guidestage", "1");
				}
				else if (BaseBattleScene.inst.mapData.id == "10007")
				{
					Cookie.SetPublic(LocalPlayer.inst.model.userID + "guidestage", "2");
				}
			}
			else if (isQuit)
			{
				ShowBattleFinishedUIOnQuit(data, isQuitCardGroup);
				UpdatePlayerMission(isVictory);
			}
			else
			{
				ShowBattleFinishedUI(data, () =>
				{
					UpdatePlayerMission(isVictory);
				});
			}
		});
	}

	private AsyncOperation BeginUnloadBattle()
	{
		WMTimer.DestroyManager();
		BaseBattleScene.inst.cameraCtrl.Clear();
		AsyncOperation asyncOperation = null;
		string scenePath = MapCtrl.inst.mapData.scenePath;
		try
		{
			BaseBattleScene.inst.OnBattleComplete();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
		asyncOperation = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName(scenePath));
		WMResources.ClearCache(unloadUnusedAssets: true);
		_alreadyDestroyFinish = true;
		return asyncOperation;
	}

	private IEnumerator ForceDestroy(BattleCompleteEventParam completeParam)
	{
		string mapId = GameCtrl.inst.MapInfo.id;
		AsyncOperation asyncUnloadBattle = BeginUnloadBattle();
		while (!asyncUnloadBattle.isDone)
		{
			yield return new WaitForEndOfFrame();
		}
		if (!string.IsNullOrEmpty(completeParam.TargetSceneCmd))
		{
			if (Scenes.BattleEditScene == completeParam.TargetSceneCmd)
			{
				WMSceneManager.inst.Forward(Scenes.BattleEditScene, mapId + ",1");
			}
			else
			{
				WMSceneManager.inst.Forward(completeParam.TargetSceneCmd);
			}
		}
	}

	private void UpdatePlayerMission(bool isVictory)
	{
		MapData mapInfo = GameCtrl.inst.MapInfo;
		int type = (int)mapInfo.type;
		int stars = GameCtrl.inst.MapRecord.Stars;
		MissionManager.Inst.OnBattleEnd(mapInfo.id, stars, isVictory, BattleStatisticsCtrl.Inst.GetCharacterDefeatEnemy(), BattleStatisticsCtrl.Inst.GetSixNum(), BattleStatisticsCtrl.Inst.GetEnemyBeDefeated(), BattleStatisticsCtrl.Inst.GetPlayerCorpsNotDefeat(), BattleStatisticsCtrl.Inst.GetPlayerCorpsSufferAttackCount(), BattleStatisticsCtrl.Inst.GetPlayerCorpsUseActiveSkillInfo(), BattleStatisticsCtrl.Inst.GetTriggerExtraMoveInfo(), BattleStatisticsCtrl.Inst.GetDefeatBlockCount(), BattleStatisticsCtrl.Inst.GetTriggerInterveneCount(), BattleStatisticsCtrl.Inst.GetDefeatEnemyCountByCombo(), BattleStatisticsCtrl.Inst.GetMaxDefeatInOneRound(), type, mapInfo.supportCard != null);
		BattleStatisticsCtrl.Inst.Clear();
		if (HotApp.DelayShowHotFix)
		{
			HotApp.ShowForceHotFixAlert();
		}
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType == BattleStateEventType.ForceDestroyBattle)
		{
			if (!_alreadyDestroyFinish)
			{
				_forceDestroyInThisState = true;
				BeginUnloadBattle();
			}
			DestoryWinTip();
		}
	}

	private void ShowBattleFinishedUI(SyncFinalDataV2 data, CallBackVoid onFinishCb)
	{
		_data = data;
		MapData mapData = BaseBattleScene.inst.mapData;
		string targetSceneCmd = mapData.forwardCmd;
		if (GameCtrl.IsTestModel() && Define.EntryTestMap)
		{
			Define.EntryTestMap = false;
			data.stars = 0;
			FinallyDialogManagerV2.ShowFinallyManager(data, targetSceneCmd, GameCtrl.inst.MapRecord, _battleUI.gameObject);
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)(int)GameCtrl.inst.MapInfo.type);
		dictionary.set_Item("chapterId", (object)GameCtrl.inst.MapInfo.chapterId);
		dictionary.set_Item("mapId", (object)GameCtrl.inst.MapInfo.id);
		dictionary.set_Item("result", (object)(int)data.result);
		dictionary.set_Item("battleMode", (object)(int)GameCtrl.inst.MapInfo.battleMode);
		dictionary.set_Item("useNewStarRules", (object)(GameCtrl.inst.MapInfo.useNewStarRules ? 1 : 0));
		List<int> list = new List<int>();
		if (GameCtrl.inst.MapInfo.useNewStarRules)
		{
			if (GameCtrl.inst.MapRecord.Star1State)
			{
				list.Add(0);
			}
			if (GameCtrl.inst.MapRecord.Star2State)
			{
				list.Add(1);
			}
			if (GameCtrl.inst.MapRecord.Star3State)
			{
				list.Add(2);
			}
			dictionary.set_Item("stars", (object)list);
		}
		else
		{
			dictionary.set_Item("stars", (object)GameCtrl.inst.MapRecord.Stars);
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		dictionary2.set_Item("aliveCount", GameCtrl.inst.MapRecord.AliveCount);
		dictionary.set_Item("starsCondition", (object)dictionary2);
		dictionary.set_Item("battleRound", (object)GameCtrl.inst.MapRecord.BattleRound);
		if (!GameCtrl.inst.MapInfo.isLockUnits)
		{
			List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList;
			dictionary.set_Item("cardList", (object)cardList);
			dictionary.set_Item("card_alive", (object)GameCtrl.inst.MapRecord.AliveCardList);
		}
		if (GameCtrl.inst.MapInfo.type == MapType.MultiRaid || GameCtrl.inst.MapInfo.type == MapType.MultiRaidHard)
		{
			int nodeId = GameCtrl.inst.MapInfo.nodeId;
			List<int> cardList2 = CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList;
			if (!MultiRaidSceneCtrl.RaidRecordInfo.ContainsKey(nodeId))
			{
				MultiRaidSceneCtrl.RaidRecordInfo.Add(nodeId, new List<int>());
			}
			MultiRaidSceneCtrl.RaidRecordInfo.get_Item(nodeId).AddRange(CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList);
		}
		int num = int.Parse(Cookie.GetPrivate("battleStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("beginTime", (object)num);
		dictionary.set_Item("mapStartTime", (object)Cookie.GetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("storyStartTime", (object)Cookie.GetPrivate("storyStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("use_time", (object)(RpcClient.inst.ServerTime - num));
		if (mapData.currentGetWZD != null)
		{
			dictionary.set_Item("wzd", (object)mapData.currentGetWZD);
		}
		dictionary.set_Item("useActiveSkill", (object)BattleStatisticsCtrl.Inst.GetPlayerCorpsUseActiveSkillInfo());
		dictionary.set_Item("attackDamage", (object)BattleStatisticsCtrl.Inst.GetAttackDamage());
		dictionary.set_Item("repairDamage", (object)BattleStatisticsCtrl.Inst.GetRepairDamage());
		dictionary.set_Item("getKillCount", (object)BattleStatisticsCtrl.Inst.GetKillCount());
		dictionary.set_Item("sufferDamage", (object)BattleStatisticsCtrl.Inst.GetSufferDamage());
		if (GameCtrl.inst.MapInfo.battleMode == BattleMode.BossChanllgen)
		{
			BossChanllgenModeCtrl bossChanllgenModeCtrl = BaseBattleScene.inst.BattleModeCtrl as BossChanllgenModeCtrl;
			dictionary.set_Item("bossScore", (object)bossChanllgenModeCtrl.NowScore);
			MapData.thisTimeScore = bossChanllgenModeCtrl.NowScore;
		}
		else if (GameCtrl.inst.MapInfo.battleMode == BattleMode.ReShaBoss)
		{
			ReShaBossModeCtrl reShaBossModeCtrl = BaseBattleScene.inst.BattleModeCtrl as ReShaBossModeCtrl;
			dictionary.set_Item("bossScore", (object)reShaBossModeCtrl.NowScore);
			MapData.thisTimeScore = reShaBossModeCtrl.NowScore;
		}
		RpcClient.inst.RpcWait("main.logic_chapter.on_settle_Map", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary3 = rst as Dictionary<string, object>;
			if (dictionary3.ContainsKey("fail"))
			{
				AlertManager.ShowMini(dictionary3.get_Item("fail").ToString());
			}
			if (dictionary3.ContainsKey("guide_stage"))
			{
				PlayerGuideCtrl.RefreshGuideStage(int.Parse(dictionary3.get_Item("guide_stage").ToString()));
			}
			NeteaseLog.SendPlayerGuideBattleFinishMessage(GameCtrl.inst.MapInfo.id, "step1");
			if (dictionary3.ContainsKey("isInGuideBattle"))
			{
				PlayerGuideCtrl.RefreshIsInGuideBattle(bool.Parse(dictionary3.get_Item("isInGuideBattle").ToString()));
			}
			if (dictionary3.ContainsKey("commonResList"))
			{
				data.commonRewardList = dictionary3.get_Item("commonResList") as List<object>;
			}
			if (dictionary3.ContainsKey("firstWinResList"))
			{
				data.firstWinRewardList = dictionary3.get_Item("firstWinResList") as List<object>;
			}
			if (dictionary3.ContainsKey("wzdWinResList"))
			{
				List<object> list2 = dictionary3.get_Item("wzdWinResList") as List<object>;
				if (data.firstWinRewardList == null)
				{
					data.firstWinRewardList = list2;
				}
				else
				{
					data.firstWinRewardList.AddRange(list2);
				}
			}
			if (dictionary3.ContainsKey("threeStarsResList"))
			{
				data.threeStarsRewardList = dictionary3.get_Item("threeStarsResList") as List<object>;
			}
			if (dictionary3.ContainsKey("cardsDataDic"))
			{
				CardManager.Inst.UpdateCardListModel(dictionary3.get_Item("cardsDataDic"));
			}
			if (dictionary3.ContainsKey("unlock_featrue"))
			{
				data.showFeatureType = new List<FeatureType>();
				List<object> list3 = dictionary3.get_Item("unlock_featrue") as List<object>;
				foreach (object item2 in list3)
				{
					FeatureType item = (FeatureType)int.Parse(item2.ToString());
					data.showFeatureType.Add(item);
				}
			}
			if (dictionary3.ContainsKey("mainline_progress"))
			{
				LocalPlayer.inst.model.mainline_progress = dictionary3.get_Item("mainline_progress").ToString();
			}
			if (dictionary3.ContainsKey("extend_progress"))
			{
				LocalPlayer.inst.model.RefreshExtendProgress(dictionary3.get_Item("extend_progress"));
			}
			if (dictionary3.ContainsKey("activity_progress"))
			{
				LocalPlayer.inst.model.RefreshActivityProgress(dictionary3.get_Item("activity_progress"));
			}
			if (dictionary3.ContainsKey("recoverStrength"))
			{
				data.recoverStrength = int.Parse(dictionary3.get_Item("recoverStrength").ToString());
			}
			NeteaseLog.SendPlayerGuideBattleFinishMessage(GameCtrl.inst.MapInfo.id, "step2");
			Dictionary<string, object> dataDic = dictionary3.get_Item("mapData") as Dictionary<string, object>;
			MapRecord mapRecord = new MapRecord(GameCtrl.inst.MapInfo.id, dataDic);
			data.stars = mapRecord.Stars;
			GameCtrl.inst.MapRecord.Stars = mapRecord.Stars;
			MapData.wzdServerRecord.Clear();
			List<object> list4 = dictionary3.get_Item("wzd_record") as List<object>;
			for (int i = 0; i < list4.Count; i++)
			{
				MapData.wzdServerRecord.Add(int.Parse(list4.get_Item(i).ToString()));
			}
			MapData.starsRecord.Clear();
			MapData.starsRecord.Add(mapRecord.FinishStar1State);
			MapData.starsRecord.Add(mapRecord.FinishStar2State);
			MapData.starsRecord.Add(mapRecord.FinishStar3State);
			List<string> list5 = new List<string>();
			if (dictionary3.ContainsKey("unLockMaps"))
			{
				List<object> list6 = dictionary3.get_Item("unLockMaps") as List<object>;
				foreach (object item3 in list6)
				{
					list5.Add(item3.ToString());
					IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(item3.ToString());
					int num2 = int.Parse(mapsDicByKey.get_Item("type"));
					if (num2 == 6 || num2 == 1)
					{
						num2 = 1;
					}
					else if (num2 == 9 || num2 == 4)
					{
						num2 = 4;
					}
					else if (num2 == 15 || num2 == 14)
					{
						num2 = 14;
					}
					else if (num2 == 8)
					{
						continue;
					}
					Cookie.SetPrivate("LastBattle" + num2 + "_" + mapsDicByKey.get_Item("chapterId") + "_" + mapsDicByKey.get_Item("storyLineID"), mapsDicByKey.get_Item("type") + "_" + mapsDicByKey.get_Item("chapterId") + "_" + mapsDicByKey.get_Item("storyLineID") + "_" + mapsDicByKey.get_Item("nodeid") + "_" + mapsDicByKey.get_Item("id"));
					if (num2 == 1 && mapsDicByKey.get_Item("id") == "020101")
					{
						Cookie.SetPrivate("NeedShowEliteTips", mapsDicByKey.get_Item("type") + "_" + mapsDicByKey.get_Item("chapterId") + "_" + mapsDicByKey.get_Item("storyLineID") + "_" + mapsDicByKey.get_Item("nodeid") + "_" + mapsDicByKey.get_Item("id"));
					}
				}
			}
			if (dictionary3.ContainsKey("unLockEliteMaps"))
			{
				List<object> list7 = dictionary3.get_Item("unLockEliteMaps") as List<object>;
				string text = list7.get_Item(0).ToString();
				IReadOnlyDictionary<string, string> mapsDicByKey2 = LogicCache.GetMapsDicByKey(text.ToString());
				string text2 = string.Empty;
				if (list5.Count > 0)
				{
					foreach (string item4 in list5)
					{
						IReadOnlyDictionary<string, string> mapsDicByKey3 = LogicCache.GetMapsDicByKey(item4);
						if (!(mapsDicByKey3.get_Item("chapterId") != mapsDicByKey2.get_Item("chapterId")))
						{
							text2 = mapsDicByKey3.get_Item("type") + "_" + mapsDicByKey3.get_Item("chapterId") + "_" + mapsDicByKey3.get_Item("storyLineID") + "_" + mapsDicByKey3.get_Item("nodeid") + "_" + mapsDicByKey3.get_Item("id");
						}
					}
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = mapsDicByKey2.get_Item("type") + "_" + mapsDicByKey2.get_Item("chapterId") + "_" + mapsDicByKey2.get_Item("storyLineID") + "_" + mapsDicByKey2.get_Item("nodeid") + "_" + mapsDicByKey2.get_Item("id");
					int num3 = int.Parse(mapsDicByKey2.get_Item("type"));
					switch (num3)
					{
					case 1:
					case 6:
						num3 = 1;
						break;
					case 4:
					case 9:
						num3 = 4;
						break;
					case 14:
					case 15:
						num3 = 14;
						break;
					}
					Cookie.SetPrivate("LastBattle" + num3 + "_" + mapsDicByKey2.get_Item("chapterId") + "_" + mapsDicByKey2.get_Item("storyLineID"), text2);
				}
				Cookie.SetPrivate("NeedShowEliteTips", text2);
			}
			NeteaseLog.SendPlayerGuideBattleFinishMessage(GameCtrl.inst.MapInfo.id, "step3");
			onFinishCb?.Invoke();
			CheckSDKEventUpload();
			NeteaseLog.SendPlayerGuideBattleFinishMessage(GameCtrl.inst.MapInfo.id, "step4");
			FinallyDialogManagerV2.ShowFinallyManager(data, targetSceneCmd, mapRecord, _battleUI.gameObject);
		}, (string ex) =>
		{
			AlertManager.ShowModalWithOnlyOk(WMClientLanguage.GetString("Key378"), () =>
			{
				if (!string.IsNullOrEmpty(targetSceneCmd))
				{
					BaseBattleScene.inst.BattleModeCtrl.OnBack(data.result, targetSceneCmd);
				}
				else
				{
					BaseBattleScene.inst.BattleModeCtrl.OnBack(data.result, "0");
				}
			}, string.Empty);
			DestoryWinTip();
			Debug.LogError("BattleCompleteState.ShowBattleFinishedUI error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void ShowBattleFinishedUIOnQuit(SyncFinalDataV2 data, bool isQuitCardGroup = false)
	{
		_data = data;
		string targetSceneCmd = BaseBattleScene.inst.mapData.forwardCmd;
		if (GameCtrl.IsTestModel() && Define.EntryTestMap)
		{
			Define.EntryTestMap = false;
			data.stars = 0;
			FinallyDialogManagerV2.ShowFinallyManager(data, targetSceneCmd, GameCtrl.inst.MapRecord, _battleUI.gameObject);
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)(int)GameCtrl.inst.MapInfo.type);
		dictionary.set_Item("chapterId", (object)GameCtrl.inst.MapInfo.chapterId);
		dictionary.set_Item("mapId", (object)GameCtrl.inst.MapInfo.id);
		if (!GameCtrl.inst.MapInfo.isLockUnits)
		{
			List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList;
			dictionary.set_Item("cardList", (object)cardList);
		}
		int num = int.Parse(Cookie.GetPrivate("battleStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("beginTime", (object)num);
		dictionary.set_Item("mapStartTime", (object)Cookie.GetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("storyStartTime", (object)Cookie.GetPrivate("storyStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("use_time", (object)(RpcClient.inst.ServerTime - num));
		dictionary.set_Item("useActiveSkill", (object)BattleStatisticsCtrl.Inst.GetPlayerCorpsUseActiveSkillInfo());
		dictionary.set_Item("attackDamage", (object)BattleStatisticsCtrl.Inst.GetAttackDamage());
		dictionary.set_Item("repairDamage", (object)BattleStatisticsCtrl.Inst.GetRepairDamage());
		dictionary.set_Item("getKillCount", (object)BattleStatisticsCtrl.Inst.GetKillCount());
		dictionary.set_Item("sufferDamage", (object)BattleStatisticsCtrl.Inst.GetSufferDamage());
		RpcClient.inst.RpcWait("main.logic_chapter.on_battle_quit", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("fail"))
			{
				AlertManager.ShowMini(dictionary2.get_Item("fail").ToString());
			}
			Dictionary<string, object> dataDic = dictionary2.get_Item("mapData") as Dictionary<string, object>;
			MapRecord mapRecord = new MapRecord(GameCtrl.inst.MapInfo.id, dataDic);
			data.stars = mapRecord.Stars;
			if (dictionary2.ContainsKey("recoverStrenth"))
			{
				data.recoverStrength = int.Parse(dictionary2.get_Item("recoverStrenth").ToString());
			}
			FinallyDialogManagerV2.ShowFinallyManager(data, targetSceneCmd, mapRecord, _battleUI.gameObject, isQuit: true, isQuitCardGroup);
		}, (string ex) =>
		{
			DestoryWinTip();
			AlertManager.ShowModal(WMClientLanguage.GetString("Key378"), () =>
			{
				ShowBattleFinishedUIOnQuit(_data, isQuitCardGroup);
			}, () =>
			{
				if (!string.IsNullOrEmpty(targetSceneCmd))
				{
					BaseBattleScene.inst.BattleModeCtrl.OnBack(data.result, targetSceneCmd);
				}
				else
				{
					BaseBattleScene.inst.BattleModeCtrl.OnBack(data.result, "0");
				}
			}, string.Empty, string.Empty);
			Debug.LogError("BattleCompleteState.ShowBattleFinishedUIOnQuit error" + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void CheckSDKEventUpload()
	{
		if (GameCtrl.inst.MapInfo.type == MapType.Novice)
		{
			if (GameCtrl.inst.MapInfo.chapterId == "1" && !bool.Parse(Cookie.GetPrivate("basic_training_complete", "false")))
			{
				Cookie.SetPrivate("basic_training_complete", "true");
			}
			else if (GameCtrl.inst.MapInfo.chapterId == "2" && !bool.Parse(Cookie.GetPrivate("army_training_complete", "false")))
			{
				Cookie.SetPrivate("army_training_complete", "true");
			}
			else if (GameCtrl.inst.MapInfo.chapterId == "3" && !bool.Parse(Cookie.GetPrivate("airforce_training_complete", "false")))
			{
				Cookie.SetPrivate("airforce_training_complete", "true");
			}
		}
		else if (GameCtrl.inst.MapInfo.type == MapType.Main && GameCtrl.inst.MapInfo.chapterId == "1")
		{
			if (!bool.Parse(Cookie.GetPrivate("chapter_prologue", "false")))
			{
				Cookie.SetPrivate("chapter_prologue", "true");
			}
		}
		else if (GameCtrl.inst.MapInfo.type == MapType.Main)
		{
			if (!bool.Parse(Cookie.GetPrivate("chapter_normal", "false")))
			{
				Cookie.SetPrivate("chapter_normal", "true");
			}
		}
		else if (GameCtrl.inst.MapInfo.type == MapType.Elite)
		{
			if (!bool.Parse(Cookie.GetPrivate("chapter_elite", "false")))
			{
				Cookie.SetPrivate("chapter_elite", "true");
			}
		}
		else if (GameCtrl.inst.MapInfo.type == MapType.Gainden && !bool.Parse(Cookie.GetPrivate("chapter_sidestory", "false")))
		{
			Cookie.SetPrivate("chapter_sidestory", "true");
		}
	}
}
