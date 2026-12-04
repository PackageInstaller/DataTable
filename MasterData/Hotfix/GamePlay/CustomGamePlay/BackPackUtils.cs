using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class BackPackUtils
{
	public static void GetEntityBackPackInfo(World world, uint targetPlayerEntityId, EBackPackItemType itemType, ref List<FBackPackItemInfo> backPackItemTypes)
	{
		Entity entity = world.GetEntity(targetPlayerEntityId);
		if (entity != null && entity.HasTag(1001))
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component == null)
			{
				return;
			}
			entity = world.GetEntity(component.PlayerEntityId);
		}
		if (entity == null)
		{
			return;
		}
		PlayerBackPackComponent component2 = entity.GetComponent<PlayerBackPackComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		backPackItemTypes.Clear();
		foreach (FBackPackItemInfo backPackItemInfo in component2.BackPackItemInfos)
		{
			backPackItemTypes.Add(backPackItemInfo);
		}
	}

	public static void ChangeBackPackItemToEntity(World world, uint targetEntityId, EBackPackItemType itemType, int itemId, int changeNum, EEnterBackPackWay way)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			ChangeBackPackItemToEntity_Server(world, targetEntityId, itemType, itemId, changeNum, way);
		}
		else if (world.IsRunningClient())
		{
			ChangeBackPackItemToEntity_Client(world, targetEntityId, itemType, itemId, changeNum, way);
		}
	}

	public static void RemoveBackPackItemFromEntity(World world, uint targetPlayerEntityId, EBackPackItemType itemType, int itemId, EEnterBackPackWay way = EEnterBackPackWay.None)
	{
		Entity entity = world.GetEntity(targetPlayerEntityId);
		if (entity != null && entity.HasTag(1001))
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component == null)
			{
				return;
			}
			entity = world.GetEntity(component.PlayerEntityId);
		}
		if (entity == null)
		{
			return;
		}
		PlayerBackPackComponent component2 = entity.GetComponent<PlayerBackPackComponent, Game>();
		if (component2 != null)
		{
			int num = component2.BackPackItemInfos.FindIndex((FBackPackItemInfo item) => item.Id == itemId);
			if (num > -1)
			{
				int num2 = component2.BackPackItemInfos.get_Item(num).Num;
				ChangeBackPackItemToEntity(world, targetPlayerEntityId, itemType, itemId, num2 * -1, way);
			}
		}
	}

	public static void ClientReceiveChangeBackPackNotify(World world, uint targetPlayerEntityId, EBackPackItemType itemType, int itemId, int changeNum, int curNum)
	{
		Entity entity = world.GetEntity(targetPlayerEntityId);
		if (entity != null && entity.HasTag(1001))
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component == null)
			{
				return;
			}
			entity = world.GetEntity(component.PlayerEntityId);
		}
		if (entity == null)
		{
			return;
		}
		PlayerBackPackComponent component2 = entity.GetComponent<PlayerBackPackComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < component2.BackPackItemInfos.Count; i++)
		{
			if (component2.BackPackItemInfos.get_Item(i).Id == itemId)
			{
				num = i;
			}
		}
		if (num > -1)
		{
			FBackPackItemInfo value = component2.BackPackItemInfos.get_Item(num);
			value.Num = curNum;
			component2.BackPackItemInfos.set_Item(num, value);
		}
		else
		{
			FBackPackItemInfo fBackPackItemInfo = new FBackPackItemInfo();
			fBackPackItemInfo.Id = itemId;
			fBackPackItemInfo.Num = curNum;
			FBackPackItemInfo item = fBackPackItemInfo;
			component2.BackPackItemInfos.Add(item);
		}
		if (num == -1)
		{
			num = component2.BackPackItemInfos.FindIndex((FBackPackItemInfo fBackPackItemInfo2) => fBackPackItemInfo2.Id == itemId);
		}
		if (component2.BackPackItemInfos.get_Item(num).Num <= 0)
		{
			component2.BackPackItemInfos.RemoveAt(num);
		}
		CheckAllListenAction(world, entity, itemId);
	}

	public static bool CheckItemTakeOut(World world, int _itemId)
	{
		return CheckItemTakeOut(world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase.DataMap[_itemId]);
	}

	public static bool CheckItemTakeOut(ItemsBase _itemsBaseXls)
	{
		if (_itemsBaseXls == null)
		{
			return false;
		}
		return (_itemsBaseXls.Bag & 1) == 1;
	}

	public static int GetItemNum(World world, uint playerEntityId, int itemId)
	{
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null)
		{
			return -1;
		}
		return GetItemNum(world, entity, itemId);
	}

	public static int GetItemNum(World world, Entity playerEntity, int itemId)
	{
		if (playerEntity != null && playerEntity.HasTag(1001))
		{
			RoleAvatarInfoComponent component = playerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component == null)
			{
				return -1;
			}
			playerEntity = world.GetEntity(component.PlayerEntityId);
		}
		if (playerEntity == null)
		{
			return -1;
		}
		PlayerBackPackComponent component2 = playerEntity.GetComponent<PlayerBackPackComponent, Game>();
		if (component2 == null)
		{
			return -1;
		}
		int num = -1;
		for (int i = 0; i < component2.BackPackItemInfos.Count; i++)
		{
			if (component2.BackPackItemInfos.get_Item(i).Id == itemId)
			{
				num = i;
			}
		}
		if (num > -1)
		{
			return component2.BackPackItemInfos.get_Item(num).Num;
		}
		return GetItemNumInPlayerBag(world, playerEntity, itemId);
	}

	public static int GetItemNumInPlayerBag(World world, Entity _playerEntity, int itemId)
	{
		if (_playerEntity == null)
		{
			return -1;
		}
		ItemsBagComponent component = _playerEntity.GetComponent<ItemsBagComponent, Game>();
		if (component == null)
		{
			return -1;
		}
		foreach (ItemData item in component.ItemsBag)
		{
			if (item._itemId == itemId)
			{
				return item._num;
			}
		}
		return -1;
	}

	public static void SetTimeCapsule(World world, int addTime)
	{
		world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false).TimeCapsule += addTime;
	}

	public static void SetListenAction(World world, int itemId, int count, Entity entity, FBackPackItemListenInfo data)
	{
		PlayerBackPackComponent component = entity.GetComponent<PlayerBackPackComponent, Game>();
		if (component == null)
		{
			return;
		}
		if (component.ListenActions.TryGetValue(itemId, out List<FBackPackItemListenInfo> value))
		{
			FBackPackItemListenInfo fBackPackItemListenInfo = null;
			for (int i = 0; i < value.Count; i++)
			{
				FBackPackItemListenInfo fBackPackItemListenInfo2 = value[i];
				if (fBackPackItemListenInfo2.Action == data.Action)
				{
					fBackPackItemListenInfo = fBackPackItemListenInfo2;
					_checkListen(world, itemId, count, entity, data, ignoreFrame: true);
					break;
				}
			}
			if (fBackPackItemListenInfo != null)
			{
				value.Remove(fBackPackItemListenInfo);
				if (data.CheckCount > 0 && data.Action != null)
				{
					value.Add(data);
				}
			}
			else
			{
				_checkListen(world, itemId, count, entity, data);
				if (data.CheckCount > 0 && data.Action != null)
				{
					value.Add(data);
				}
			}
		}
		else
		{
			_checkListen(world, itemId, count, entity, data);
			if (data.CheckCount > 0 && data.Action != null)
			{
				component.ListenActions.Add(itemId, new List<FBackPackItemListenInfo> { data });
			}
		}
	}

	private static void _checkListen(World world, int itemId, int count, Entity entity, FBackPackItemListenInfo data, bool ignoreFrame = false)
	{
		uint commandFrame = world.CommandFrame;
		if (count > data.Num && (ignoreFrame || commandFrame >= data.NextLogicFrame))
		{
			data.Action?.Invoke(entity.ID, itemId, count);
			data.CheckCount--;
			data.NextLogicFrame = (int)(commandFrame + world.CalcFrameAfterSecs(data.NextLogicFrameInterval));
		}
	}

	public static void RemoveListenAction(int itemId, Entity entity, Action<uint, int, int> action)
	{
		PlayerBackPackComponent component = entity.GetComponent<PlayerBackPackComponent, Game>();
		if (component == null || !component.ListenActions.TryGetValue(itemId, out List<FBackPackItemListenInfo> value))
		{
			return;
		}
		FBackPackItemListenInfo item = null;
		bool flag = false;
		foreach (FBackPackItemListenInfo item2 in value)
		{
			if ((Delegate?)item2.Action == (Delegate?)action)
			{
				item = item2;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			value.Remove(item);
		}
	}

	public static void CheckAllListenAction(World world, Entity entity, int itemId)
	{
		if (entity == null)
		{
			return;
		}
		PlayerBackPackComponent component = entity.GetComponent<PlayerBackPackComponent, Game>();
		if (component == null || !component.ListenActions.TryGetValue(itemId, out List<FBackPackItemListenInfo> value) || value.Count == 0)
		{
			return;
		}
		int itemNum = GetItemNum(world, entity, itemId);
		List<FBackPackItemListenInfo> list = CollectionPool<List<FBackPackItemListenInfo>, FBackPackItemListenInfo>.Get();
		for (int i = 0; i < value.Count; i++)
		{
			FBackPackItemListenInfo fBackPackItemListenInfo = value[i];
			_checkListen(world, itemId, itemNum, entity, fBackPackItemListenInfo);
			if (fBackPackItemListenInfo.CheckCount <= 0 || fBackPackItemListenInfo.Action == null)
			{
				list.Add(fBackPackItemListenInfo);
			}
		}
		foreach (FBackPackItemListenInfo item in list)
		{
			value.Remove(item);
		}
		CollectionPool<List<FBackPackItemListenInfo>, FBackPackItemListenInfo>.Release(list);
		if (value.Count == 0)
		{
			component.ListenActions.Remove(itemId);
		}
	}

	private static void ChangeBackPackItemToEntity_Server(World world, uint targetEntityId, EBackPackItemType itemType, int itemId, int changeNum, EEnterBackPackWay way)
	{
		if (world.GetEntity(targetEntityId) == null)
		{
			return;
		}
		bool flag = false;
		bool takeOut = false;
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase.DataMap.ContainsKey(itemId))
		{
			ItemsBase itemsBase = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase.DataMap[itemId];
			flag = itemsBase.IsCommunity;
			takeOut = CheckItemTakeOut(itemsBase);
		}
		if (flag && way != EEnterBackPackWay.Reissue)
		{
			LevelUtils.ChangeAwardedCommunityItem(world, itemId, changeNum);
			IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
			Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
				.GetEntities();
			foreach (Entity entity in entities)
			{
				ChangeBackPackItemToEntity_Common(world, entity.ID, itemType, itemId, changeNum, way, flag, takeOut, targetEntityId);
			}
		}
		else
		{
			ChangeBackPackItemToEntity_Common(world, targetEntityId, itemType, itemId, changeNum, way, flag, takeOut);
		}
	}

	private static void ChangeBackPackItemToEntity_Common(World world, uint targetPlayerEntityId, EBackPackItemType itemType, int itemId, int changeNum, EEnterBackPackWay way, bool IsCommunity, bool takeOut, uint useCommunityRoleId = 0u)
	{
		Entity entity = world.GetEntity(targetPlayerEntityId);
		if (entity != null && entity.HasTag(1001))
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component == null)
			{
				return;
			}
			entity = world.GetEntity(component.PlayerEntityId);
		}
		if (entity == null)
		{
			return;
		}
		PlayerBackPackComponent component2 = entity.GetComponent<PlayerBackPackComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		if (way != EEnterBackPackWay.Sell && itemId == world.GetSingletonComponent<GlobalStoreComponent>().CurrencyID && changeNum > 0)
		{
			PlayerGameStatisticDataComponent component3 = entity.GetComponent<PlayerGameStatisticDataComponent, Game>();
			if (component3 != null)
			{
				component3.StatisList.get_Item(1) += changeNum;
				entity.ModifyComponent<PlayerGameStatisticDataComponent, Game>(1);
			}
		}
		int num = 0;
		int num2 = 0;
		int num3 = component2.BackPackItemInfos.FindIndex((FBackPackItemInfo fBackPackItemInfo2) => fBackPackItemInfo2.Id == itemId);
		if (num3 > -1)
		{
			FBackPackItemInfo value = component2.BackPackItemInfos.get_Item(num3);
			num = value.Num;
			value.Num += changeNum;
			num2 = value.Num;
			component2.BackPackItemInfos.set_Item(num3, value);
		}
		else
		{
			FBackPackItemInfo fBackPackItemInfo = new FBackPackItemInfo();
			fBackPackItemInfo.Id = itemId;
			fBackPackItemInfo.Num = changeNum;
			fBackPackItemInfo.TakeOut = takeOut;
			FBackPackItemInfo item = fBackPackItemInfo;
			num = 0;
			num2 = changeNum;
			component2.BackPackItemInfos.Add(item);
		}
		if (num3 == -1)
		{
			num3 = component2.BackPackItemInfos.FindIndex((FBackPackItemInfo fBackPackItemInfo2) => fBackPackItemInfo2.Id == itemId);
		}
		if (num3 >= 0 && component2.BackPackItemInfos.get_Item(num3).Num <= 0)
		{
			component2.BackPackItemInfos.RemoveAt(num3);
		}
		CheckAllListenAction(world, entity, itemId);
		ActorRemoteEvent_BackPackChangeEvent oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_BackPackChangeEvent>();
		oneObject.useCommunityPlayerId = useCommunityRoleId;
		oneObject.PlayerId = entity.ID;
		oneObject.BackPackItemType = itemType;
		oneObject.itemId = itemId;
		oneObject.ChangeNum = changeNum;
		oneObject.CurNum = num2;
		oneObject.IsCommunity = IsCommunity;
		oneObject.EnterBackPackWay = way;
		entity.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(world, entity, oneObject);
		FEnterBackPackInfo arg = new FEnterBackPackInfo
		{
			targetEntityId = entity.ID,
			oldNum = num,
			newNum = num2,
			itemID = itemId,
			enterBackPackWay = way
		};
		world.GetService<IMessageSystem>("MessageService").DoBroadCast(9006u, arg);
	}

	private static void ChangeBackPackItemToEntity_Client(World world, uint targetEntityId, EBackPackItemType itemType, int itemId, int changeNum, EEnterBackPackWay way)
	{
		if (world.GetEntity(targetEntityId).IsAutonomousEntity(world) && ReliableMsgManager.Alloc(ReliableEventIndex<SendChangeBackPackInfoReliable>.Index) is SendChangeBackPackInfoReliable sendChangeBackPackInfoReliable)
		{
			sendChangeBackPackInfoReliable.BackPackItemType = EBackPackItemType.Item;
			sendChangeBackPackInfoReliable.TargetEntityId = targetEntityId;
			sendChangeBackPackInfoReliable.ItemId = itemId;
			sendChangeBackPackInfoReliable.ChangeNum = changeNum;
			sendChangeBackPackInfoReliable.EnterBackPackWay = way;
			ReliableEventUtil.ClientSendReliableEvent(world, sendChangeBackPackInfoReliable);
		}
	}
}
