#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using Main.Client;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg;
using cfg.common;

namespace Model;

public class ModelItem : ModelBase
{
	public class ItemTranslateData
	{
		public RewardData oriItem;

		public List<RewardData> newItemList;
	}

	private Dictionary<int, ItemType> _allItemType = new Dictionary<int, ItemType>();

	private readonly Dictionary<ulong, ItemInfo> _allItem = new Dictionary<ulong, ItemInfo>();

	private readonly Dictionary<int, List<ItemInfo>> _itemByBagtype = new Dictionary<int, List<ItemInfo>>();

	private Dictionary<int, int> _newItemCount = new Dictionary<int, int>();

	private bool _isCurrencyDirty;

	private HashSet<int> _itemTypeUpdate = new HashSet<int>();

	private List<Action> _actions = new List<Action>();

	private List<ExpireItemData> _expireItemList = new List<ExpireItemData>();

	private int _itemExpireKey;

	private Dictionary<uint, RewardData> _cacheItemList = new Dictionary<uint, RewardData>();

	private List<RewardData> _cacheStoreLotteryList = new List<RewardData>();

	private List<SkinShowData> _cacheVariantSkinList = new List<SkinShowData>();

	private List<int> _cacheNewRoleList = new List<int>();

	private Dictionary<int, bool> _cacheNewRoleIsGetList = new Dictionary<int, bool>();

	private Dictionary<uint, long> _cacheConvertItemList = new Dictionary<uint, long>();

	private Dictionary<uint, long> _cacheBeConvertItemList = new Dictionary<uint, long>();

	private Dictionary<ITEM_POPSHOW_REASON, bool> _lockDirty = new Dictionary<ITEM_POPSHOW_REASON, bool>();

	private bool isQueuePopShowDiry;

	public List<ItemInfo> LobbyItem => _allItem.Values.ToList();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_ItemLoginDataNotify), On_SC_ItemLoginDataNotify);
		BindServerMessage(typeof(SC_ItemUpdateNotify), On_SC_ItemUpdateNotify);
		BindServerMessage(typeof(SC_ItemUse), On_SC_ItemUse);
		BindServerMessage(typeof(SC_ReadItems), On_SC_ReadItems);
		BindServerMessage(typeof(SC_LockOrUnlockItem), On_SC_LockOrUnlockItem);
		BindServerMessage(typeof(SC_NotifyExpireItem), On_SC_NotifyExpireItem);
		BindServerMessage(typeof(SC_NotifyRewardCbsItem), On_SC_NotifyRewardCbsItem);
		BindServerMessage(typeof(SC_ExchangeItem), On_SC_ExchangeItem);
		Signals.Get<FlowGuideCheckItemSignal>().AddListener(GetItemCountBySignal);
		_allItemType = PbConfigManager.GetTables().TbItemType.DataMap;
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_ItemLoginDataNotify), On_SC_ItemLoginDataNotify);
		UnbindServerMessage(typeof(SC_ItemUpdateNotify), On_SC_ItemUpdateNotify);
		UnbindServerMessage(typeof(SC_ItemUse), On_SC_ItemUse);
		UnbindServerMessage(typeof(SC_ReadItems), On_SC_ReadItems);
		UnbindServerMessage(typeof(SC_LockOrUnlockItem), On_SC_LockOrUnlockItem);
		UnbindServerMessage(typeof(SC_NotifyExpireItem), On_SC_NotifyExpireItem);
		BindServerMessage(typeof(SC_NotifyRewardCbsItem), On_SC_NotifyRewardCbsItem);
		Signals.Get<FlowGuideCheckItemSignal>().RemoveListener(GetItemCountBySignal);
		_allItemType.Clear();
	}

	protected override void OnReset()
	{
		_allItem.Clear();
		_itemByBagtype.Clear();
		_newItemCount.Clear();
		_itemTypeUpdate.Clear();
		ClearAllCache();
		ClearExpire();
	}

	private void RefreshRedDot(ItemsBase tb, bool isAdd)
	{
		if (tb == null || tb.Type < 100 || (tb.Bag & 1) != 1 || !_allItemType.ContainsKey(tb.Type))
		{
			return;
		}
		int showType = _allItemType.get_Item(tb.Type).ShowType;
		if (showType > 0)
		{
			if (!_newItemCount.ContainsKey(showType))
			{
				_newItemCount.Add(showType, 0);
			}
			if (isAdd)
			{
				_newItemCount.get_Item(showType)++;
			}
			else
			{
				_newItemCount.get_Item(showType)--;
			}
			if (_newItemCount.get_Item(showType) < 0)
			{
				CSnapLogInstance.Error("红点数据异常！");
			}
		}
	}

	private void MarkRedDot()
	{
		foreach (KeyValuePair<int, int> item in _newItemCount)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewItemNum_Mul, item.Key);
		}
	}

	private long UpdateItem(ItemData msgItem)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)msgItem.CfgId);
		if (itemsBase == null)
		{
			Debug.LogError($"!!Error, ItemsBase can't found the key:{msgItem.CfgId} !");
			return 0L;
		}
		_itemTypeUpdate.Add(itemsBase.Type);
		if (itemsBase.Type < 100)
		{
			_isCurrencyDirty = true;
		}
		if (!_allItem.ContainsKey(msgItem.ItemGuid))
		{
			if (msgItem.Count <= 0)
			{
				return 0L;
			}
			AddItem(msgItem, itemsBase);
			return msgItem.Count;
		}
		ItemInfo itemInfo = _allItem.get_Item(msgItem.ItemGuid);
		if (msgItem.Count == 0L)
		{
			RemoveItem(msgItem.ItemGuid);
			return -itemInfo.count;
		}
		long result = msgItem.Count - itemInfo.count;
		if (itemInfo.isNew != msgItem.IsNew)
		{
			RefreshRedDot(itemInfo.itemBase, msgItem.IsNew);
		}
		itemInfo.count = msgItem.Count;
		itemInfo.isNew = msgItem.IsNew;
		itemInfo.isLock = msgItem.IsLock;
		itemInfo.expireTime = msgItem.ExpireTime;
		return result;
	}

	private void AddItem(ItemData msgItem, ItemsBase itemBase)
	{
		ItemInfo itemInfo = GenericPool<ItemInfo>.Get();
		itemInfo.guid = msgItem.ItemGuid;
		itemInfo.id = msgItem.CfgId;
		itemInfo.isNew = false;
		itemInfo.count = msgItem.Count;
		itemInfo.isNew = msgItem.IsNew;
		itemInfo.isLock = msgItem.IsLock;
		itemInfo.expireTime = msgItem.ExpireTime;
		itemInfo.itemBase = itemBase;
		_allItem.Add(itemInfo.guid, itemInfo);
		if (itemBase != null)
		{
			_ = itemBase.Type;
			int key = 0;
			if (_allItemType.ContainsKey(itemBase.Type))
			{
				key = _allItemType.get_Item(itemBase.Type).ShowType;
			}
			if (!_itemByBagtype.ContainsKey(key))
			{
				_itemByBagtype.Add(key, new List<ItemInfo>());
			}
			if ((itemInfo.itemBase.Bag & 1) == 1)
			{
				_itemByBagtype.get_Item(key).Add(itemInfo);
			}
		}
		if (itemInfo.isNew)
		{
			RefreshRedDot(itemInfo.itemBase, itemInfo.isNew);
		}
		ModelFacade4All.GetModel<ModelPlayer>().AddItemBuff(itemInfo);
	}

	private void RemoveItem(ulong guid)
	{
		if (!_allItem.ContainsKey(guid))
		{
			return;
		}
		ItemInfo itemInfo = _allItem.get_Item(guid);
		itemInfo.count = 0L;
		if (itemInfo.itemBase != null)
		{
			int type = itemInfo.itemBase.Type;
			if (_allItemType.ContainsKey(type))
			{
				int showType = _allItemType.get_Item(type).ShowType;
				if (_itemByBagtype.ContainsKey(showType))
				{
					_itemByBagtype.get_Item(showType).Remove(itemInfo);
				}
			}
		}
		if (itemInfo.isNew)
		{
			RefreshRedDot(itemInfo.itemBase, isAdd: false);
		}
		_allItem.Remove(guid);
		ModelFacade4All.GetModel<ModelPlayer>().RemoveItemBuff(itemInfo);
		GenericPool<ItemInfo>.Release(itemInfo);
	}

	private void UpdateItemEnd()
	{
		if (_isCurrencyDirty)
		{
			Signals.Get<RefreshResourcesItem>().Dispatch();
			_isCurrencyDirty = false;
		}
		Signals.Get<OnItemDataRefresh>().Dispatch();
		MarkRedDot();
		foreach (int item in _itemTypeUpdate)
		{
			Signals.Get<OnItemTypeRefresh>().Dispatch(item);
		}
		_itemTypeUpdate.Clear();
	}

	public static bool IsRole(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		return itemsBase.Type == 100;
	}

	public static bool IsRoleSkin(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		return itemsBase.Type == 105;
	}

	public static bool IsWeaponSkin(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		return itemsBase.Type == 106;
	}

	public static bool IsBuffItem(ItemInfo item)
	{
		if (item.itemBase == null)
		{
			return false;
		}
		return IsBuffItemType(item.itemBase.Type);
	}

	public static bool IsBuffItemType(int itemType)
	{
		return itemType == 132;
	}

	public bool CheckHaveImportantItem(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		switch (itemsBase.Type)
		{
		case 100:
		{
			if (ModelFacade4All.GetModel<ModelRole>().TryGetRoleByItemId(itemId, out var role))
			{
				return role.IsOwned();
			}
			return false;
		}
		case 105:
			return ModelFacade4All.GetModel<ModelSkin>().HasRoleSkinByItemId(itemId);
		case 106:
			return ModelFacade4All.GetModel<ModelSkin>().HasWeaponSkinNoDefaultByItemId(itemId);
		case 102:
		case 103:
		case 120:
		case 121:
		case 126:
		case 127:
		case 128:
		case 129:
		case 131:
			return ModelFacade4All.GetModel<ModelDecoration>().IsOnwed(itemsBase.Param1);
		case 130:
		{
			TrailingEffectData teData;
			return ModelFacade4Lobby.GetModel<ModelAvatarDecoration>().IsTrailingEffectOwned(itemsBase.Param1, out teData);
		}
		default:
			return false;
		}
	}

	public void ShowWarehouseWindow(EBagTabType type = EBagTabType.Normal)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("WarehouseWindowController", new WarehouseUIParam(type));
	}

	public void ShowItemDetailsTips(RewardData data, Transform item = null, Action CloseCallback = null)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
		{
			ItemTipsParam itemTipsParam = new ItemTipsParam(item);
			itemTipsParam.CloseCallback = CloseCallback;
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", itemTipsParam);
		}
		Signals.Get<ShowRewardPreviewTipsSignal>().Dispatch(data);
	}

	public void ShowItemDetailsTips(int id, long num = 0L, Transform item = null, Action CloseCallback = null, bool hideBg = false)
	{
		ItemTipsParam itemTipsParam = new ItemTipsParam(item);
		itemTipsParam.CloseCallback = CloseCallback;
		itemTipsParam.hideBgBtn = hideBg;
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", itemTipsParam);
		}
		Signals.Get<ShowRewardSimpleTipsSignal>().Dispatch(id, num, itemTipsParam);
	}

	public void ShowItemUsePanel(RewardData data)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsPopupCommonPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsPopupCommonPanelController", new ItemDetailsParam());
		}
		Signals.Get<ShowRewardPreviewPopupSignal>().Dispatch(data);
	}

	public void ShowItemUsePanel(int id, long num = 0L)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsPopupCommonPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsPopupCommonPanelController", new ItemDetailsParam());
		}
		Signals.Get<ShowRewardSimplePopupSignal>().Dispatch(id, num);
	}

	public void ShowItemUsePanel(ItemInfo info)
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsPopupCommonPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsPopupCommonPanelController", new ItemDetailsParam());
		}
		Signals.Get<ShowItemDetailPopupSignal>().Dispatch(info);
	}

	public int GetNewItemCountByType(int type)
	{
		if (_newItemCount.ContainsKey(type))
		{
			return _newItemCount.get_Item(type);
		}
		return 0;
	}

	public ItemInfo GetItemDataByGuid(ulong guid)
	{
		if (_allItem.ContainsKey(guid))
		{
			return _allItem.get_Item(guid);
		}
		return null;
	}

	public ItemInfo GetItemDataByItemID(int itemid)
	{
		foreach (KeyValuePair<ulong, ItemInfo> item in _allItem)
		{
			if (item.Value.id == itemid)
			{
				return item.Value;
			}
		}
		return null;
	}

	public List<ItemInfo> GetItemDataByItemId(int cfgid)
	{
		List<ItemInfo> list = null;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(cfgid);
		if (_allItemType.ContainsKey(itemsBase.Type))
		{
			int showType = _allItemType.get_Item(itemsBase.Type).ShowType;
			if (_itemByBagtype.ContainsKey(showType))
			{
				foreach (ItemInfo item in _itemByBagtype.get_Item(showType))
				{
					if (item.id == cfgid)
					{
						if (list == null)
						{
							list = CollectionPool<List<ItemInfo>, ItemInfo>.Get();
						}
						list.Add(item);
					}
				}
			}
			return list;
		}
		return null;
	}

	public List<int> GetItemTypeList(EBagTabType eType)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ItemType> item in _allItemType)
		{
			if (item.Value.ShowType == (int)eType)
			{
				list.Add(item.Key);
			}
		}
		list.Sort();
		return list;
	}

	public ItemType GetItemType(int id)
	{
		if (_allItemType.ContainsKey(id))
		{
			return _allItemType.get_Item(id);
		}
		return null;
	}

	public List<ItemInfo> GetItemListByBagType(EBagTabType eType)
	{
		return GetItemListByBagType((int)eType);
	}

	public List<ItemInfo> GetItemListByBagType(int type)
	{
		if (_itemByBagtype.ContainsKey(type))
		{
			return _itemByBagtype.get_Item(type);
		}
		return null;
	}

	public void GetBuffItemList(ref List<ItemInfo> list)
	{
		foreach (KeyValuePair<ulong, ItemInfo> item in _allItem)
		{
			if (IsBuffItem(item.Value))
			{
				list.Add(item.Value);
			}
		}
	}

	public long GetItemCount(int id)
	{
		long num = 0L;
		if (id == 2)
		{
			num += GetItemCount(99);
		}
		foreach (KeyValuePair<ulong, ItemInfo> item in _allItem)
		{
			if (item.Value.id == id)
			{
				num += item.Value.count;
			}
		}
		return num;
	}

	public void GetItemCountBySignal(int id)
	{
		long itemCount = GetItemCount(id);
		Signals.Get<FlowGuideCheckItemReplySignal>().Dispatch(itemCount);
	}

	public bool CheckIsEnough(int id, long num)
	{
		return GetItemCount(id) >= num;
	}

	public bool CheckIsEnoughTryExChange(int id, long num)
	{
		int num2 = (int)(GetItemCount(id) - num);
		if (num2 >= 0)
		{
			return true;
		}
		if (!TrySimpleExchangeItem(id, -num2))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(249uL);
		}
		return false;
	}

	public ulong GetBagTabTextId(EBagTabType type)
	{
		return type switch
		{
			EBagTabType.Normal => 10uL, 
			EBagTabType.Prop => 11uL, 
			EBagTabType.Collect => 12uL, 
			EBagTabType.Other => 13uL, 
			EBagTabType.TrialCard => 5219uL, 
			_ => 0uL, 
		};
	}

	public string GetItemNameAndCount(int itemId, int count)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return "";
		}
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
		if (string.IsNullOrEmpty(value))
		{
			return "";
		}
		return $"{value}*{count}";
	}

	public bool HasNavigateId(int itemId)
	{
		if (itemId == 0)
		{
			return false;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		if (itemsBase.ObtainId != null)
		{
			return itemsBase.ObtainId.Count > 0;
		}
		return false;
	}

	public void GoToObtain(int id, long num = 0L, Transform item = null, Action CloseCallback = null, bool hideBg = false)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase != null && itemsBase.ObtainId.Count != 0)
		{
			if (itemsBase.ObtainId.Count == 1)
			{
				NavigateController.Instance.DoActivityNavigateByNavId(itemsBase.ObtainId.get_Item(0));
			}
			else
			{
				ShowItemDetailsTips(id, num, item, CloseCallback, hideBg);
			}
		}
	}

	public void Req_ReadItems(int type, List<int> itemTypeList)
	{
		if (itemTypeList != null && itemTypeList.Count != 0 && GetNewItemCountByType(type) > 0)
		{
			CS_ReadItems cS_ReadItems = GenericPool<CS_ReadItems>.Get();
			cS_ReadItems.ItemType.AddRange(itemTypeList);
			NetManager.Instance.Send(cS_ReadItems);
			cS_ReadItems.ItemType.Clear();
			GenericPool<CS_ReadItems>.Release(cS_ReadItems, collectionCheck: false);
		}
	}

	public void Req_ReadItem(ulong guid)
	{
		CS_ReadItems cS_ReadItems = GenericPool<CS_ReadItems>.Get();
		cS_ReadItems.ItemGuid.Add(guid);
		NetManager.Instance.Send(cS_ReadItems);
		cS_ReadItems.ItemType.Clear();
		GenericPool<CS_ReadItems>.Release(cS_ReadItems, collectionCheck: false);
	}

	public void Req_UseItems(ulong guid, ulong num = 1uL, uint param = 0u)
	{
		CS_ItemUse cS_ItemUse = GenericPool<CS_ItemUse>.Get();
		cS_ItemUse.ItemGuid = guid;
		cS_ItemUse.Count = num;
		cS_ItemUse.Index = param;
		NetManager.Instance.Send(cS_ItemUse);
		GenericPool<CS_ItemUse>.Release(cS_ItemUse, collectionCheck: false);
	}

	public void Req_LockOrUnlockItem(uint cfgId, bool isLock)
	{
		CS_LockOrUnlockItem cS_LockOrUnlockItem = GenericPool<CS_LockOrUnlockItem>.Get();
		cS_LockOrUnlockItem.ItemId = cfgId;
		cS_LockOrUnlockItem.IsLock = isLock;
		NetManager.Instance.Send(cS_LockOrUnlockItem);
		GenericPool<CS_LockOrUnlockItem>.Release(cS_LockOrUnlockItem, collectionCheck: false);
	}

	private void On_SC_ItemUse(IMessage iMsg)
	{
		SC_ItemUse sC_ItemUse = iMsg as SC_ItemUse;
		if (sC_ItemUse.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ItemUse.ErrorCode);
		}
		else if (sC_ItemUse.UseItemId > 0 && PbConfigManager.GetTables().TbItemsBase.Get(sC_ItemUse.UseItemId).Type == 910)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(166743uL);
		}
	}

	private void On_SC_ItemUpdateNotify(IMessage iMsg)
	{
		SC_ItemUpdateNotify sC_ItemUpdateNotify = iMsg as SC_ItemUpdateNotify;
		int rewardSource = sC_ItemUpdateNotify.RewardSource;
		bool flag = rewardSource != 8 && rewardSource != 9 && rewardSource != 11 && rewardSource != 14 && rewardSource != 21 && rewardSource != 33 && rewardSource != 41 && rewardSource != 35 && rewardSource != 0;
		_itemTypeUpdate.Clear();
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		foreach (ItemData item in sC_ItemUpdateNotify.Item)
		{
			long num = UpdateItem(item);
			if (num != 0L)
			{
				list.Add(item.CfgId);
			}
			if (flag && num > 0)
			{
				AddItemPopShow(item.CfgId, new RewardData(item.CfgId, num));
			}
		}
		UpdateItemEnd();
		Signals.Get<OnItemDataChange>().Dispatch(list);
		CheckQueuePopShow();
		if (sC_ItemUpdateNotify.RewardSource == 29)
		{
			Signals.Get<RechargeRebateEndSignal>().Dispatch();
		}
	}

	private void On_SC_ReadItems(IMessage iMsg)
	{
		foreach (ItemData item in (iMsg as SC_ReadItems).Item)
		{
			UpdateItem(item);
		}
		MarkRedDot();
	}

	private void On_SC_LockOrUnlockItem(IMessage iMsg)
	{
		SC_LockOrUnlockItem sC_LockOrUnlockItem = iMsg as SC_LockOrUnlockItem;
		if (sC_LockOrUnlockItem.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_LockOrUnlockItem.ErrorCode);
			return;
		}
		_itemTypeUpdate.Clear();
		List<ItemInfo> itemDataByItemId = GetItemDataByItemId((int)sC_LockOrUnlockItem.ItemId);
		if (itemDataByItemId == null)
		{
			CSnapLogInstance.Error("SC_ItemUse Error:{0}", sC_LockOrUnlockItem.ErrorCode.ToString());
			return;
		}
		foreach (ItemInfo item in itemDataByItemId)
		{
			item.isLock = sC_LockOrUnlockItem.IsLock;
		}
		UpdateItemEnd();
	}

	private void On_SC_ItemLoginDataNotify(IMessage iMsg)
	{
		if (!(iMsg is SC_ItemLoginDataNotify sC_ItemLoginDataNotify))
		{
			CSnapLogInstance.Error("SC_ItemLoginDataNotify Error");
			return;
		}
		_itemByBagtype.Clear();
		foreach (KeyValuePair<ulong, ItemInfo> item in _allItem)
		{
			GenericPool<ItemInfo>.Release(item.Value);
		}
		_allItem.Clear();
		_newItemCount.Clear();
		_itemTypeUpdate.Clear();
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		foreach (ItemData item2 in sC_ItemLoginDataNotify.Item.Item)
		{
			list.Add(item2.CfgId);
			UpdateItem(item2);
		}
		UpdateItemEnd();
		Signals.Get<OnItemDataChange>().Dispatch(list);
	}

	private void On_SC_NotifyExpireItem(IMessage iMsg)
	{
		SC_NotifyExpireItem msg = iMsg as SC_NotifyExpireItem;
		NotifyExpireItem(msg);
	}

	private void On_SC_NotifyRewardCbsItem(IMessage iMsg)
	{
		SC_NotifyRewardCbsItem sC_NotifyRewardCbsItem = (SC_NotifyRewardCbsItem)iMsg;
		if (sC_NotifyRewardCbsItem.ItemId >= 1)
		{
			OnItemNotifyRewardCbsSignal(sC_NotifyRewardCbsItem.ItemId, sC_NotifyRewardCbsItem);
		}
	}

	public bool HasPerformaceListByItemId(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		bool flag = true;
		if (itemsBase == null)
		{
			return false;
		}
		if (itemsBase.Type == 105)
		{
			return true;
		}
		if (itemsBase.Type == 106 || itemsBase.Type == 110)
		{
			return true;
		}
		return false;
	}

	public bool HasPropertyListByItemId(int itemID)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemID);
		bool result = true;
		if (itemsBase == null)
		{
			result = false;
		}
		else if (itemsBase.Type == 105)
		{
			cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(itemsBase.Param1);
			if (roleSkin == null || roleSkin.Property.Count == 0)
			{
				result = false;
			}
			else
			{
				result = false;
				foreach (int item in roleSkin.Property)
				{
					if (item == 30001)
					{
						result = true;
					}
				}
			}
		}
		else if (itemsBase.Type == 106)
		{
			cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase.Param1);
			if (weaponSkin == null || weaponSkin.Property.Count == 0)
			{
				result = false;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	public void PerformaceGotoShow(int itemId)
	{
		if (itemId <= 0)
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		ItemsBase itemsBase = tables.TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return;
		}
		if (itemsBase.Type == 118)
		{
			itemsBase = tables.TbItemsBase.Get(itemsBase.Param1);
		}
		int type = itemsBase.Type;
		if (type != 105 && type != 106 && type != 110)
		{
			return;
		}
		UISkinData uISkinData = new UISkinData();
		uISkinData.skinId = itemsBase.Param1;
		if (itemsBase.Type == 105)
		{
			uISkinData.uiType = 0;
			cfg.common.RoleSkin roleSkin = tables.TbRoleSkin.Get(itemsBase.Param1);
			if (roleSkin == null)
			{
				CSnapLogInstance.Error($"RoleSkin not found for Param1: {itemsBase.Param1}");
				return;
			}
			uISkinData.roleId = roleSkin.RoleId;
		}
		else if (itemsBase.Type == 106)
		{
			uISkinData.uiType = 1;
			cfg.common.WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(itemsBase.Param1);
			if (weaponSkin == null)
			{
				CSnapLogInstance.Error($"WeaponSkin not found for Param1: {itemsBase.Param1}");
				return;
			}
			int weaponId = weaponSkin.WeaponId;
			foreach (RoleBaseConfig data in tables.TbRoleBase.DataList)
			{
				if (data.InitEquip.get_Item(0) == weaponId)
				{
					uISkinData.roleId = data.Id;
					break;
				}
			}
		}
		else if (itemsBase.Type == 110)
		{
			uISkinData.uiType = 1;
			cfg.common.WeaponSkin weaponSkin2 = tables.TbWeaponSkin.Get(itemsBase.Param1);
			if (weaponSkin2 == null)
			{
				CSnapLogInstance.Error($"WeaponSkin not found for Param1: {itemsBase.Param1}");
				return;
			}
			int weaponId2 = weaponSkin2.WeaponId;
			foreach (RoleBaseConfig data2 in tables.TbRoleBase.DataList)
			{
				if (data2.InitEquip.get_Item(0) == weaponId2)
				{
					uISkinData.roleId = data2.Id;
					break;
				}
			}
		}
		uISkinData.entry = 1;
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData);
	}

	public bool CheckExchangeItem(int itemId)
	{
		if (itemId == 2 || itemId == 99)
		{
			return true;
		}
		if (PbConfigManager.GetTables().TbExchangeFunction.Get(itemId) == null)
		{
			return false;
		}
		return true;
	}

	public bool TrySimpleExchangeItemAutoDiff(int itemId, int count)
	{
		long itemCount = GetItemCount(itemId);
		int num = count - (int)itemCount;
		if (num <= 0)
		{
			return false;
		}
		return TrySimpleExchangeItem(itemId, num);
	}

	public bool TrySimpleExchangeItem(int itemId, int count, Action action = null)
	{
		if (count <= 0)
		{
			CSnapLogInstance.Error("所需数量小于等于0，数据错误。");
			return false;
		}
		if (itemId == 2 || itemId == 99)
		{
			GotoRechargeAndTips(count);
			return true;
		}
		if (PbConfigManager.GetTables().TbExchangeFunction.Get(itemId) == null)
		{
			return false;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("ItemExChangeTipsPanelController");
		Signals.Get<ShowItemExChangeTipsSignal>().Dispatch(itemId, count, () =>
		{
			action?.Invoke();
		});
		return true;
	}

	private void GotoRechargeAndTips(int diff)
	{
		if (diff <= 0)
		{
			ModelFacade4Lobby.GetModel<ModelShop>().ShowRechargeWindow();
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ExchangeGotoRechargePanelController", new GotoRechargeUIParamData(diff));
		}
	}

	public bool TryExchangeItem(int itemId)
	{
		if (itemId == 2 || itemId == 99)
		{
			GotoRechargeAndTips(0);
			return true;
		}
		if (PbConfigManager.GetTables().TbExchangeFunction.Get(itemId) == null)
		{
			return false;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemExChangePanelController", new ItemExChangeUIParamData(itemId));
		return true;
	}

	public void Req_ExchangeItem(int itemId, int index, int count, Action action = null)
	{
		_actions.Add(action);
		if (_actions.Count > 0)
		{
			SetQueuePopShow(needSuspend: true, ITEM_POPSHOW_REASON.SimpleExChange);
		}
		CS_ExchangeItem cS_ExchangeItem = GenericPool<CS_ExchangeItem>.Get();
		cS_ExchangeItem.ItemId = itemId;
		cS_ExchangeItem.Index = index;
		cS_ExchangeItem.Count = count;
		NetManager.Instance.Send(cS_ExchangeItem);
		GenericPool<CS_ExchangeItem>.Release(cS_ExchangeItem, collectionCheck: false);
	}

	private void On_SC_ExchangeItem(IMessage message)
	{
		SC_ExchangeItem sC_ExchangeItem = (SC_ExchangeItem)message;
		Signals.Get<LotteryRefreshResources>().Dispatch();
		Signals.Get<UpdateStoreLotterySignal>().Dispatch();
		Action action = null;
		if (_actions.Count > 0)
		{
			action = _actions.First();
			_actions.RemoveAt(0);
		}
		if (action != null)
		{
			ClearAllCache();
		}
		if (_actions.Count <= 0)
		{
			SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.SimpleExChange);
		}
		if (sC_ExchangeItem.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ExchangeItem.ErrorCode);
		}
		else
		{
			action?.Invoke();
		}
	}

	private void NotifyExpireItem(SC_NotifyExpireItem msg)
	{
		foreach (ExpireItemData expireItemDatum in msg.ExpireItemData)
		{
			_expireItemList.Add(expireItemDatum);
		}
		TryOpenExpireShow();
	}

	public List<RewardData> GetExpireItemList()
	{
		List<RewardData> list = new List<RewardData>();
		for (int i = 0; i < _expireItemList.Count; i++)
		{
			ExpireItemData expireItemData = _expireItemList.get_Item(i);
			list.Add(new RewardData((uint)expireItemData.ItemId, expireItemData.Count));
		}
		return list;
	}

	public bool ExpireItemIsEmpty()
	{
		return _expireItemList.Count <= 0;
	}

	public void ClearExpire()
	{
		_expireItemList.Clear();
	}

	public bool CheckExpireShow()
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("WarehouseWindowController"))
		{
			return true;
		}
		return false;
	}

	public void RefreshItemExpireKey()
	{
		_itemExpireKey++;
	}

	public void TryOpenExpireShow()
	{
		if (!ExpireItemIsEmpty())
		{
			if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemExpirePanelController"))
			{
				Signals.Get<ItemExpireSignal>().Dispatch();
			}
			else if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("WarehouseWindowController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemExpirePanelController");
			}
			else if (ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.ItemExpire, _itemExpireKey))
			{
				ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandItemExpire>(), CommandConst.CommandPriority.ItemExpire);
			}
		}
	}

	public void OpenExpireShow()
	{
		if (!ExpireItemIsEmpty())
		{
			if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemExpirePanelController"))
			{
				Signals.Get<ItemExpireSignal>().Dispatch();
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemExpirePanelController");
			}
		}
	}

	public void TestAddData()
	{
		ExpireItemData expireItemData = new ExpireItemData();
		expireItemData.ItemId = 1;
		expireItemData.Count = 1L;
		_expireItemList.Add(expireItemData);
		expireItemData = new ExpireItemData();
		expireItemData.ItemId = 114001002;
		expireItemData.Count = 2L;
		_expireItemList.Add(expireItemData);
		expireItemData = new ExpireItemData();
		expireItemData.ItemId = 2001001003;
		expireItemData.Count = 3L;
		_expireItemList.Add(expireItemData);
		expireItemData = new ExpireItemData();
		expireItemData.ItemId = 70016;
		expireItemData.Count = 4L;
		_expireItemList.Add(expireItemData);
		expireItemData = new ExpireItemData();
		expireItemData.ItemId = 2005;
		expireItemData.Count = 5L;
		_expireItemList.Add(expireItemData);
		expireItemData = new ExpireItemData();
		expireItemData.ItemId = 24;
		expireItemData.Count = 6L;
		_expireItemList.Add(expireItemData);
		expireItemData = new ExpireItemData();
		expireItemData.ItemId = 19;
		expireItemData.Count = 7L;
		_expireItemList.Add(expireItemData);
		TryOpenExpireShow();
	}

	public void CheckQueuePopShow()
	{
		foreach (KeyValuePair<ITEM_POPSHOW_REASON, bool> item in _lockDirty)
		{
			if (item.Value)
			{
				return;
			}
		}
		if (isQueuePopShowDiry)
		{
			return;
		}
		if (!ModelFacade4All.GetModel<ModelCommand>().InLobbyScene)
		{
			ClearAllCache();
			return;
		}
		isQueuePopShowDiry = true;
		if (_cacheNewRoleList.Count > 0)
		{
			ShowNewRoleShowWindow();
		}
		else if (_cacheVariantSkinList.Count > 0)
		{
			ShowSkinWindow();
		}
		else if (_cacheStoreLotteryList.Count > 0)
		{
			ShowLotteryObtainPopup();
			ClearAllCache();
		}
		else if (_cacheBeConvertItemList.Count > 0 && _cacheConvertItemList.Count > 0)
		{
			ShowConvertWindow();
		}
		else if (_cacheItemList.Count > 0)
		{
			int num = 0;
			foreach (KeyValuePair<uint, RewardData> cacheItem in _cacheItemList)
			{
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)cacheItem.Value.id);
				if (itemsBase != null)
				{
					int newMark = itemsBase.NewMark;
					if (newMark > num)
					{
						num = newMark;
					}
				}
			}
			ShowRewardByShowState(num, _cacheItemList);
		}
		else
		{
			ClearAllCache();
			isQueuePopShowDiry = false;
			ModelFacade4Lobby.GetModel<ModelPopupGift>().PopupGiftShowCheck();
			ModelFacade4Lobby.GetModel<ModelLottery>().DrawCardShowResult();
		}
	}

	public void SetQueuePopShow(bool needSuspend, ITEM_POPSHOW_REASON reason = ITEM_POPSHOW_REASON.Nomal)
	{
		if (needSuspend)
		{
			_lockDirty.set_Item(reason, true);
			return;
		}
		if (_lockDirty.ContainsKey(reason))
		{
			_lockDirty.Remove(reason);
		}
		CheckQueuePopShow();
	}

	public void AddRolePopShow(int id, bool isGet = false)
	{
		_cacheNewRoleList.Add(id);
		_cacheNewRoleIsGetList.TryAdd(id, isGet);
	}

	public void AddRoleAvatarDecoration(int id, bool isGet = false)
	{
		_cacheVariantSkinList.Add(new SkinShowData(NormalSkinType.AvatarDecoration, id, isGet));
	}

	public void AddSkin(SkinShowData data)
	{
		_cacheVariantSkinList.Add(data);
	}

	public void AddSkinVariant(int skinId, int variantId, int variantIdx, bool isGet)
	{
		SkinShowData skinShowData = new SkinShowData(NormalSkinType.WeaponSkin, skinId, isGet);
		skinShowData.variantId = variantId;
		skinShowData.variantIdx = variantIdx;
		_cacheVariantSkinList.Add(skinShowData);
	}

	public void AddItemPopShow(uint cfgId, RewardData data)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)cfgId);
		if (itemsBase != null && itemsBase.NewMark != 0)
		{
			if (cfgId == 99)
			{
				cfgId = 2u;
				data = new RewardData(cfgId, data.count);
			}
			if (!_cacheItemList.ContainsKey(cfgId))
			{
				_cacheItemList.Add(cfgId, data);
			}
			else
			{
				RewardData value = _cacheItemList.get_Item(cfgId);
				value.count += data.count;
				_cacheItemList.set_Item(cfgId, value);
			}
			Signals.Get<ObtainItemPopShowRefreshList>().Dispatch(_cacheItemList.Values.ToList());
		}
	}

	public void AddItemPopShow(int cfgId, int num)
	{
		RewardData data = new RewardData
		{
			count = num,
			id = (uint)cfgId
		};
		AddItemPopShow(data.id, data);
	}

	private void AddItemConvertPopShow(uint cfgId, long count, uint convertId, long convertCount)
	{
		if (cfgId != 0 && !_cacheBeConvertItemList.TryAdd(cfgId, count))
		{
			_cacheBeConvertItemList.get_Item(cfgId) += count;
		}
		if (convertId != 0 && !_cacheConvertItemList.TryAdd(convertId, convertCount))
		{
			_cacheConvertItemList.get_Item(convertId) += convertCount;
		}
	}

	public void AddStoreLotteryPopShow(RewardData data)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)data.id);
		if (itemsBase != null && itemsBase.NewMark != 0)
		{
			_cacheStoreLotteryList.Add(data);
		}
	}

	public void AddStoreLotteryPopShow(int cfgId, int num)
	{
		AddStoreLotteryPopShow(new RewardData
		{
			count = num,
			id = (uint)cfgId
		});
	}

	public void ShowNewRoleShowWindow()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("NewRoleGetShowWindowController", new NewRoleGetShowData());
	}

	public void ShowSkinWindow()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("GetNewSkinWindowController", new NewSkinParamData());
	}

	public void ShowConvertWindow()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemConvertPanelController", new ConvertPanelParamData(_cacheConvertItemList, new Dictionary<uint, long>(_cacheBeConvertItemList)));
	}

	private void ShowRewardByShowState(int showStat, Dictionary<uint, RewardData> addList)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			ClearShowCacheItemList();
			ResetQueuePopShowDiry();
		}
		else if (showStat > 0)
		{
			List<RewardData> rewardList = addList.Values.ToList();
			if (showStat == 1)
			{
				ShowRewardTips(rewardList);
			}
			else
			{
				ShowRewardPopup(rewardList);
			}
		}
		else
		{
			ClearShowCacheItemList();
			ResetQueuePopShowDiry();
		}
	}

	private void ShowRewardTips(List<RewardData> rewardList)
	{
		foreach (RewardData reward in rewardList)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowRewardMessageTips(reward);
		}
		ClearShowCacheItemList();
		ResetQueuePopShowDiry();
	}

	public void ShowRewardPopup(List<RewardData> rewardList)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ObtainItemCommonPanelController", new UIObtainItemCommonParameterData(rewardList));
	}

	public void ShowLotteryObtainPopup()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("StoreLotteryObtainPanelController", new StoreLotteryObtainItemCommonParameterData(_cacheStoreLotteryList, _cacheBeConvertItemList));
	}

	public void OnItemNotifyRewardCbsSignal(int itemId, SC_NotifyRewardCbsItem msg)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(msg.ItemId);
		if (itemsBase == null)
		{
			return;
		}
		if (itemsBase.Type == 110)
		{
			AddSkinVariant(itemsBase.Param1, itemsBase.Param2, 0, isGet: false);
		}
		else if (IsRole(msg.ItemId))
		{
			AddRolePopShow(itemsBase.Param1);
		}
		else if (IsRoleSkin(msg.ItemId))
		{
			AddSkin(new SkinShowData(NormalSkinType.RoleSkin, itemsBase.Param1));
		}
		else if (IsWeaponSkin(msg.ItemId))
		{
			AddSkin(new SkinShowData(NormalSkinType.WeaponSkin, itemsBase.Param1));
		}
		if (msg.TransItemId <= 0)
		{
			int type = itemsBase.Type;
			if (type == 118 || type == 116 || type == 130)
			{
				return;
			}
			AddItemPopShow(itemId, (int)msg.ItemNum);
		}
		else
		{
			AddItemConvertPopShow((uint)itemId, msg.ItemNum, (uint)msg.TransItemId, msg.TransItemNum);
		}
		CheckQueuePopShow();
	}

	public int GetItemIsConvert(int itemID)
	{
		if (_cacheBeConvertItemList.ContainsKey((uint)itemID))
		{
			return (int)_cacheBeConvertItemList.get_Item((uint)itemID);
		}
		return 0;
	}

	public Dictionary<uint, long> GetConvertDic()
	{
		return _cacheBeConvertItemList;
	}

	public void JumpAllImportantItemShow()
	{
		_cacheVariantSkinList.Clear();
		_cacheNewRoleList.Clear();
		_cacheNewRoleIsGetList.Clear();
	}

	public bool TryPopCacheRoleQueue(out int id, out bool isGet)
	{
		id = 0;
		isGet = false;
		if (_cacheNewRoleList.Count == 0)
		{
			return false;
		}
		id = _cacheNewRoleList.get_Item(0);
		_cacheNewRoleList.RemoveAt(0);
		_cacheNewRoleIsGetList.TryGetValue(id, out isGet);
		_cacheNewRoleIsGetList.Remove(id);
		return id > 0;
	}

	public void ClearShowCacheRoleQueue()
	{
		_cacheNewRoleList.Clear();
		_cacheNewRoleIsGetList.Clear();
	}

	public bool TryPopCacheVariantSkinQueue(out SkinShowData data)
	{
		data = null;
		if (_cacheVariantSkinList.Count == 0)
		{
			return false;
		}
		data = _cacheVariantSkinList.get_Item(0);
		_cacheVariantSkinList.RemoveAt(0);
		return data != null;
	}

	public void ClearShowCacheSkinQueue()
	{
		_cacheVariantSkinList.Clear();
	}

	public bool ShowCacheSkinQueueHasCount()
	{
		bool result = false;
		if (_cacheVariantSkinList.Count > 0)
		{
			foreach (SkinShowData cacheVariantSkin in _cacheVariantSkinList)
			{
				if (cacheVariantSkin.isGet)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public Dictionary<uint, RewardData> GetShowCacheItemList()
	{
		return _cacheItemList;
	}

	public void ClearShowCacheItemList()
	{
		_cacheItemList.Clear();
	}

	public void ClearStoreLotteryList()
	{
		_cacheStoreLotteryList.Clear();
	}

	public void ClearShowCacheConvertList()
	{
		_cacheConvertItemList.Clear();
		_cacheBeConvertItemList.Clear();
	}

	public void ClearAllCache()
	{
		_lockDirty.Clear();
		_cacheItemList.Clear();
		_cacheVariantSkinList.Clear();
		_cacheNewRoleList.Clear();
		_cacheNewRoleIsGetList.Clear();
		_cacheConvertItemList.Clear();
		_cacheBeConvertItemList.Clear();
		isQueuePopShowDiry = false;
	}

	public void ResetQueuePopShowDiry()
	{
		isQueuePopShowDiry = false;
		CheckQueuePopShow();
	}

	public bool HasOriginResource(int itemId)
	{
		TbItemsBase tbItemsBase = PbConfigManager.GetTables().TbItemsBase;
		ItemsBase itemsBase = tbItemsBase.Get(itemId);
		if (itemsBase == null || itemsBase.Param1 == 0)
		{
			return false;
		}
		ItemsBase itemsBase2 = tbItemsBase.Get(itemsBase.Param1);
		if (itemsBase2 == null || itemsBase2.Param1 == 0)
		{
			return false;
		}
		switch (itemsBase2.Type)
		{
		case 100:
		{
			if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(itemsBase2.Param1, out var role))
			{
				return role.IsOwned();
			}
			return false;
		}
		case 105:
			return ModelFacade4All.GetModel<ModelSkin>().GetRoleSkinData(itemsBase2.Param1)?.IsOwned() ?? false;
		case 106:
			return ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(itemsBase2.Param1)?.IsOwned() ?? false;
		case 110:
		{
			WeaponSkinData weaponSkin = ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(itemsBase2.Param1);
			if (weaponSkin == null)
			{
				return false;
			}
			return weaponSkin.GetWeaponVariantData(itemsBase2.Param2)?.IsOwned() ?? false;
		}
		case 102:
		case 103:
		case 120:
		case 121:
		case 126:
		case 127:
		case 128:
		case 129:
			return ModelFacade4All.GetModel<ModelDecoration>().GetOwnedDecoration(itemsBase2.Param1)?.IsOwned() ?? false;
		case 119:
			return ModelFacade4Lobby.GetModel<ModelAvatarDecoration>().GetFirstADDataById(itemsBase2.Param1)?.IsOwned() ?? false;
		case 130:
		{
			if (ModelFacade4Lobby.GetModel<ModelAvatarDecoration>().IsTrailingEffectOwned(itemsBase2.Param1, out var teData))
			{
				return teData.IsOwned();
			}
			return false;
		}
		default:
			return false;
		}
	}
}
