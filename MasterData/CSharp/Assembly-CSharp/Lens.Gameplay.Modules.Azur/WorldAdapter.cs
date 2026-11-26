using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Map;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.Azur;

public class WorldAdapter
{
	public const string BATTLE_ENTER_MAP_ID = "大世界_场景白盒_设置场景ID_MapId";

	public const string LEVEL_ENTER_MAP_ID = "大世界_场景白盒_设置关卡ID_MapId";

	public const string KIBO_DUEL_ENTER_MAP_ID = "大世界_场景白盒_设置奇波对战模拟器场景ID_MapId";

	private static LuaTable m_luaMediator;

	private static LuaFunction m_checkConditionIsComplete;

	private static LuaFunction m_getConditionTipDesc;

	private static LuaFunction m_CheckCollectionToolTrigger;

	private static LuaFunction m_CheckCollectionToolBtnShow;

	private static LuaFunction m_NotifyPlayerCollectAction;

	private static LuaFunction m_setTransferPosId;

	private static LuaFunction m_showRewards;

	private static LuaFunction m_showFullPageReward;

	private static LuaFunction m_ShowCommonRewards;

	private static LuaFunction m_ShowCommonRewardsWithShowType;

	private static LuaFunction m_setCSHomeBuildInteract;

	private static LuaFunction m_setProductInfoFromLua;

	private static LuaFunction m_canBuildUpgrade;

	private static LuaFunction m_onExitGame;

	private static LuaFunction m_doOneRewardDropEnd;

	private static LuaFunction m_sendSyncHeroServerDataList;

	private static LuaFunction m_sendSyncHeroCharData;

	private static LuaFunction m_heroMarkNew;

	private static LuaFunction m_heroLevelUp;

	private static LuaFunction m_heroFavorLevelUp;

	private static LuaFunction m_IsGuideComplete;

	private static LuaFunction m_IsLocalGuideComplete;

	private static LuaFunction m_SetStoryProxy;

	private static LuaFunction m_PlayerUnitLua;

	private static LuaFunction m_showFavorabilityMsg;

	private static LuaFunction m_isFirstGetPet;

	private static LuaFunction m_isFirstGetPetByPetId;

	private static LuaFunction m_createInterimBattleData;

	private static LuaFunction m_getWorldNowLevelByMapId;

	public static void SetLuaMediator(LuaTable mediator)
	{
		m_luaMediator = mediator;
		m_onExitGame = m_luaMediator.Get<LuaFunction>("onExitGame");
		m_CheckCollectionToolTrigger = m_luaMediator.Get<LuaFunction>("checkCollectionToolTrigger");
		m_CheckCollectionToolBtnShow = m_luaMediator.Get<LuaFunction>("checkCollectionToolBtnShow");
		m_NotifyPlayerCollectAction = m_luaMediator.Get<LuaFunction>("notifyPlayerCollectAction");
		m_setTransferPosId = m_luaMediator.Get<LuaFunction>("setTransferPosId");
		m_showRewards = m_luaMediator.Get<LuaFunction>("showRewards");
		m_ShowCommonRewards = m_luaMediator.Get<LuaFunction>("showCommonRewards");
		m_ShowCommonRewardsWithShowType = m_luaMediator.Get<LuaFunction>("showCommonRewardsWithShowType");
		m_showFullPageReward = m_luaMediator.Get<LuaFunction>("showFullPageReward");
		m_setCSHomeBuildInteract = m_luaMediator.Get<LuaFunction>("setCSHomeBuildInteract");
		m_setProductInfoFromLua = m_luaMediator.Get<LuaFunction>("setProductInfoFromLua");
		m_canBuildUpgrade = m_luaMediator.Get<LuaFunction>("canBuildUpgrade");
		m_doOneRewardDropEnd = m_luaMediator.Get<LuaFunction>("doOneRewardDropEnd");
		m_sendSyncHeroServerDataList = m_luaMediator.Get<LuaFunction>("sendSyncHeroServerDataList");
		m_sendSyncHeroCharData = m_luaMediator.Get<LuaFunction>("sendSyncHeroCharData");
		m_heroMarkNew = m_luaMediator.Get<LuaFunction>("heroMarkNew");
		m_heroLevelUp = m_luaMediator.Get<LuaFunction>("heroLevelUp");
		m_heroFavorLevelUp = m_luaMediator.Get<LuaFunction>("heroFavorLevelUp");
		m_IsGuideComplete = m_luaMediator.Get<LuaFunction>("getIsGuideComplete");
		m_IsLocalGuideComplete = m_luaMediator.Get<LuaFunction>("getIsLocalGuideComplete");
		m_SetStoryProxy = m_luaMediator.Get<LuaFunction>("setStoryProxy");
		m_PlayerUnitLua = m_luaMediator.Get<LuaFunction>("playerUnitLua");
		m_showFavorabilityMsg = m_luaMediator.Get<LuaFunction>("showFavorabilityMsg");
		m_isFirstGetPet = m_luaMediator.Get<LuaFunction>("isFirstGetPet");
		m_isFirstGetPetByPetId = m_luaMediator.Get<LuaFunction>("isFirstGetPetByPetId");
		SetTaskAdapter();
		InitWorldMapTpl();
		InitStory();
	}

	public static void StartStorySimulate()
	{
		m_SetStoryProxy.Action();
	}

	public static void ExitGame()
	{
		m_onExitGame.Action();
	}

	public static void OpenPageBigMap(int worldGuid, WorldConst.EPagBigMapOpenMode mode)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldmap data = TDWorldmapTable.GetData(worldGuid, curWorldId);
		if (data == null)
		{
			return;
		}
		int filterMark = data.filterMark;
		if (filterMark != 0)
		{
			TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMark);
			if (!(data2 == null))
			{
				PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
				pageBigMapOptions.unlockParam = data2.param.ToString();
				pageBigMapOptions.openModule = mode;
				UIManager.Open<PageBigMap>(pageBigMapOptions);
			}
		}
	}

	public static bool CheckCanInteract(int interactId)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactId);
		if (data != null)
		{
			int count = data.interactCond.Count;
			for (int i = 0; i < count; i++)
			{
				List<int> list = data.interactCond.get_Item(i);
				if (list == null || list.Count < 2)
				{
					continue;
				}
				int num = list.get_Item(0);
				int id = list.get_Item(1);
				if (num == 12042)
				{
					if (!GetSystemUnlock(id))
					{
						return GetCanShowButton(id);
					}
					return true;
				}
			}
		}
		return true;
	}

	public static bool CheckCanShowBtn(int interactId, out bool showLock)
	{
		showLock = false;
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactId);
		if (data != null)
		{
			int count = data.interactCond.Count;
			for (int i = 0; i < count; i++)
			{
				List<int> list = data.interactCond.get_Item(i);
				if (list == null || list.Count < 2)
				{
					continue;
				}
				int num = list.get_Item(0);
				int num2 = list.get_Item(1);
				if (num == 12042)
				{
					if (StoreManager.GetStore<SystemUnlockStore>().IsUnlockedButGmBanned(num2))
					{
						return true;
					}
					if (!GetSystemUnlock(num2))
					{
						showLock = GetCanShowButton(num2);
						return showLock;
					}
					return true;
				}
			}
		}
		return true;
	}

	public static void CheckCollectionToolTrigger(bool isIn, int toolTypeId)
	{
		m_CheckCollectionToolTrigger.Action(isIn, toolTypeId);
		EventAdapter<ECollectionToolStoreEvent>.instance.Dispatch(ECollectionToolStoreEvent.TriggerCollect, VarList.Get() < isIn < toolTypeId);
	}

	public static void checkCollectionToolBtnShow(bool isIn, int toolTypeId)
	{
		m_CheckCollectionToolBtnShow.Action(isIn, toolTypeId);
		EventAdapter<ECollectionToolStoreEvent>.instance.Dispatch(ECollectionToolStoreEvent.CollectTriggerBtnChange, VarList.Get() < isIn < toolTypeId);
	}

	public static void NotifyPlayerCollectAction(bool isCollecting, int toolTypeId)
	{
		m_NotifyPlayerCollectAction.Action(isCollecting);
		EventAdapter<ECollectionToolStoreEvent>.instance.Dispatch(ECollectionToolStoreEvent.CollectStatusChange, VarList.Get() < isCollecting < toolTypeId);
	}

	public static void ShowBlackMask(float coveredTime, bool fadeIn = false, bool fadeOut = false, bool completeClose = true, bool pauseTime = true)
	{
		GameUtil.OpenMask(coveredTime, fadeIn, fadeOut, completeClose, notInputLock: false, !pauseTime);
	}

	public static void ShowBlackMaskPro(float fadeInTime, float stayTime, float fadeOutTime, bool forbidInput = true, bool pauseTime = true)
	{
		GameUtil.OpenMask(fadeInTime, fadeIn: true, fadeOut: false, completeClose: false, !forbidInput, !pauseTime);
		TimerMgr.instance.Once((float delta) =>
		{
			GameUtil.OpenMask(fadeOutTime, fadeIn: false, fadeOut: true, completeClose: true, !forbidInput, !pauseTime);
		}, fadeInTime + stayTime);
	}

	public static void ShowUILoading()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("mode", "saveFormation");
		UIManager.Open("loading", luaOptions);
	}

	public static bool GetSystemUnlock(int _id)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(_id);
	}

	public static bool GetCanShowButton(int _id)
	{
		TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(_id);
		if (null == data)
		{
			return true;
		}
		return data.buttonShow == 1;
	}

	public static bool CheckConditionIsComplete(string conditionString, bool isGroup)
	{
		if (string.IsNullOrEmpty(conditionString))
		{
			return true;
		}
		if (!isGroup)
		{
			return AzurWorld.ConditionMgr.CheckCond(AzurWorld.ConditionMgr.ParseConditionStr(conditionString));
		}
		return AzurWorld.ConditionMgr.CheckCond(AzurWorld.ConditionMgr.ParseConditionStrGroup(conditionString));
	}

	public static string GetConditionTipDesc(string conditionString, bool isGroup)
	{
		if (isGroup)
		{
			List<List<int>> list = AzurWorld.ConditionMgr.ParseConditionStrGroup(conditionString);
			List<string> list2 = new List<string>(2);
			for (int i = 0; i < list.Count; i++)
			{
				int condId = AzurWorld.ConditionMgr.CreateCond(list.get_Item(i), null);
				list2.Add(AzurWorld.ConditionMgr.GetCond(condId).ShowMsg());
			}
			if (list2.Count == 1)
			{
				return StringTool.Format(TDWordsTable.GetValue("notice_common_tip_txt_02"), list2.get_Item(0));
			}
			if (list2.Count == 2)
			{
				return StringTool.Format(TDWordsTable.GetValue("notice_common_double_condition_tip_02"), list2.get_Item(0), list2.get_Item(1));
			}
			MJLog.LogError("获取condition desc参数长度错误，仅支持1个和2两个condition，当前condition数量为{0}个", list2.Count);
			return string.Empty;
		}
		List<int> cond = AzurWorld.ConditionMgr.ParseConditionStr(conditionString);
		int condId2 = AzurWorld.ConditionMgr.CreateCond(cond, null);
		return AzurWorld.ConditionMgr.GetCond(condId2).ShowMsg();
	}

	public static void ShowItemRepairUI(int repairId, string title, string content, Action confirmCallback, Action cancelCallback)
	{
		TDCommonWorldRepair data = TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>.GetData(repairId);
		if (data == null)
		{
			return;
		}
		string cost = data.cost;
		List<RewardData> reward = DataUtil.ParseRewardConfig(cost);
		List<CellIconBag.CellIconBagParams> list = new List<CellIconBag.CellIconBagParams>();
		for (int i = 0; i < reward.Count; i++)
		{
			RewardData rewardData = reward.get_Item(i);
			int itemNum = AzurWorld.ItemMgr.GetItemNum(rewardData.itemType, rewardData.itemId);
			string colorKey = ((itemNum < rewardData.itemNum) ? "#ff7e6d" : "#ffffff");
			list.Add(new CellIconBag.CellIconBagParams
			{
				itemType = rewardData.itemType,
				itemId = rewardData.itemId,
				itemNumTxt = StringTool.Format("{0}/{1}", GameUtil.FillColor(itemNum.ToString(), colorKey), rewardData.itemNum)
			});
		}
		title = (string.IsNullOrEmpty(title) ? "ui_world_repair_title" : title);
		content = (string.IsNullOrEmpty(content) ? "ui_world_repair_desc" : content);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue(title);
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(content);
		pageCommonTipParams.itemList = list;
		pageCommonTipParams.confirmCallback = () =>
		{
			if (DataUtil.IsItemsEnough(reward))
			{
				confirmCallback?.Invoke();
			}
			else
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_common_notEnoughMaterial"));
			}
		};
		pageCommonTipParams.cancelCallback = cancelCallback;
		pageCommonTipParams.refreshItemNumFromBag = true;
		pageCommonTipParams.onItemNumRefresh = (List<CellIconBag.CellIconBagParams> paramsList) =>
		{
			for (int j = 0; j < paramsList.Count && j < reward.Count; j++)
			{
				CellIconBag.CellIconBagParams cellIconBagParams = paramsList.get_Item(j);
				RewardData rewardData2 = reward.get_Item(j);
				if (cellIconBagParams.itemType == rewardData2.itemType && cellIconBagParams.itemId == rewardData2.itemId)
				{
					int itemNum2 = reward.get_Item(j).itemNum;
					int itemNum3 = AzurWorld.ItemMgr.GetItemNum(rewardData2.itemType, rewardData2.itemId);
					string colorKey2 = ((itemNum3 < itemNum2) ? "#ff7e6d" : "#ffffff");
					cellIconBagParams.itemNumTxt = StringTool.Format("{0}/{1}", GameUtil.FillColor(itemNum3.ToString(), colorKey2), itemNum2);
				}
			}
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public static void ShowItemPlayableUI(List<List<int>> rewards, string title, string content, Action confirmCallback, Action cancelCallback)
	{
		List<CellIconBag.CellIconBagParams> list = new List<CellIconBag.CellIconBagParams>();
		for (int i = 0; i < rewards.Count; i++)
		{
			List<int> list2 = rewards.get_Item(i);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(list2.get_Item(1));
			string itemNumTxt = StringTool.Format("{0}/{1}", GameUtil.FillColor(itemNumByItemId.ToString(), (itemNumByItemId < list2.get_Item(2)) ? "#ff7e6d" : "#ffffff"), list2.get_Item(2));
			list.Add(new CellIconBag.CellIconBagParams
			{
				itemType = list2.get_Item(0),
				itemId = list2.get_Item(1),
				itemNumTxt = itemNumTxt
			});
		}
		title = (string.IsNullOrEmpty(title) ? "notice_modulePetList_03" : title);
		content = (string.IsNullOrEmpty(content) ? "notice_spend_material" : content);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue(title);
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(content);
		pageCommonTipParams.itemList = list;
		pageCommonTipParams.confirmCallback = () =>
		{
			if (DataUtil.IsItemsEnoughByList(rewards))
			{
				confirmCallback?.Invoke();
			}
			else
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_common_notEnoughMaterial"));
			}
		};
		pageCommonTipParams.cancelCallback = cancelCallback;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public static bool GetIsDetectSkillOn()
	{
		return GameUtil.GetIsDetectSkillOn();
	}

	public static bool GetPlayerIsUnbelievable()
	{
		return false;
	}

	public static List<Vector3> GetBattleStaticPosList()
	{
		return GameUtil.GetBattleStaticPosList();
	}

	public static string GetGameTblData(string key, string vDefault = "")
	{
		return GameUtil.GetGameTblData(key, vDefault);
	}

	public static void setTransferPosId(int posId, Action callback)
	{
		m_setTransferPosId.Action(posId, callback);
	}

	public static void setTransferPosId(int posId, int transferShowType, Action callback)
	{
		m_setTransferPosId.Action(posId, transferShowType, callback);
	}

	public static void showRewards(List<WorldRewardData> dataList, bool isFly = false, string title = null, uint srcId = 0u)
	{
		m_showRewards.Action(dataList, isFly, title, srcId);
	}

	public static void ShowCommonRewards(List<WorldRewardData> dataList, int srcId, string title = null)
	{
		m_ShowCommonRewards.Action(dataList, srcId, title);
	}

	public static void ShowCommonRewardsWithShowType(List<WorldRewardData> dataList, int showType, string title = null, bool needCombine = false, bool showPetEggAsNormalReward = false)
	{
		m_ShowCommonRewardsWithShowType.Action(dataList, showType, title, needCombine, showPetEggAsNormalReward);
	}

	public static void playPetCaptureFailedSound(int petId)
	{
		TimerMgr.instance.Once((float delta) =>
		{
			AzurWorld.petMgr.PlayPetVoiceSound(petId, "CaptureFail");
		}, 0.5f);
	}

	public static void StartKiboDuelCountDown()
	{
		if (UIManager.GetPage("pagePetDuel") is LuaPage { scriptObject: { } scriptObject })
		{
			scriptObject.DoAction("startOpenCountDown");
		}
	}

	public static void HideKiboDuelPage()
	{
		if (UIManager.GetPage("pagePetDuel") is LuaPage { scriptObject: { } scriptObject })
		{
			scriptObject.DoAction("hideBoard");
		}
	}

	public static bool GetIsGuidComplete(int guide, bool isCheckOne)
	{
		return m_IsGuideComplete.Func<int, bool, bool>(guide, isCheckOne);
	}

	public static bool GetIsLocalGuidComplete(int guide)
	{
		return m_IsLocalGuideComplete.Func<int, bool>(guide);
	}

	public static void OpenBlackCutLoading(Action callback)
	{
		ShowUILoading();
		callback?.Invoke();
		TimerMgr.instance.Once((float delta) =>
		{
			UIManager.Close("loading");
		}, 0.5f);
	}

	public static void ShowFavorabilityMsg(int roleId, int favorability)
	{
		m_showFavorabilityMsg.Action(roleId, favorability);
	}

	public static void ShowFullPageReward(List<Protocal.Cs.CommonItem> dataList, Action closeCallback, string title)
	{
		m_showFullPageReward.Action(dataList, closeCallback, title);
	}

	public static bool IsFirstGetPet(ulong petId)
	{
		return m_isFirstGetPet.Func<ulong, bool>(petId);
	}

	public static bool IsFirstGetPetByPetId(int petId)
	{
		if (m_isFirstGetPetByPetId != null)
		{
			return m_isFirstGetPetByPetId.Func<int, bool>(petId);
		}
		return false;
	}

	public static void SetHomeBuildInteract(uint guid, bool isPet = false, bool forceRefresh = false)
	{
		m_setCSHomeBuildInteract.Action(guid, isPet, forceRefresh);
	}

	public static void SetProductInfoFromLua(uint buildGuid, uint productGuid)
	{
		m_setProductInfoFromLua.Action(buildGuid, productGuid);
	}

	public static bool CanBuildUpgrade(uint buildingId)
	{
		return m_canBuildUpgrade.Func<uint, bool>(buildingId);
	}

	public static void ShowRewardMsg(int itemType, int itemId, int itemNum)
	{
		AzurWorld.FlymsgManager.Enqueue("rewardMsg_flyMsg", CellRewardParamOptions.GetRewardParam(itemId, itemType, itemNum));
	}

	public static void ShowGetEgg(int itemId)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("configId", itemId);
		UIManager.Open("pageGetPetEgg", luaOptions);
	}

	public static void ShowFlyMsgChangeClear(string content)
	{
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", content, isChangeSceneClear: true);
	}

	public static void ShowFlyMsg(string msgStrOrKey, bool isWordsKey = false, string param1 = null, float showTime = 1f)
	{
		if (AzurWorld.Instance.inGame)
		{
			string str = msgStrOrKey;
			if (isWordsKey)
			{
				string value = TDWordsTable.GetValue(msgStrOrKey);
				str = ((string.IsNullOrEmpty(param1) || value.IndexOf("%s", StringComparison.Ordinal) <= 0) ? value : StringTool.Format(value.Replace("%s", "{0}"), param1));
			}
			FlymsgNormalParam flymsgNormalParam = ClassManager.Get<FlymsgNormalParam>();
			flymsgNormalParam.duration = showTime;
			flymsgNormalParam.str = str;
			AzurWorld.FlymsgManager?.Enqueue("normalMsg_flyMsg", flymsgNormalParam);
		}
	}

	public static void DoOneRewardDropEnd(ulong guid, int itemId, int itemNnum, int itemType, int sourcetype, int sourceToolType, int src)
	{
		m_doOneRewardDropEnd.Action(guid, itemId, itemNnum, itemType, sourcetype, sourceToolType, src);
	}

	public static bool CheckObjDiscovered(int mapId, int objectId)
	{
		return StoreManager.GetStore<MapStore>()?.checkObjDiscovered((uint)mapId, (uint)objectId) ?? false;
	}

	public static void ShowPetFavorLevelUpMsg(ulong petGuid)
	{
		FlymsgPetFavorLevelUp.PetFavorLevelUpMsg petFavorLevelUpMsg = new FlymsgPetFavorLevelUp.PetFavorLevelUpMsg();
		petFavorLevelUpMsg.petGuid = petGuid;
		petFavorLevelUpMsg.isLeft = false;
		AzurWorld.FlymsgManager.Enqueue("petFavorLevelUpMsg_flyMsg", petFavorLevelUpMsg);
	}

	public static void SyncPetAttr(int petEntityId)
	{
		if (StoreManager.GetStore<PetStore>() == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, Lens.Gameplay.UI.PetData> item in StoreManager.GetStore<PetStore>().petDic)
		{
			EntityHandle petByUUID = EntityManager.GetPetByUUID(item.Key);
			if (petByUUID?.entity?.data != null && petByUUID.entity.data.entityId == petEntityId)
			{
				EntityServerDataSyncUtility.SyncServerSkillLevel(petEntityId, item.Value.skillDic);
				break;
			}
		}
	}

	public static bool IsBlockBattleByUI()
	{
		return false;
	}

	public static void SendSyncHeroServerDataList()
	{
		m_sendSyncHeroServerDataList.Action();
	}

	public static void SendSyncHeroCharData()
	{
		m_sendSyncHeroCharData.Action();
	}

	public static void HeroMarkNew(ulong heroGuid)
	{
		m_heroMarkNew.Action(heroGuid);
	}

	public static void HeroLevelUp(ulong heroGuid)
	{
		m_heroLevelUp.Action(heroGuid);
	}

	public static void HeroFavorLevelUp(ulong heroGuid)
	{
		m_heroFavorLevelUp.Action(heroGuid);
	}

	public static string GetIcon(int itemType, int itemId)
	{
		return AzurWorld.ItemMgr.GetIcon(itemType, itemId);
	}

	public static int GetQuality(int itemType, int itemId)
	{
		return AzurWorld.ItemMgr.GetQuality(itemType, itemId);
	}

	public static int GetItemQuality(int itemType, int itemId)
	{
		return AzurWorld.ItemMgr.GetItemQuality(itemType, itemId);
	}

	public static bool CheckCanCatchPet()
	{
		return AzurWorld.petMgr.CheckCanCatchPet();
	}

	public static bool CheckCanScanPet()
	{
		return AzurWorld.petMgr.CheckCanScanPet();
	}

	public static bool CheckShowScanPet()
	{
		return AzurWorld.petMgr.GetScanLevel() > 0;
	}

	public static void OpenPlayableProtoPage(List<string> stringKeys, List<int> playableObject, List<List<float>> cameraParams, Vector3 targetPos, List<float> otherParams, GameObject go)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("keyInRange", stringKeys.get_Item(0));
		luaOptions.Set("keyOutRange", stringKeys.get_Item(1));
		luaOptions.Set("keyTitle", stringKeys.get_Item(2));
		luaOptions.Set("targetPos", targetPos);
		luaOptions.Set("targetGo", go);
		luaOptions.Set("isSearchTarget", val: true);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		int num = 1;
		for (int i = 0; i < playableObject.Count; i++)
		{
			luaTable.Set(num++, playableObject.get_Item(i));
		}
		luaOptions.Set("playableObjectList", luaTable);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		num = 1;
		for (int j = 0; j < cameraParams.get_Item(0).Count; j++)
		{
			luaTable2.Set(num++, cameraParams.get_Item(0).get_Item(j));
		}
		luaOptions.Set("cameraAngleList", luaTable2);
		LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
		num = 1;
		for (int k = 0; k < cameraParams.get_Item(1).Count; k++)
		{
			luaTable3.Set(num++, cameraParams.get_Item(1).get_Item(k));
		}
		luaOptions.Set("cameraOffsetList", luaTable3);
		LuaTable luaTable4 = LuaManager.GetLuaEnv().NewTable();
		num = 1;
		for (int l = 0; l < cameraParams.get_Item(2).Count; l++)
		{
			luaTable4.Set(num++, cameraParams.get_Item(2).get_Item(l));
		}
		luaOptions.Set("cameraFovRangeList", luaTable4);
		LuaTable luaTable5 = LuaManager.GetLuaEnv().NewTable();
		num = 1;
		for (int m = 0; m < otherParams.Count; m++)
		{
			luaTable5.Set(num++, otherParams);
		}
		luaOptions.Set("otherParams", luaTable5);
		UIManager.Open("pagePhotographPlayable", luaOptions);
	}

	public static void PlayerUnitLua(bool isCreate)
	{
		AzurWorld.UIBattleDataMgr.PlayerUnit(isCreate);
		m_PlayerUnitLua.Action(isCreate);
	}

	private static void InitStory()
	{
	}

	public static void StoryOpenPageMask(StoryPageMaskParam param, bool killAll = false)
	{
		if (killAll && UIManager.GetPage("pageMask") is LuaPage luaPage)
		{
			luaPage.scriptObject.DoAction("killAll");
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("raycast", val: true);
		luaOptions.Set("coverdTime", param.coverdTime);
		luaOptions.Set("fadeOut", param.fadeOut);
		luaOptions.Set("fadeIn", param.fadeIn);
		luaOptions.Set("isNewStory", param.isNewStory);
		luaOptions.Set("isCompleteClose", param.isCompleteClose);
		luaOptions.Set("isChangeColor", param.isChangeColor);
		if (param.fadeInCallBack != null)
		{
			luaOptions.Set("fadeInCallBack", param.fadeInCallBack);
		}
		if (param.loadCompleteCallBack != null)
		{
			luaOptions.Set("loadCompleteCallBack", param.loadCompleteCallBack);
		}
		if (param.callback != null)
		{
			luaOptions.Set("callback", param.callback);
		}
		GameUtil.OpenMask(luaOptions);
		if (param.isPageMaskElapse)
		{
			UIManager.uiListenerMiddleware.ControlTimeLock("pageMask", isLock: false);
		}
	}

	public static void StoryFadeOutPageMask()
	{
		if (UIManager.GetPage("pageMask") is LuaPage luaPage)
		{
			luaPage.scriptObject.DoAction("DoStoryChangeState");
		}
	}

	public static void StoryOpenUI(string pageName, string uiParam)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("performanceId", int.Parse(uiParam));
		luaOptions.Set<string, Action>("closeCB", () =>
		{
			BlurBackgroundFeatureStack.SetBlurRadius(0f);
			AzurWorld.StoryMgr.SkipStory();
		});
		UIManager.Open(pageName, luaOptions);
	}

	public static void StoryRegisterShortCut(string pageName, EInputKeyType type, Action action)
	{
	}

	public static void StoryUnRegisterShortCut(string pageName)
	{
	}

	private static void SetTaskAdapter()
	{
		m_createInterimBattleData = m_luaMediator.Get<LuaFunction>("createInterimBattleData");
		m_getWorldNowLevelByMapId = m_luaMediator.Get<LuaFunction>("getWorldNowLevelByMapId");
	}

	public static void UnRegisterCallBack(int taskId, int nodeId, int index)
	{
		long registerId = ((long)taskId << 32) | ((long)nodeId << 8) | index;
		AzurWorld.TaskMgr.GetTaskUIModule().UnregisterCallBack(registerId);
	}

	public static void TaskOpenPage(string pageName, int taskId, int nodeId, int index, bool isOver, Action pageCall, Action<string> action)
	{
		long registerId = ((long)taskId << 32) | ((long)nodeId << 8) | index;
		if (pageName == "pageTaskBase")
		{
			pageCall?.Invoke();
			AzurWorld.FlymsgManager.Enqueue("taskTip_flyMsg", (taskId, isOver));
		}
		else
		{
			UIManager.Open(pageName);
			action?.Invoke(string.Empty);
			AzurWorld.TaskMgr.GetTaskUIModule().RegisterParamCallBack(registerId, action);
		}
	}

	public static void RegisterParamCallBack(int taskId, int nodeId, int index, Action<string> action)
	{
		long registerId = ((long)taskId << 32) | ((long)nodeId << 8) | index;
		AzurWorld.TaskMgr.GetTaskUIModule().RegisterParamCallBack(registerId, action);
	}

	public static void UnRegisterParamCallBack(int taskId, int nodeId, int index)
	{
		long registerId = ((long)taskId << 32) | ((long)nodeId << 8) | index;
		AzurWorld.TaskMgr.GetTaskUIModule().UnregisterParamCallBack(registerId);
	}

	public static void RegisterPageOpenCallBack(int taskId, int nodeId, int index, Action<string> action)
	{
		long registerId = ((long)taskId << 32) | ((long)nodeId << 8) | index;
		AzurWorld.TaskMgr.GetTaskUIModule().RegisterPageOpenCallBack(registerId, action);
	}

	public static void UnRegisterPageOpenCallBack(int taskId, int nodeId, int index)
	{
		long registerId = ((long)taskId << 32) | ((long)nodeId << 8) | index;
		AzurWorld.TaskMgr.GetTaskUIModule().UnregisterPageOpenCallBack(registerId);
	}

	public static void OpenTaskPhotoPage(TaskCondPhotoSceneData data, Vector3 oriPos, Vector3 targetPos, int targetEntity, Action<bool> successCallBack)
	{
		AzurWorld.TaskMgr.GetTaskUIModule().OpenTaskPhotoPage(data, oriPos, targetPos, targetEntity, successCallBack);
	}

	public static void CreatInterimBattleData(List<int> heroTeam, int battleId, Action<bool> isWinCallBack)
	{
		m_createInterimBattleData.Action(heroTeam, battleId, isWinCallBack);
	}

	public static int GetWorldNowLevelByMapId(int mapId)
	{
		IReadOnlyCollection<ActiveDoorScene> readOnlyCollection = StoreManager.GetStore<MapStore>()?.activeDoorScenes;
		if (readOnlyCollection != null)
		{
			foreach (ActiveDoorScene item in readOnlyCollection)
			{
				if (item.sceneId == mapId)
				{
					return (int)item.worldLevel;
				}
			}
		}
		return m_getWorldNowLevelByMapId.Func<int, int>(mapId);
	}

	public static void TickTask()
	{
		AzurWorld.TaskMgr.MarkTaskTraceInfoDirty();
		AzurWorld.TaskMgr.RefreshTaskTraceInfo();
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshUITask);
	}

	private static void InitWorldMapTpl()
	{
	}

	public static void CreateMapMark(int mapId, Vector3 worldPos)
	{
		if (mapId == 0)
		{
			mapId = AzurWorld.areaManager.GetMapAreaId();
		}
		MapBuilderData mapBuilderData = AzurWorld.MapMgr.createMapData(mapId);
		if (mapBuilderData == null)
		{
			return;
		}
		Vector3 vector = mapBuilderData.worldToLocal(worldPos);
		string pos = $"{vector.x},{vector.y},0";
		MapMarkInfo mapMarkInfo = ProtoFactory.Get<MapMarkInfo>();
		mapMarkInfo.mapId = (uint)mapId;
		mapMarkInfo.markId = 1u;
		mapMarkInfo.pos = pos;
		mapMarkInfo.notes = "111";
		mapMarkInfo.guid = 0u;
		mapMarkInfo.posX = Mathf.RoundToInt(worldPos.x);
		mapMarkInfo.posY = Mathf.RoundToInt(worldPos.y);
		mapMarkInfo.posZ = Mathf.RoundToInt(worldPos.z);
		MapStore mapStore = StoreManager.GetStore<MapStore>();
		mapStore?.ReqWorldMapMarkAdd(mapMarkInfo, (MapMarkInfo rspData) =>
		{
			if (rspData != null)
			{
				mapStore.ReqWorldMapMarkTracePointSet(rspData.guid);
			}
		});
	}

	public static int ConvertPos2MapAreaId(Vector3 position)
	{
		return AzurWorld.areaManager.QueryAreaId(position.x, position.y, position.z);
	}

	public static void SyncBaseTowerAttr(int baseTowerEntityId)
	{
	}

	public static void SyncDefenseTowerAttr(int defenseTowerEntityId)
	{
	}
}
