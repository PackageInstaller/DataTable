using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Rogue;

public class UIFlowComponent : BaseComponent
{
	private Queue<PageRogueInsideGetItems> m_QueueCarpDragonIds = new Queue<PageRogueInsideGetItems>();

	private SCRogueLikeDungeonEndSync m_rogueDugeonEnd;

	private ERogueWindowStatus isRogueWindowStatus;

	private bool isPrecedingEnd;

	private uint cachedEventStatus;

	private bool isNextClosingSelect;

	private bool isNextDialogue;

	private bool isDialogueEventSelectFlag;

	private int nextDialogue;

	private bool m_isEventRunning;

	protected override void OnCreate()
	{
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeCarpDragonReward, OnSocket_CSProtoRogueLikeCarpDragonReward);
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeCarpDragonRwdSelectRsp, OnSocket_CSProtoRogueLikeCarpDragonRwdSelectRsp);
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeDungeonEndSync, OnSocket_CSProtoRogueLikeDungeonEndSync);
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueLikeShopInfoSync, OnSocket_CSProtoRogueLikeShopInfoSync);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		m_RogueMgr.RegisterEvent(ERogueEvent.RefreshPopupWindow, ShowRogueInsidePopUpWindow);
		m_RogueMgr.RegisterEvent(ERogueEvent.RogueSingleDungeonEnd, OnRogueSingleDungeonEnd);
		m_RogueMgr.RegisterEvent(ERogueEvent.RogueArtifactShopBuy, OnRogueArtifactShopBuy);
		isSelfReadyForPlayLogic = false;
		isPrecedingEnd = false;
		m_isEventRunning = false;
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.RogueDugeon);
	}

	protected override void OnDispose()
	{
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeCarpDragonReward, OnSocket_CSProtoRogueLikeCarpDragonReward);
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeCarpDragonRwdSelectRsp, OnSocket_CSProtoRogueLikeCarpDragonRwdSelectRsp);
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeDungeonEndSync, OnSocket_CSProtoRogueLikeDungeonEndSync);
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueLikeShopInfoSync, OnSocket_CSProtoRogueLikeShopInfoSync);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		m_RogueMgr.UnregisterEvent(ERogueEvent.RefreshPopupWindow, ShowRogueInsidePopUpWindow);
		m_RogueMgr.UnregisterEvent(ERogueEvent.RogueSingleDungeonEnd, OnRogueSingleDungeonEnd);
		m_RogueMgr.UnregisterEvent(ERogueEvent.RogueArtifactShopBuy, OnRogueArtifactShopBuy);
		m_QueueCarpDragonIds?.Clear();
		m_QueueCarpDragonIds = null;
		m_rogueDugeonEnd = null;
	}

	private void OnSocket_CSProtoRogueLikeCarpDragonReward(int protoId, object netInfo)
	{
		if (!(netInfo is SCRogueLikeCarpDragonReward sCRogueLikeCarpDragonReward) || !m_RogueMgr.isInRogue || sCRogueLikeCarpDragonReward.rewards == null || sCRogueLikeCarpDragonReward.rewards.Count <= 0)
		{
			return;
		}
		PageRogueInsideGetItems pageRogueInsideGetItems = ClassManager.Get<PageRogueInsideGetItems>();
		pageRogueInsideGetItems.OnReset();
		pageRogueInsideGetItems.is_EventRunning = false;
		pageRogueInsideGetItems.m_itemsType = (ERogueItemType)sCRogueLikeCarpDragonReward.rewards.get_Item(0).type;
		foreach (CarpDragonRewardCell reward in sCRogueLikeCarpDragonReward.rewards)
		{
			pageRogueInsideGetItems.m_idLst.Add((int)reward.id);
		}
		if (sCRogueLikeCarpDragonReward.selectFlag == 10)
		{
			pageRogueInsideGetItems.is_SelectFlag = 1;
			if (UIManager.IsPageShowed("PageRogueInsideMultipleChoice") && UIManager.GetPage("PageRogueInsideMultipleChoice") is PageRogueInsideMultipleChoice pageRogueInsideMultipleChoice)
			{
				pageRogueInsideMultipleChoice.SetOptions(pageRogueInsideGetItems);
				pageRogueInsideMultipleChoice.RefreshPage();
			}
			return;
		}
		pageRogueInsideGetItems.is_SelectFlag = sCRogueLikeCarpDragonReward.selectFlag;
		m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
		if (pageRogueInsideGetItems.is_SelectFlag != 1 && pageRogueInsideGetItems.m_itemsType == ERogueItemType.CarpItem)
		{
			ShowRogueInsideDragonEvolutionOrDegradation(pageRogueInsideGetItems.m_idLst);
		}
		OnNotLoadingShowRogueInsideReward();
	}

	private void OnSocket_CSProtoRogueLikeCarpDragonRwdSelectRsp(int protoId, object netInfo)
	{
		if (UIManager.IsPageShowed("PageRogueInsideMultipleChoice"))
		{
			UIManager.Close("PageRogueInsideMultipleChoice");
			isNextClosingSelect = true;
			AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RefreshPopupWindow);
		}
		if (netInfo is SCRogueLikeCarpDragonRwdSelectRsp sCRogueLikeCarpDragonRwdSelectRsp && m_RogueMgr.isInRogue)
		{
			PageRogueInsideGetItems pageRogueInsideGetItems = ClassManager.Get<PageRogueInsideGetItems>();
			pageRogueInsideGetItems.OnReset();
			pageRogueInsideGetItems.is_EventRunning = sCRogueLikeCarpDragonRwdSelectRsp.isEventRunning;
			pageRogueInsideGetItems.m_itemsType = (ERogueItemType)sCRogueLikeCarpDragonRwdSelectRsp.type;
			pageRogueInsideGetItems.is_Add = !sCRogueLikeCarpDragonRwdSelectRsp.isRemove;
			pageRogueInsideGetItems.m_idLst.Add((int)sCRogueLikeCarpDragonRwdSelectRsp.id);
			m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
			if (pageRogueInsideGetItems.m_itemsType == ERogueItemType.CarpItem)
			{
				ShowRogueInsideDragonEvolutionOrDegradation(pageRogueInsideGetItems.m_idLst, sCRogueLikeCarpDragonRwdSelectRsp.isRemove);
			}
			OnNotLoadingShowRogueInsideReward();
		}
	}

	internal void SyncEventSelect(SCRogueLikeEventSelectRsp info)
	{
		if (info == null)
		{
			return;
		}
		m_isEventRunning = info.eventStatus == 1;
		cachedEventStatus = info.eventStatus;
		ERogueLikeEventType effectCaseType = (ERogueLikeEventType)info.effectCaseType;
		if ((effectCaseType == ERogueLikeEventType.NoneEvent && !m_isEventRunning && info.nextContentId == 0) || effectCaseType == ERogueLikeEventType.EnterBattle)
		{
			nextDialogue = 0;
			isNextDialogue = false;
			OnCloseRogueInsideObtain();
			OnCloseRogueInsideDialogue();
			return;
		}
		bool flag = false;
		if (info.addRewards.Count <= 0 && info.removeRewards.Count <= 0 && info.addCurrencys.Count <= 0 && info.removeCurrencys.Count <= 0)
		{
			if (!m_isEventRunning)
			{
				flag = true;
			}
		}
		else
		{
			switch (effectCaseType)
			{
			case ERogueLikeEventType.DragonGiveCarp:
				HandleDragonGiveCarp(info, m_isEventRunning);
				break;
			case ERogueLikeEventType.GiveCurrency:
			case ERogueLikeEventType.LoseCurrency:
				HandleCurrencyEvent(info, effectCaseType, m_isEventRunning);
				break;
			case ERogueLikeEventType.RandGiveDragon:
			case ERogueLikeEventType.RandGiveQualityCarp:
			case ERogueLikeEventType.UnActiveDragonRandGiveCarp:
			case ERogueLikeEventType.RandGiveTypeCarp:
			case ERogueLikeEventType.RandGiveCarpByQltWt:
				HandleDirectReward(info, m_isEventRunning);
				break;
			case ERogueLikeEventType.RandGiveDragonSelect:
			case ERogueLikeEventType.GiveQualityCarpSelect:
			case ERogueLikeEventType.RandGiveTypeCarpSelect:
			case ERogueLikeEventType.RandGiveCarpByQltWtSelect:
				HandleMultipleChoiceReward(info);
				break;
			case ERogueLikeEventType.RandLoseDragon:
			case ERogueLikeEventType.RandLoseQualityCarp:
			case ERogueLikeEventType.RandLoseTypeCarp:
			case ERogueLikeEventType.RandLoseCarpByQltWt:
				HandleLossEvent(info, m_isEventRunning);
				break;
			case ERogueLikeEventType.RandLoseDragonSelect:
			case ERogueLikeEventType.RandLoseQualityCarpSelect:
			case ERogueLikeEventType.RandLoseTypeCarpSelect:
			case ERogueLikeEventType.RandLoseCarpByQltWtSelect:
				HandleLossEventSelect(info);
				break;
			default:
				HandleUnknownEvent();
				break;
			}
			OnNotLoadingShowRogueInsideReward();
		}
		if (!m_isEventRunning && !isNextDialogue)
		{
			isNextDialogue = true;
			nextDialogue = (int)info.nextContentId;
			if (m_QueueCarpDragonIds.Count <= 0 && nextDialogue == 0)
			{
				OnCloseRogueInsideDialogue();
			}
			else if (UIManager.IsPageShowed("PageRogueInsideDialogue"))
			{
				isDialogueEventSelectFlag = info.selectFlag == 1;
			}
			else
			{
				ShowRogueInsideDialogueView();
			}
		}
		if (flag)
		{
			AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RefreshPopupWindow);
		}
	}

	private void OnSocket_CSProtoRogueLikeDungeonEndSync(int protoId, object netInfo)
	{
		if (!(netInfo is SCRogueLikeDungeonEndSync sCRogueLikeDungeonEndSync))
		{
			return;
		}
		if (sCRogueLikeDungeonEndSync.type != 1)
		{
			isRogueWindowStatus = ERogueWindowStatus.RogueWindowOpening;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
		{
			AliveEntity entity = EntityManager.ControllingHeroEntity.GetEntity<AliveEntity>();
			if (entity.data.skillSyncInfo.curSkillSlot == 4 && !AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
			{
				m_rogueDugeonEnd = sCRogueLikeDungeonEndSync;
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.RogueDugeon);
				entity.handler.skillEventHandler.RegisterSkillStopHandler(OnRogueLikeDungeonEnd);
			}
			else if (m_Data.roomType == ERogueNodeType.Event && isRogueWindowStatus != ERogueWindowStatus.RogueWindowEnd)
			{
				isRogueWindowStatus = ERogueWindowStatus.RogueWindowEnd;
			}
			else
			{
				RogueUtil.ShowRogueInsideDungeonEnd(sCRogueLikeDungeonEndSync);
			}
		}
	}

	private void OnSocket_CSProtoRogueLikeShopInfoSync(int protoId, object netInfo)
	{
		if (!(netInfo is SCRogueLikeShopInfo sCRogueLikeShopInfo))
		{
			return;
		}
		PageRogueArtifactShopParams pageRogueArtifactShopParams = ClassManager.Get<PageRogueArtifactShopParams>();
		pageRogueArtifactShopParams.OnReset();
		pageRogueArtifactShopParams.productIds = sCRogueLikeShopInfo.carpIds;
		pageRogueArtifactShopParams.productBuys = sCRogueLikeShopInfo.buyCarps;
		TDRogueNpc data = TDBaseTable<TDRogueNpcTable, TDRogueNpc, int>.GetData((int)sCRogueLikeShopInfo.npcId);
		if (data != default(TDRogueNpc))
		{
			switch (data.npctype)
			{
			case 2:
				pageRogueArtifactShopParams.shopType = ERogueShopType.Carp;
				break;
			case 3:
				pageRogueArtifactShopParams.shopType = ERogueShopType.Dragon;
				break;
			}
		}
		pageRogueArtifactShopParams.npcId = (int)sCRogueLikeShopInfo.npcId;
		pageRogueArtifactShopParams.worldMapId = (int)sCRogueLikeShopInfo.npcGuid;
		if (UIManager.IsPageShowed("pageRogueArtifactShop"))
		{
			if (UIManager.GetPage("pageRogueArtifactShop") is PageRogueArtifactShop pageRogueArtifactShop)
			{
				pageRogueArtifactShop.SetOptions(pageRogueArtifactShopParams);
				pageRogueArtifactShop.OnRefreshPage();
			}
		}
		else
		{
			UIManager.Open<PageRogueArtifactShop>(pageRogueArtifactShopParams);
		}
	}

	private void HandleDragonGiveCarp(SCRogueLikeEventSelectRsp info, bool isEventRunning)
	{
		List<CarpDragonRewardCell> addRewards = info.addRewards;
		ERogueItemType type = (ERogueItemType)addRewards.get_Item(0).type;
		List<int> list = new List<int>(addRewards.Count);
		foreach (CarpDragonRewardCell item in addRewards)
		{
			list.Add((int)item.id);
		}
		list.Reverse();
		List<int> carpTypes = new List<int>();
		int count = list.Count;
		bool flag = false;
		foreach (int item2 in list)
		{
			flag = (item2 == list.get_Item(count - 1)) & isEventRunning;
			CreateAndEnqueueItemPage(type, item2, flag);
			if (type == ERogueItemType.CarpItem)
			{
				HandleCarpEvolution(item2, carpTypes);
			}
		}
	}

	private void CreateAndEnqueueItemPage(ERogueItemType type, int id, bool isEventRunning)
	{
		PageRogueInsideGetItems pageRogueInsideGetItems = ClassManager.Get<PageRogueInsideGetItems>();
		pageRogueInsideGetItems.OnReset();
		pageRogueInsideGetItems.is_EventRunning = isEventRunning;
		pageRogueInsideGetItems.m_itemsType = type;
		pageRogueInsideGetItems.m_idLst.Add(id);
		m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
	}

	private void HandleCarpEvolution(int carpId, List<int> carpTypes)
	{
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(carpId);
		if (!carpTypes.Contains(data.type))
		{
			int exclusiveDragonLevel = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.GetExclusiveDragonLevel(data.type);
			if (exclusiveDragonLevel != 0)
			{
				PageRogueInsideGetItems pageRogueInsideGetItems = ClassManager.Get<PageRogueInsideGetItems>();
				pageRogueInsideGetItems.OnReset();
				pageRogueInsideGetItems.m_itemsType = ERogueItemType.DragonItem;
				pageRogueInsideGetItems.m_idLst.Add(exclusiveDragonLevel);
				pageRogueInsideGetItems.is_SelectFlag = 2;
				m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
				carpTypes.Add(data.type);
			}
		}
	}

	private void HandleCurrencyEvent(SCRogueLikeEventSelectRsp info, ERogueLikeEventType type, bool isEventRunning)
	{
		bool flag = type == ERogueLikeEventType.GiveCurrency;
		PageRogueInsideGetItems pageRogueInsideGetItems = CreateAndInitializeItemPage(ERogueItemType.CurrencyItem, isEventRunning);
		pageRogueInsideGetItems.is_Add = flag;
		foreach (RogueLikeCurrency item in flag ? info.addCurrencys : info.removeCurrencys)
		{
			pageRogueInsideGetItems.m_idLst.Add((int)item.currencyId);
			pageRogueInsideGetItems.m_numLst.Add((int)item.currencyNum);
		}
		m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
	}

	private PageRogueInsideGetItems CreateAndInitializeItemPage(ERogueItemType type, bool isEventRunning)
	{
		PageRogueInsideGetItems pageRogueInsideGetItems = ClassManager.Get<PageRogueInsideGetItems>();
		pageRogueInsideGetItems.OnReset();
		pageRogueInsideGetItems.is_EventRunning = isEventRunning;
		pageRogueInsideGetItems.m_itemsType = type;
		return pageRogueInsideGetItems;
	}

	private void HandleDirectReward(SCRogueLikeEventSelectRsp info, bool isEventRunning)
	{
		List<CarpDragonRewardCell> addRewards = info.addRewards;
		PageRogueInsideGetItems pageRogueInsideGetItems = CreateAndInitializeItemPage((ERogueItemType)addRewards.get_Item(0).type, isEventRunning);
		foreach (CarpDragonRewardCell item in addRewards)
		{
			pageRogueInsideGetItems.m_idLst.Add((int)item.id);
		}
		m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
		if (pageRogueInsideGetItems.m_itemsType == ERogueItemType.CarpItem)
		{
			ShowRogueInsideDragonEvolutionOrDegradation(pageRogueInsideGetItems.m_idLst);
		}
	}

	private void HandleMultipleChoiceReward(SCRogueLikeEventSelectRsp info)
	{
		PageRogueInsideGetItems pageRogueInsideGetItems = CreateAndInitializeItemPage((ERogueItemType)info.addRewards.get_Item(0).type, isEventRunning: false);
		pageRogueInsideGetItems.is_SelectFlag = info.selectFlag;
		foreach (CarpDragonRewardCell addReward in info.addRewards)
		{
			pageRogueInsideGetItems.m_idLst.Add((int)addReward.id);
		}
		m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
	}

	private void HandleLossEvent(SCRogueLikeEventSelectRsp info, bool isEventRunning)
	{
		List<CarpDragonRewardCell> removeRewards = info.removeRewards;
		PageRogueInsideGetItems pageRogueInsideGetItems = CreateAndInitializeItemPage((ERogueItemType)removeRewards.get_Item(0).type, isEventRunning);
		pageRogueInsideGetItems.is_Add = false;
		foreach (CarpDragonRewardCell item in removeRewards)
		{
			pageRogueInsideGetItems.m_idLst.Add((int)item.id);
		}
		m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
		if (pageRogueInsideGetItems.m_itemsType == ERogueItemType.CarpItem)
		{
			ShowRogueInsideDragonEvolutionOrDegradation(pageRogueInsideGetItems.m_idLst, isRemove: true);
		}
	}

	private void HandleLossEventSelect(SCRogueLikeEventSelectRsp info)
	{
		PageRogueInsideGetItems pageRogueInsideGetItems = CreateAndInitializeItemPage((ERogueItemType)info.removeRewards.get_Item(0).type, isEventRunning: false);
		pageRogueInsideGetItems.is_SelectFlag = info.selectFlag;
		pageRogueInsideGetItems.is_Add = false;
		foreach (CarpDragonRewardCell removeReward in info.removeRewards)
		{
			pageRogueInsideGetItems.m_idLst.Add((int)removeReward.id);
		}
		m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
	}

	private void HandleUnknownEvent()
	{
	}

	private void ShowRogueInsideReward()
	{
		PageRogueInsideGetItems pageRogueInsideGetItems = m_QueueCarpDragonIds.Peek();
		if (pageRogueInsideGetItems != null)
		{
			if (pageRogueInsideGetItems.is_SelectFlag == 1 || pageRogueInsideGetItems.is_SelectFlag == 2)
			{
				OnCloseRogueInsideObtain();
			}
			isRogueWindowStatus = ERogueWindowStatus.RogueWindowOpening;
			RogueUtil.ShowRogueInsideAddReward(pageRogueInsideGetItems);
		}
	}

	private void ShowRogueInsidePopUpWindow(ERogueEvent id, VarList args)
	{
		isRogueWindowStatus = ERogueWindowStatus.RogueWindowEnd;
		if (m_QueueCarpDragonIds.Count > 0)
		{
			m_QueueCarpDragonIds.Dequeue();
		}
		if (!isNextClosingSelect && cachedEventStatus == 2)
		{
			AzurWorld.rogueMgr.Dispatch(ERogueEvent.RogueRewardUIComplete);
		}
		isNextClosingSelect = false;
		if (m_QueueCarpDragonIds.Count > 0)
		{
			ShowRogueInsideReward();
			return;
		}
		if (!isPrecedingEnd)
		{
			isSelfReadyForPlayLogic = true;
			isPrecedingEnd = true;
		}
		if (!m_isEventRunning)
		{
			OnCloseRogueInsideObtain();
		}
		OnNextRogueDialogue();
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		isPrecedingEnd = false;
		if (m_QueueCarpDragonIds.Count > 0)
		{
			ShowRogueInsideReward();
		}
		else
		{
			isSelfReadyForPlayLogic = true;
			isPrecedingEnd = true;
		}
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.RogueDugeon);
	}

	private void ShowRogueInsideDragonEvolutionOrDegradation(List<int> idLst, bool isRemove = false)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < idLst.Count; i++)
		{
			TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(idLst.get_Item(i));
			if (!list.Contains(data.type))
			{
				list.Add(data.type);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			int exclusiveDragonLevel = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.GetExclusiveDragonLevel(list.get_Item(j));
			if (exclusiveDragonLevel != 0)
			{
				PageRogueInsideGetItems pageRogueInsideGetItems = ClassManager.Get<PageRogueInsideGetItems>();
				pageRogueInsideGetItems.OnReset();
				pageRogueInsideGetItems.m_itemsType = ERogueItemType.DragonItem;
				pageRogueInsideGetItems.m_idLst.Add(exclusiveDragonLevel);
				pageRogueInsideGetItems.is_SelectFlag = ((!isRemove) ? 2 : 3);
				m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
			}
		}
	}

	private void OnRogueLikeDungeonEnd(SkillStopInfo info)
	{
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.RogueDugeon);
		if (m_rogueDugeonEnd != null)
		{
			RogueUtil.ShowRogueInsideDungeonEnd(m_rogueDugeonEnd);
		}
		EntityManager.ControllingHeroEntity.GetEntity<AliveEntity>().handler.skillEventHandler.RemoveSkillStopHandler(OnRogueLikeDungeonEnd);
	}

	private void OnRogueSingleDungeonEnd(ERogueEvent id, VarList args)
	{
		cachedEventStatus = 0u;
		if (m_QueueCarpDragonIds.Count <= 0)
		{
			isRogueWindowStatus = ERogueWindowStatus.RogueWindowEnd;
		}
		else
		{
			ShowRogueInsideReward();
		}
	}

	private void OnRogueArtifactShopBuy(ERogueEvent id, VarList args)
	{
		int item = args.GetInt(0);
		int num = args.GetInt(1);
		PageRogueInsideGetItems pageRogueInsideGetItems = ClassManager.Get<PageRogueInsideGetItems>();
		pageRogueInsideGetItems.OnReset();
		switch (num)
		{
		case 1:
			pageRogueInsideGetItems.m_itemsType = ERogueItemType.CarpItem;
			pageRogueInsideGetItems.m_idLst = new List<int> { item };
			m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
			ShowRogueInsideDragonEvolutionOrDegradation(pageRogueInsideGetItems.m_idLst);
			break;
		case 2:
			pageRogueInsideGetItems.m_itemsType = ERogueItemType.DragonItem;
			pageRogueInsideGetItems.m_idLst = new List<int> { item };
			m_QueueCarpDragonIds.Enqueue(pageRogueInsideGetItems);
			break;
		}
		if (isRogueWindowStatus == ERogueWindowStatus.RogueWindowEnd)
		{
			ShowRogueInsideReward();
		}
	}

	private void OnNextRogueDialogue()
	{
		if (isDialogueEventSelectFlag)
		{
			isDialogueEventSelectFlag = false;
		}
		else if (isNextDialogue)
		{
			if (nextDialogue <= 0)
			{
				OnCloseRogueInsideDialogue();
			}
			else
			{
				AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RogueNextDialogue, VarList.Get() < nextDialogue);
				nextDialogue = 0;
			}
			isNextDialogue = false;
		}
	}

	private void OnCloseRogueInsideObtain()
	{
		if (UIManager.IsPageShowed("PageRogueInsideObtain"))
		{
			UIManager.Close("PageRogueInsideObtain");
		}
	}

	private void OnCloseRogueInsideDialogue()
	{
		if (UIManager.IsPageShowed("PageRogueInsideDialogue"))
		{
			UIManager.Close("PageRogueInsideDialogue");
		}
	}

	private void OnNotLoadingShowRogueInsideReward()
	{
		if (!GameFlow.inLoading && isRogueWindowStatus == ERogueWindowStatus.RogueWindowEnd)
		{
			ShowRogueInsideReward();
		}
	}

	private void ShowRogueInsideDialogueView()
	{
		if (UIManager.IsPageShowed("PageRogueInsideDialogue") || nextDialogue <= 0)
		{
			return;
		}
		List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(m_Data.sceneId, 1);
		if (allDataByTagId == null || allDataByTagId.Count < 1)
		{
			return;
		}
		TDWorldmap tDWorldmap = allDataByTagId.get_Item(0);
		if (int.TryParse(tDWorldmap.interactOverrideParams.Split('#')[1].Split(',')[0], out var result))
		{
			TDRogueEmergenciesOrigin data = TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetData(result);
			if (data != null)
			{
				RogueCinema rogueCinema = default;
				int gatherid = data.gatherid;
				string value = data.gathertitle.value;
				DialogueOptions dialogueOptions = ClassManager.Get<DialogueOptions>();
				dialogueOptions.OnReset();
				dialogueOptions.m_rogueDialogueOrigin = result;
				dialogueOptions.m_dialogueId = nextDialogue;
				dialogueOptions.m_dialogueGroupId = gatherid;
				dialogueOptions.m_NpcDialogueId = tDWorldmap.id;
				dialogueOptions.m_dialogueTitle = value;
				dialogueOptions.m_rogueCinema = rogueCinema;
				UIManager.Open<PageRogueInsideDialogue>(dialogueOptions);
			}
		}
	}
}
