using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using XLua;

namespace Azur.Gameplay.Rogue;

public static class RogueUtil
{
	public static void ShowRogueInsideAddReward(PageRogueInsideGetItems items)
	{
		if (items.is_SelectFlag == 1)
		{
			UIManager.Open("PageRogueInsideMultipleChoice", items);
		}
		else if (items.is_SelectFlag == 2 || items.is_SelectFlag == 3)
		{
			UIManager.Open("PageRogueInsideEvolution", items);
		}
		else if (UIManager.IsPageShowed("PageRogueInsideObtain"))
		{
			if (UIManager.GetPage("PageRogueInsideObtain") is PageRogueInsideObtain pageRogueInsideObtain)
			{
				pageRogueInsideObtain.SetOptions(items);
				pageRogueInsideObtain.RefreshPage();
			}
		}
		else
		{
			UIManager.Open("PageRogueInsideObtain", items);
		}
	}

	public static void ShowRogueInsideDungeonEnd(SCRogueLikeDungeonEndSync data)
	{
		RogueLikeDungeon rogueLikeDungeon = ClassManager.Get<RogueLikeDungeon>();
		rogueLikeDungeon.OnReset();
		rogueLikeDungeon.m_Dungeon_Type = (int)data.type;
		CampaignStatusType succ = (CampaignStatusType)data.succ;
		ERogueSettleStatus dungeon_Succ = ERogueSettleStatus.None;
		switch (succ)
		{
		case CampaignStatusType.CstWin:
			dungeon_Succ = ERogueSettleStatus.Victory;
			break;
		case CampaignStatusType.CstLose:
		case CampaignStatusType.CstFinishQuit:
			dungeon_Succ = ERogueSettleStatus.Fail;
			break;
		}
		rogueLikeDungeon.m_Dungeon_Succ = (int)dungeon_Succ;
		if (rogueLikeDungeon.m_Dungeon_Type == 1 && (succ == CampaignStatusType.CstWin || succ == CampaignStatusType.CstFinishQuit))
		{
			_ = data.integral;
			rogueLikeDungeon.m_Dungeon_Integral = (int)data.integral;
			rogueLikeDungeon.m_Dungeon_Rewards = data.rewards;
			if (data.carps != null)
			{
				uint[] carps = data.carps;
				foreach (uint item in carps)
				{
					rogueLikeDungeon.m_Dungeon_Carps.Add((int)item);
				}
			}
			if (data.dragons != null)
			{
				uint[] carps = data.dragons;
				foreach (uint item2 in carps)
				{
					rogueLikeDungeon.m_Dungeon_Dragons.Add((int)item2);
				}
			}
			UIManager.Open("PageRogueInsideSettle", rogueLikeDungeon);
		}
		else
		{
			UIManager.Open("PageRogueInsideSingleSettle", rogueLikeDungeon);
		}
	}

	public static void RogueDungeonEndRevive(Action beforeInsideRestart = null, Action<int, object> onInsideRestartRespondReceived = null)
	{
		RogueLikeDungeon rogueLikeDungeon = ClassManager.Get<RogueLikeDungeon>();
		rogueLikeDungeon.OnReset();
		rogueLikeDungeon.m_Dungeon_Type = 0;
		rogueLikeDungeon.m_Dungeon_Succ = 0;
		rogueLikeDungeon.beforeInsideRestart = beforeInsideRestart;
		rogueLikeDungeon.onInsideRestartRespondReceived = onInsideRestartRespondReceived;
		UIManager.Open("PageRogueInsideSingleSettle", rogueLikeDungeon);
	}

	public static TDRogueRoomsubtype GetRoomTypeConfigData(uint roomGuid)
	{
		RogueRoom rogueRoom = AzurWorld.rogueMgr.rogueRuntimeData.roomMapData.get_Item(roomGuid);
		if (rogueRoom == null)
		{
			return default;
		}
		ERogueNodeType roomType = rogueRoom.roomType;
		TDRogueRoomsubtype dataByRoomType = TDRogueRoomsubtypeTable.GetDataByRoomType((int)roomType, rogueRoom.roomSubTypeValue);
		if (dataByRoomType == null)
		{
			MJLog.LogError("[工具][获取房间配置数据失败 roomGuid:{0} roomConfigId: {1}][类型{2}][子类{3}]", roomGuid, rogueRoom.roomId, roomType, rogueRoom.roomSubTypeValue, ELogModule.Rogue);
			return default;
		}
		return dataByRoomType;
	}

	public static TDDungeon GetCurRoomDungeonConfig()
	{
		RogueRoom rogueRoom = AzurWorld.rogueMgr.rogueRuntimeData?.GetCurRogueRoom();
		if (rogueRoom == null)
		{
			return default;
		}
		return TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData((int)rogueRoom.confirmContentId);
	}

	public static void OnOpenRogueReward(uint[] configIds)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaOptions.Set("itemList", luaTable);
		int num = 1;
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		for (int i = 0; i < configIds.Length; i++)
		{
			TDRogueHandbookReward data = TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetData((int)configIds[i]);
			if (!(data != null))
			{
				continue;
			}
			foreach (RewardData reward in DataUtil.ParseRewardConfig(data.reward, needSort: true))
			{
				Protocal.Cs.CommonItem commonItem = list.Find((Protocal.Cs.CommonItem d) => d.itemid == (uint)reward.itemId);
				if (commonItem == null)
				{
					commonItem = new Protocal.Cs.CommonItem();
					commonItem.itemid = (uint)reward.itemId;
					commonItem.itemtype = (uint)reward.itemType;
					commonItem.itemnum = (uint)reward.itemNum;
					list.Add(commonItem);
				}
				else
				{
					commonItem.itemnum += (uint)reward.itemNum;
				}
			}
		}
		DataUtil.ParseRewardConfig(list, needSort: true);
		foreach (Protocal.Cs.CommonItem item in list)
		{
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			luaTable2.Set("itemId", item.itemid);
			luaTable2.Set("itemType", item.itemtype);
			luaTable2.Set("txt_count", item.itemnum.ToString());
			luaTable.Set(num++, luaTable2);
		}
		UIManager.Open("pageReward", luaOptions);
	}

	public static void OpenPageRogueInsideRest(int hpRepairRatio = 2000, int riseRepairRatio = 500)
	{
		PageRogueInsideRestUIOptions pageRogueInsideRestUIOptions = ClassManager.Get<PageRogueInsideRestUIOptions>();
		pageRogueInsideRestUIOptions.hpRepairRatio = hpRepairRatio;
		pageRogueInsideRestUIOptions.riseRepairRatio = riseRepairRatio;
		UIManager.Open("PageRogueInsideRest", pageRogueInsideRestUIOptions);
	}
}
