using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Gameplay.UI.Manager.Reward;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI.Manager.Reward;

public static class RewardManagerLuaBridge
{
	public static bool IsEmptyItemType(int itemType)
	{
		return itemType == 0;
	}

	public static LuaTable ParseItem(int itemType, int itemId)
	{
		LuaTable table = LuaShitManager.GetTable("L_ItemManager");
		if (table == null)
		{
			return null;
		}
		return table.DoFunc<int, int, LuaTable>("parseItem", itemType, itemId);
	}

	public static void MarkTitleReddot(int itemId)
	{
		LuaTable l_ReddotManager = LuaShitManager.L_ReddotManager;
		if (l_ReddotManager == null)
		{
			return;
		}
		try
		{
			string t = l_ReddotManager.Get<LuaTable>("DotDef")?.Get<string>("Title");
			l_ReddotManager.DoAction("markNew", t, itemId);
		}
		catch (Exception arg)
		{
			MJLog.LogError("红点异常{0}", arg);
			throw;
		}
	}

	public static void MarkPetNewReddot(ulong guid)
	{
		LuaTable l_ReddotManager = LuaShitManager.L_ReddotManager;
		if (l_ReddotManager == null)
		{
			return;
		}
		try
		{
			string t = l_ReddotManager.Get<LuaTable>("DotDef")?.Get<string>("PetNew");
			l_ReddotManager.DoAction("markNew", t, guid);
		}
		catch (Exception arg)
		{
			MJLog.LogError("红点异常{0}", arg);
			throw;
		}
	}

	public static (int grade, int gradeRank) GetPetGrade(ulong guid)
	{
		return StoreManager.GetStore<PetStore>()?.GetPetGradeNew(guid) ?? (0, 0);
	}

	public static object GetPetItem(ulong petId)
	{
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		if (l_PetStore == null)
		{
			return null;
		}
		return l_PetStore.DoFunc<ulong, object>("getPetItem", petId);
	}

	public static object GetPetEggItem(ulong guid)
	{
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		if (l_PetStore == null)
		{
			return null;
		}
		return l_PetStore.DoFunc<ulong, object>("getPetEggItem", guid);
	}

	public static bool CheckBattleRewardShown()
	{
		LuaTable l_BattleStore = LuaShitManager.L_BattleStore;
		if (l_BattleStore == null)
		{
			return false;
		}
		return l_BattleStore.DoFunc<bool>("checkRewardShown");
	}

	public static void SetBattleRewardShowMark()
	{
		LuaTable l_BattleStore = LuaShitManager.L_BattleStore;
		if (l_BattleStore != null)
		{
			l_BattleStore.DoAction("setBattleRewardShowMark");
		}
	}

	public static LuaTable GetParseBattleReward(object sType)
	{
		if (sType == null || (sType is string value && string.IsNullOrEmpty(value)))
		{
			LuaTable l_BattleStore = LuaShitManager.L_BattleStore;
			if (l_BattleStore == null)
			{
				return null;
			}
			return l_BattleStore.DoFunc<LuaTable>("getParseBattleReward");
		}
		LuaTable l_BattleStore2 = LuaShitManager.L_BattleStore;
		if (l_BattleStore2 == null)
		{
			return null;
		}
		return l_BattleStore2.DoFunc<object, LuaTable>("getParseBattleReward", sType);
	}

	public static void ShowItemServerRewards(List<Protocal.Cs.CommonItem> data)
	{
		if (data == null)
		{
			return;
		}
		data.Sort((Protocal.Cs.CommonItem a, Protocal.Cs.CommonItem b) => a.itemid.CompareTo(b.itemid));
		foreach (Protocal.Cs.CommonItem datum in data)
		{
			AzurWorld.FlymsgManager.Enqueue("rewardMsg_flyMsg", CellRewardParamOptions.GetRewardParam((int)datum.itemid, (int)datum.itemtype, (int)datum.itemnum));
		}
	}

	public static void ShowItemServerRewardsNotSort(List<Protocal.Cs.CommonItem> data, bool ignoreQueueCheck, InteractType interactType, string name)
	{
		if (data == null)
		{
			return;
		}
		foreach (Protocal.Cs.CommonItem datum in data)
		{
			CellRewardParamOptions rewardParam = CellRewardParamOptions.GetRewardParam((int)datum.itemid, (int)datum.itemtype, (int)datum.itemnum);
			rewardParam.interactSourcetype = interactType.interactSourcetype;
			rewardParam.interactLimitFlag = interactType.interactLimitFlag;
			rewardParam.interactSourceToolType = interactType.interactSourceToolType;
			AzurWorld.FlymsgManager.Enqueue(name, rewardParam);
		}
	}

	public static void ShowPageLeftMiddleReward(List<Protocal.Cs.CommonItem> paramFlyItemList)
	{
		if (paramFlyItemList == null)
		{
			return;
		}
		foreach (Protocal.Cs.CommonItem paramFlyItem in paramFlyItemList)
		{
			AzurWorld.FlymsgManager.Enqueue("pageLeftMiddleReward", paramFlyItem);
		}
	}

	public static bool CommonGetPet(RewardPageParam param, bool forceShow, bool ignoreQueueCheck)
	{
		LuaTable tab = LuaShitManager.PetManager ?? throw new NotImplementedException("LuaShitManager.PetManager");
		LuaTable t = BuildLuaParam(param);
		return tab.DoFunc<LuaTable, bool, object, bool, bool>("commonGetPet", t, forceShow, null, ignoreQueueCheck);
	}

	public static bool TryCompletePetRewardWithoutPage(ulong petGuid, bool forceShow)
	{
		LuaTable petManager = LuaShitManager.PetManager;
		object petItem = GetPetItem(petGuid);
		if (petManager == null || petItem == null)
		{
			return false;
		}
		LuaFunction luaFunction = petManager.Get<LuaFunction>("completePetRewardWithoutPage");
		if (luaFunction == null)
		{
			return false;
		}
		luaFunction.Call(petManager, petItem, forceShow);
		return true;
	}

	public static void OpenPage(string pageName, RewardPageParam param, bool ignoreQueueCheck)
	{
		if (pageName == "pageReward" && param.itemList != null)
		{
			InteractType interactType = param.interactType;
			if (interactType != null && interactType.fromShop)
			{
				AzurWorld.JumpMgr.LockJumpByCommon("rewardManager");
			}
			pageRewardUIOptions pageRewardUIOptions2 = ClassManager.Get<pageRewardUIOptions>();
			pageRewardUIOptions2.itemList = param.itemList;
			pageRewardUIOptions2.title = param.title;
			pageRewardUIOptions2.useStaticBackground = param.useStaticBackground;
			pageRewardUIOptions2.closeCallBack = () =>
			{
				InteractType interactType2 = param.interactType;
				if (interactType2 != null && interactType2.fromShop)
				{
					AzurWorld.JumpMgr.UnlockJumpByCommon("rewardManager");
				}
				param.closeCallback();
			};
			UIManager.Open(pageName, pageRewardUIOptions2, param.openCallback, ignoreQueueCheck);
		}
		else
		{
			LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
			luaUIOptions.table = BuildLuaParam(param);
			UIManager.Open(pageName, luaUIOptions, null, ignoreQueueCheck);
		}
	}

	public static bool ShowFashionObtainPage(int itemType, int itemId, Action onClose = null)
	{
		return AzurWorld.MallMgr?.ShowFashionObtainPage(itemType, itemId, onClose) ?? false;
	}

	public static void EnqueueLeftMiddleReward(string pageName, Protocal.Cs.CommonItem commonItem)
	{
		AzurWorld.FlymsgManager?.Enqueue(pageName, commonItem);
	}

	public static void ClosePage(string pageName)
	{
		UIManager.Close(pageName, null, null, igNoreAnim: true);
	}

	public static void DispatchShowRewardsEnd()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ShowRewardsEnd);
	}

	public static bool IsElementCurrency(int itemId)
	{
		LuaTable l_PlayerStore = LuaShitManager.L_PlayerStore;
		if (l_PlayerStore == null)
		{
			return false;
		}
		return l_PlayerStore.DoFunc<int, bool>("isElementCurrency", itemId);
	}

	public static bool GetShowElementCurrencyLimitFlag(int itemId)
	{
		LuaTable l_PlayerStore = LuaShitManager.L_PlayerStore;
		if (l_PlayerStore == null)
		{
			return false;
		}
		return l_PlayerStore.DoFunc<int, bool>("getShowElementCurrencyLimitFlag", itemId);
	}

	public static int GetCurrencyNum(int itemId)
	{
		LuaTable l_PlayerStore = LuaShitManager.L_PlayerStore;
		if (l_PlayerStore == null)
		{
			return 0;
		}
		return l_PlayerStore.DoFunc<int, int>("getCurrencyNum", itemId);
	}

	public static int GetElementCurrencyMaxNum(int itemId)
	{
		LuaTable l_PlayerStore = LuaShitManager.L_PlayerStore;
		if (l_PlayerStore == null)
		{
			return 0;
		}
		return l_PlayerStore.DoFunc<int, int>("getElementCurrencyMaxNum", itemId);
	}

	public static void SetShowElementCurrencyLimitFlag(int itemId, bool value)
	{
		LuaTable l_PlayerStore = LuaShitManager.L_PlayerStore;
		if (l_PlayerStore != null)
		{
			l_PlayerStore.DoAction("setShowElementCurrencyLimitFlag", itemId, value, LuaCallMode.Self);
		}
	}

	public static SoulEssenceManager.SoulessenceItem GetSoulEssenceItem(ulong guid)
	{
		return AzurWorld.SoulEssenceMgr.getsoulessenceItem((int)guid);
	}

	private static LuaTable BuildLuaParam(RewardPageParam param)
	{
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		LuaTable luaTable = luaEnv.NewTable();
		if (param == null)
		{
			return luaTable;
		}
		if (param.closeCallback != null)
		{
			luaTable.Set("callback", param.closeCallback);
		}
		if (param.onSkipAll != null)
		{
			luaTable.Set("onSkipAll", param.onSkipAll);
		}
		if (param.ignoreQueueCheck)
		{
			luaTable.Set("ignoreQueueCheck", value: true);
		}
		if (param.forceShow)
		{
			luaTable.Set("forceShow", value: true);
		}
		if (param.skipPetCatalogCount)
		{
			luaTable.Set("skipPetCatalogCount", value: true);
		}
		if (!string.IsNullOrEmpty(param.title))
		{
			luaTable.Set("title", param.title);
		}
		if (param.useStaticBackground)
		{
			luaTable.Set("useStaticBackground", value: true);
		}
		if (param.itemList != null)
		{
			LuaTable luaTable2 = luaEnv.NewTable();
			for (int i = 0; i < param.itemList.Count; i++)
			{
				LuaTable luaTable3 = luaEnv.NewTable();
				CellBasicItemParams cellBasicItemParams = param.itemList.get_Item(i);
				luaTable3.Set("itemType", cellBasicItemParams.itemType);
				luaTable3.Set("itemId", cellBasicItemParams.itemId);
				luaTable3.Set("itemNum", cellBasicItemParams.itemNum);
				luaTable3.Set("txt_count", cellBasicItemParams.itemNum.ToString());
				luaTable3.Set("guid", cellBasicItemParams.guid);
				luaTable2.Set(i + 1, luaTable3);
			}
			luaTable.Set("itemList", luaTable2);
		}
		if (param.titleList != null)
		{
			LuaTable luaTable4 = luaEnv.NewTable();
			for (int j = 0; j < param.titleList.Count; j++)
			{
				luaTable4.Set(j + 1, param.titleList.get_Item(j));
			}
			luaTable.Set("titleList", luaTable4);
		}
		if (param.interactType != null)
		{
			luaTable.Set("interactType", param.interactType);
		}
		if (param.pet != null)
		{
			luaTable.Set("pet", param.pet);
		}
		if (param.configId != 0)
		{
			luaTable.Set("configId", param.configId);
		}
		if (param.guid != 0L)
		{
			luaTable.Set("guid", param.guid);
		}
		if (param.itemType != 0)
		{
			luaTable.Set("itemType", param.itemType);
		}
		if (param.itemId != 0)
		{
			luaTable.Set("itemId", param.itemId);
		}
		if (param.id != 0)
		{
			luaTable.Set("id", param.id);
		}
		else if (param.itemList == null && !luaTable.ContainsKey("id") && param.configId != 0)
		{
			luaTable.Set("id", param.configId);
		}
		if (param.isPreview)
		{
			luaTable.Set("isPreview", value: true);
		}
		return luaTable;
	}
}
