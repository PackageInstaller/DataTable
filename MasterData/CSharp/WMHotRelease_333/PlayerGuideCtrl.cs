using System.Collections.Generic;
using UnityEngine;

public class PlayerGuideCtrl
{
	public static bool IsSkipGuide;

	public static bool IsInGuideBattle;

	private static bool HasFinishedGuide;

	private static int _maxStage;

	public static void RefreshGuideStage(int stage)
	{
		if (LocalPlayer.inst.model.guide_stage <= stage)
		{
			LocalPlayer.inst.model.RefreshGuideStage(stage);
		}
	}

	public static void RefreshIsInGuideBattle(bool isInGuideBattle)
	{
		IsInGuideBattle = isInGuideBattle;
	}

	public static void SkipGuide()
	{
		IsSkipGuide = true;
		LocalPlayer.inst.model.RefreshGuideStage(int.MaxValue);
		LocalPlayer.inst.model.new_player_guide_finish = true;
	}

	public void CheckGuideStage(int stage, CallBackVoid cb)
	{
		if (IsSkipGuide)
		{
			return;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(stage + 1, LogicCache.DicBeginnerGuideStoryConfig);
		string text = dicByKey.get_Item("script_id");
		string mapId = dicByKey.get_Item("map_id");
		int newStage = stage + 1;
		int storyType;
		string mapName;
		if (!string.IsNullOrEmpty(mapId))
		{
			IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(mapId);
			int mapType = int.Parse(mapsDicByKey.get_Item("type"));
			int storyLineID = int.Parse(mapsDicByKey.get_Item("storyLineID"));
			mapName = mapsDicByKey.get_Item("mapName");
			storyType = 1;
			if (!string.IsNullOrEmpty(text))
			{
				StoryManager.Inst.ShowStoryDialog("1", text, storyLineID, storyType, mapName, mapId, () =>
				{
					BeginBattle(mapType, mapId, cb);
				});
			}
			else
			{
				BeginBattle(mapType, mapId, cb);
			}
			return;
		}
		storyType = 3;
		mapName = string.Empty;
		StoryManager.Inst.ShowStoryDialog("1", text, 1, storyType, mapName, string.Empty, () =>
		{
			if (LocalPlayer.inst.model.CheckPlayerIsExist())
			{
				RpcClient.inst.RpcWithoutBack("main.logic_chapter.on_update_guide_progress", null);
			}
			else
			{
				Cookie.SetPublic(LocalPlayer.inst.model.userID + "guidestage", newStage.ToString());
			}
			RefreshGuideStage(newStage);
			cb?.Invoke();
		});
	}

	private void BeginBattle(int mapType, string mapId, CallBackVoid cb)
	{
		if (!LocalPlayer.inst.model.CheckPlayerIsExist())
		{
			return;
		}
		if (LogicCache.DicMapInfos.get_Item(mapId).get_Item("mode") == "9999")
		{
			int storyType = 3;
			string empty = string.Empty;
			StoryManager.Inst.ShowStoryDialog("1", LogicCache.DicMapInfos.get_Item(mapId).get_Item("before_battle_story"), 1, storyType, empty, mapId, () =>
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>
				{
					["typeId"] = mapType,
					["chapterId"] = 1,
					["mapId"] = mapId,
					["useNewStarRules"] = 0,
					["stars"] = 3,
					["result"] = 1
				};
				int num = int.Parse(Cookie.GetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString()));
				dictionary2.set_Item("beginTime", (object)num);
				dictionary2.set_Item("use_time", (object)(RpcClient.inst.ServerTime - num));
				RpcClient.inst.RpcWait("main.logic_chapter.on_settle_Map", dictionary2, (object rst) =>
				{
					Dictionary<string, object> dictionary3 = rst as Dictionary<string, object>;
					if (dictionary3.ContainsKey("guide_stage"))
					{
						RefreshGuideStage(int.Parse(dictionary3.get_Item("guide_stage").ToString()));
					}
					if (dictionary3.ContainsKey("resList"))
					{
						ResFinalData data = new ResFinalData
						{
							ResList = (dictionary3.get_Item("resList") as List<object>)
						};
						CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, null, isDrawCard: false);
					}
					if (dictionary3.ContainsKey("mainline_progress"))
					{
						LocalPlayer.inst.model.mainline_progress = dictionary3.get_Item("mainline_progress").ToString();
					}
					cb?.Invoke();
				}, (string ex) =>
				{
					Debug.LogError("MapInfoPanelCtrl.BattleFinish error: " + ex.ToString());
					AlertManager.ShowMini(ex.ToString());
					cb?.Invoke();
				});
			});
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)mapType);
		dictionary.set_Item("mapId", (object)mapId);
		dictionary.set_Item("teamId", (object)1);
		RpcClient.inst.RpcWait("main.logic_chapter.on_battle_Map", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("unlock_dictionary_stage"))
			{
				FeatureUnlockManager.BeforeBattleUnlockGuideDictionary(dictionary2.get_Item("unlock_dictionary_stage"));
			}
			Dictionary<string, object> objParam = new Dictionary<string, object>
			{
				["mapId"] = mapId,
				["teamId"] = 1,
				["teamUnitPos"] = string.Empty,
				["mapType"] = mapType
			};
			WMSceneManager.inst.Forward(Scenes.BattleScene, objParam);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public static bool HasFinished(int stage)
	{
		HasFinishedGuide = stage >= GetMaxStage();
		return HasFinishedGuide;
	}

	public static int GetMaxStage()
	{
		if (_maxStage == 0)
		{
			foreach (int key in LogicCache.DicBeginnerGuideStoryConfig.Keys)
			{
				if (key > _maxStage)
				{
					_maxStage = key;
				}
			}
		}
		return _maxStage;
	}

	public static void Reset()
	{
		IsSkipGuide = false;
		HasFinishedGuide = false;
	}
}
