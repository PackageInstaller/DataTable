using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicItemModule
{
	private readonly DictionaryPoolImpl<int, int> dictionaryPool = new DictionaryPoolImpl<int, int>(5);

	private readonly ListPoolImpl<LogicItemData> itemListPool = new ListPoolImpl<LogicItemData>(5);

	private readonly HashSetPoolImpl<LogicItemData> itemSetPool = new HashSetPoolImpl<LogicItemData>(2);

	private bool fromDataSyncEvent;

	public static LogicItemModule Instance { get; } = new LogicItemModule();

	public void SyncEvent_AddItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		List<LogicItemData> list = itemListPool.Get();
		foreach (ItemPOD item2 in eventPod.items)
		{
			LogicItemData item = new LogicItemData(item2);
			list.Add(item);
		}
		try
		{
			fromDataSyncEvent = true;
			AddItemDirect(logicPlayer, list, eventPod.reason, eventPod.reasonArg);
		}
		finally
		{
			fromDataSyncEvent = false;
			itemListPool.Put(list);
		}
	}

	public void SyncEvent_CostItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		SyncEvent_DelItem(logicPlayer, eventPod);
	}

	public void SyncEvent_DelItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		List<LogicItemData> list = itemListPool.Get();
		foreach (CostItemPOD costItem in eventPod.costItems)
		{
			if (logicPlayer.items.TryGetValue(costItem.id, out var value))
			{
				list.Add(value);
			}
		}
		try
		{
			fromDataSyncEvent = true;
			RemoveItems(logicPlayer, list, eventPod.reason, eventPod.reasonArg);
		}
		finally
		{
			fromDataSyncEvent = false;
			itemListPool.Put(list);
		}
	}

	public void SyncEvent_AddBasicItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		try
		{
			fromDataSyncEvent = true;
			AddItem(logicPlayer, eventPod.dicParams, eventPod.reason, eventPod.reasonArg);
		}
		finally
		{
			fromDataSyncEvent = false;
		}
	}

	public void SyncEvent_CostBasicItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		try
		{
			fromDataSyncEvent = true;
			CostItem(logicPlayer, eventPod.dicParams, eventPod.reason, eventPod.reasonArg);
		}
		finally
		{
			fromDataSyncEvent = false;
		}
	}

	public void SyncEvent_IncItemDebts(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (KeyValuePair<int, int> dicParam in eventPod.dicParams)
		{
			IncItemDebts(logicPlayer, dicParam.Key, dicParam.Value, notify: false);
		}
	}

	public void SyncEvent_DecItemDebts(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (KeyValuePair<int, int> dicParam in eventPod.dicParams)
		{
			DecItemDebts(logicPlayer, dicParam.Key, dicParam.Value, notify: false);
		}
	}

	public void SyncEvent_UpdateItems(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		bool flag = false;
		foreach (ItemPOD item in eventPod.items)
		{
			if (logicPlayer.items.TryGetValue(item.id, out var value))
			{
				value.SyncData(item);
			}
			else
			{
				value = new LogicItemData(item);
				logicPlayer.items.set_Item(value.id, value);
			}
			if (value.id == logicPlayer.quickBarItemId)
			{
				flag = true;
			}
		}
		if (flag)
		{
			TriggerPortableNewPartsEffect(logicPlayer, logicPlayer.quickBarItem);
		}
	}

	public void SyncEvent_UpdateItemCdInfo(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (KeyValuePair<int, long> dicIntLongParam in eventPod.dicIntLongParams)
		{
			logicPlayer.itemCdInfo.set_Item(dicIntLongParam.Key, dicIntLongParam.Value);
		}
	}

	public void SyncEvent_UseItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		CostItemPOD costItemPOD = eventPod.costItems.get_Item(0);
		ExecLevelService(logicPlayer, costItemPOD.cid, costItemPOD.num);
		LogicItemData quickBarItem = logicPlayer.quickBarItem;
		if (quickBarItem != null && quickBarItem.cid == costItemPOD.cid)
		{
			TriggerPortableUseEffect(logicPlayer, quickBarItem);
		}
	}

	public void SyncEvent_UseEffectItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		TriggerEffectItem(logicPlayer, eventPod.dicParams);
	}

	public void SyncEvent_UpdateQuickBarItem(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		long num = eventPod.longParams.get_Item(0);
		if (logicPlayer.quickBarItemId != num)
		{
			LogicItemData quickBarItem = logicPlayer.quickBarItem;
			logicPlayer.quickBarItemId = num;
			logicPlayer.quickBarItem = logicPlayer.items.GetValueOrDefault(num);
			if (quickBarItem != null)
			{
				TriggerPortableRemoveEffect(logicPlayer, quickBarItem);
			}
			if (logicPlayer.quickBarItem != null)
			{
				TriggerPortableAddEffect(logicPlayer, logicPlayer.quickBarItem);
			}
		}
	}

	public int CountItemByType(LogicPlayer player, int type, int subType, int quality, int star)
	{
		int num = 0;
		if (type == -1 || type == 1)
		{
			foreach (KeyValuePair<int, int> basicItem in player.basicItems)
			{
				CfgItem cfgItem = TableCenter.item.Get(basicItem.Key);
				if ((type == -1 || cfgItem.Type == (ItemType)type) && (subType == -1 || cfgItem.SubType == subType) && (quality == -1 || cfgItem.Quality >= quality) && (star == -1 || cfgItem.InitialStar >= star))
				{
					num += basicItem.Value;
				}
			}
		}
		if (type == -1 || type != 1)
		{
			foreach (LogicItemData value in player.items.Values)
			{
				if ((type != -1 && value.cfg.Type != (ItemType)type) || (subType != -1 && value.cfg.SubType != subType) || (quality != -1 && value.cfg.Quality < quality))
				{
					continue;
				}
				if (value.equipmentData != null)
				{
					if (star != -1 && value.equipmentData.star < star)
					{
						continue;
					}
				}
				else if (star != -1 && value.cfg.InitialStar < star)
				{
					continue;
				}
				num++;
			}
		}
		return num;
	}

	public int GetItemCount(LogicPlayer logicPlayer, int itemCid, bool includeExpired = false)
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		if (cfgItem == null)
		{
			return 0;
		}
		if (cfgItem.Type == ItemType.Basic)
		{
			return logicPlayer.basicItems.GetValueOrDefault(cfgItem.Id, 0);
		}
		int num = 0;
		foreach (LogicItemData value in logicPlayer.items.Values)
		{
			if (value.cid == itemCid && (!value.IsExpired || includeExpired))
			{
				num += value.num;
			}
		}
		return num;
	}

	public int GetItemCount(LogicPlayer logicPlayer, long itemId, bool includeExpired, out int itemCid)
	{
		if (itemId > int.MaxValue)
		{
			if (!logicPlayer.items.TryGetValue(itemId, out var value))
			{
				itemCid = 0;
				return 0;
			}
			itemCid = value.cid;
		}
		else
		{
			itemCid = (int)itemId;
		}
		return GetItemCount(logicPlayer, itemCid, includeExpired);
	}

	public int GetItemCount(LogicPlayer logicPlayer, long itemId, bool includeExpired = false)
	{
		int itemCid;
		return GetItemCount(logicPlayer, itemId, includeExpired, out itemCid);
	}

	public bool HasEnoughItem(LogicPlayer logicPlayer, int itemCid, int num)
	{
		if (num < 0)
		{
			throw new ArgumentException($"num < 0, heroCid{itemCid}, num: {num}");
		}
		if (num == 0)
		{
			return true;
		}
		return GetItemCount(logicPlayer, itemCid) >= num;
	}

	public bool HasEnoughItems(LogicPlayer logicPlayer, IReadOnlyList<int> items)
	{
		if (items.Count == 0)
		{
			return true;
		}
		Dictionary<int, int> dictionary = dictionaryPool.Get();
		try
		{
			IntListToDictionary(items, dictionary);
			return HasEnoughItems(logicPlayer, dictionary);
		}
		finally
		{
			dictionaryPool.Put(dictionary);
		}
	}

	public bool HasEnoughItems(LogicPlayer logicPlayer, Dictionary<int, int> items)
	{
		if (items.Count == 0)
		{
			return true;
		}
		foreach (KeyValuePair<int, int> item in items)
		{
			int key = item.Key;
			int value = item.Value;
			if (value < 0)
			{
				throw new ArgumentException($"num < 0, heroCid{key}, num: {value}");
			}
			if (value != 0 && !HasEnoughItem(logicPlayer, key, value))
			{
				return false;
			}
		}
		return true;
	}

	public void AddItem(LogicPlayer logicPlayer, int itemCid, int num, int reasonId, int reasonArg = 0)
	{
		Dictionary<int, int> dictionary = dictionaryPool.Get();
		try
		{
			dictionary.set_Item(itemCid, num);
			AddItem(logicPlayer, dictionary, reasonId, reasonArg);
		}
		finally
		{
			dictionaryPool.Put(dictionary);
		}
	}

	public void AddItem(LogicPlayer logicPlayer, IReadOnlyList<int> items, int reasonId, int reasonArg = 0)
	{
		Dictionary<int, int> dictionary = dictionaryPool.Get();
		try
		{
			IntListToDictionary(items, dictionary);
			AddItem(logicPlayer, dictionary, reasonId, reasonArg);
		}
		finally
		{
			dictionaryPool.Put(dictionary);
		}
	}

	public void AddItem(LogicPlayer logicPlayer, Dictionary<int, int> items, int reasonId, int reasonArg = 0)
	{
		if (items.Count == 0)
		{
			return;
		}
		if (items.Count > 1000)
		{
			throw new ArgumentException();
		}
		Dictionary<int, int> dictionary = dictionaryPool.Get();
		List<LogicItemData> list = itemListPool.Get();
		Dictionary<int, int> dictionary2 = dictionaryPool.Get();
		try
		{
			foreach (KeyValuePair<int, int> item in items)
			{
				int key = item.Key;
				int value = item.Value;
				if (value < 0)
				{
					throw new ArgumentException($"num < 0, heroCid{key}, num: {value}");
				}
				if (value == 0)
				{
					continue;
				}
				CfgItem cfgItem = TableCenter.item.Get(key);
				if (cfgItem == null)
				{
					continue;
				}
				if (cfgItem.Type == ItemType.Basic)
				{
					int num = AddBasicItem(logicPlayer, cfgItem, value);
					if (num != 0)
					{
						dictionary.set_Item(key, num);
					}
					continue;
				}
				if (cfgItem.Type == ItemType.EffectProp)
				{
					dictionary2.set_Item(key, value);
					continue;
				}
				for (int i = 0; i < value; i++)
				{
					LogicItemData logicItemData = LogicItemData.Create(cfgItem);
					logicPlayer.items.set_Item(logicItemData.id, logicItemData);
					list.Add(logicItemData);
				}
			}
			if (!fromDataSyncEvent)
			{
				SyncAddItemToGameServer(logicPlayer, dictionary, list, dictionary2, reasonId, reasonArg);
			}
			TriggerEffectItem(logicPlayer, dictionary2);
		}
		finally
		{
			dictionaryPool.Put(dictionary);
			dictionaryPool.Put(dictionary2);
			itemListPool.Put(list);
		}
	}

	public void AddItemDirect(LogicPlayer logicPlayer, List<LogicItemData> items, int reason, int reasonArg = 0)
	{
		if (items.Count == 0)
		{
			return;
		}
		if (items.Count > 1000)
		{
			throw new ArgumentException();
		}
		foreach (LogicItemData item in items)
		{
			if (logicPlayer.items.ContainsKey(item.id))
			{
				throw new ArgumentException($"item already exits, id {item.id}, cid {item.cid}");
			}
		}
		foreach (LogicItemData item2 in items)
		{
			logicPlayer.items.set_Item(item2.id, item2);
		}
		if (!fromDataSyncEvent)
		{
			SyncAddItemToGameServer(logicPlayer, null, items, null, reason, reasonArg);
		}
	}

	private static void SyncAddItemToGameServer(LogicPlayer logicPlayer, Dictionary<int, int> basicItemDeltaMap, List<LogicItemData> addedItems, Dictionary<int, int> addedEffectItems, int reasonId, int reasonArg)
	{
		if (basicItemDeltaMap != null && basicItemDeltaMap.Count > 0)
		{
			DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
			{
				type = DataSyncType.AddBasicItem,
				reason = reasonId,
				reasonArg = reasonArg
			};
			dataSyncEventPOD.dicParams.AddRange(basicItemDeltaMap);
			LogicDataSyncModule.Instance.Push(logicPlayer, dataSyncEventPOD);
		}
		if (addedItems != null && addedItems.Count > 0)
		{
			DataSyncEventPOD dataSyncEventPOD2 = new DataSyncEventPOD
			{
				type = DataSyncType.AddItem,
				reason = reasonId,
				reasonArg = reasonArg
			};
			foreach (LogicItemData addedItem in addedItems)
			{
				dataSyncEventPOD2.items.Add(addedItem.GeneratePOD());
			}
			LogicDataSyncModule.Instance.Push(logicPlayer, dataSyncEventPOD2);
		}
		if (addedEffectItems != null && addedEffectItems.Count > 0)
		{
			DataSyncEventPOD dataSyncEventPOD3 = new DataSyncEventPOD
			{
				type = DataSyncType.UseEffectItem,
				reason = reasonId,
				reasonArg = reasonArg
			};
			dataSyncEventPOD3.dicParams.AddRange(addedEffectItems);
			LogicDataSyncModule.Instance.Push(logicPlayer, dataSyncEventPOD3);
		}
	}

	public void CostItem(LogicPlayer logicPlayer, int itemCid, int num, int reasonId, int reasonArg = 0)
	{
		Dictionary<int, int> dictionary = dictionaryPool.Get();
		try
		{
			dictionary.set_Item(itemCid, num);
			CostItem(logicPlayer, dictionary, reasonId, reasonArg);
		}
		finally
		{
			dictionaryPool.Put(dictionary);
		}
	}

	public void CostItem(LogicPlayer logicPlayer, IReadOnlyList<int> items, int reasonId, int reasonArg = 0)
	{
		Dictionary<int, int> dictionary = dictionaryPool.Get();
		try
		{
			IntListToDictionary(items, dictionary);
			CostItem(logicPlayer, dictionary, reasonId, reasonArg);
		}
		finally
		{
			dictionaryPool.Put(dictionary);
		}
	}

	public void CostItem(LogicPlayer logicPlayer, Dictionary<int, int> items, int reasonId, int reasonArg = 0)
	{
		Dictionary<int, int> dictionary = dictionaryPool.Get();
		List<LogicItemData> list = itemListPool.Get();
		try
		{
			foreach (KeyValuePair<int, int> item in items)
			{
				int key = item.Key;
				int value = item.Value;
				if (value < 0)
				{
					throw new ArgumentException($"num < 0, heroCid{key}, num: {value}");
				}
				if (value == 0)
				{
					continue;
				}
				CfgItem cfgItem = TableCenter.item.Get(key);
				if (cfgItem == null)
				{
					continue;
				}
				if (cfgItem.Type == ItemType.Basic)
				{
					int num = CostBasicItem(logicPlayer, cfgItem, value);
					if (num != 0)
					{
						dictionary.set_Item(key, num);
					}
				}
				else
				{
					LogicLog.LogFatal("唯一道具只能通过id扣除，不能通过cid扣除: " + key);
				}
			}
			if (!fromDataSyncEvent)
			{
				SyncCostItemToGameServer(logicPlayer, dictionary, reasonId, reasonArg);
			}
		}
		finally
		{
			dictionaryPool.Put(dictionary);
			itemListPool.Put(list);
		}
	}

	private void SyncCostItemToGameServer(LogicPlayer logicPlayer, Dictionary<int, int> basicItemDeltaMap, int reasonId, int reasonArg)
	{
		if (basicItemDeltaMap.Count > 0)
		{
			DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
			{
				type = DataSyncType.CostBasicItem,
				reason = reasonId,
				reasonArg = reasonArg
			};
			dataSyncEventPOD.dicParams.AddRange(basicItemDeltaMap);
			LogicDataSyncModule.Instance.Push(logicPlayer, dataSyncEventPOD);
		}
	}

	public void RemoveItems(LogicPlayer logicPlayer, List<LogicItemData> items, int reasonId, int reasonArg = 0)
	{
		HashSet<LogicItemData> hashSet = itemSetPool.Get();
		foreach (LogicItemData item in items)
		{
			if (logicPlayer.items.Remove(item.id, out var _))
			{
				hashSet.Add(item);
			}
		}
		if (!fromDataSyncEvent)
		{
			SyncRemoveItemToGameServer(logicPlayer, hashSet, reasonId, reasonArg);
		}
		itemSetPool.Put(hashSet);
	}

	private static void SyncRemoveItemToGameServer(LogicPlayer logicPlayer, HashSet<LogicItemData> removedItems, int reasonId, int reasonArg)
	{
		if (removedItems.Count <= 0)
		{
			return;
		}
		DataSyncEventPOD dataSyncEventPOD = new DataSyncEventPOD
		{
			type = DataSyncType.DelItem,
			reason = reasonId,
			reasonArg = reasonArg
		};
		foreach (LogicItemData removedItem in removedItems)
		{
			CostItemPOD item = new CostItemPOD(removedItem.id, removedItem.cid, 0);
			dataSyncEventPOD.costItems.Add(item);
		}
		LogicDataSyncModule.Instance.Push(logicPlayer, dataSyncEventPOD);
	}

	private int AddBasicItem(LogicPlayer logicPlayer, CfgItem cfgItem, int num)
	{
		if (num < 0)
		{
			throw new ArgumentException($"num < 0, heroCid{cfgItem.Id}, num: {num}");
		}
		if (num == 0)
		{
			return 0;
		}
		if (cfgItem.Id == 3)
		{
			throw new Exception("can't add paypoint virtual item");
		}
		int valueOrDefault = logicPlayer.itemDebts.GetValueOrDefault(cfgItem.Id, 0);
		if (valueOrDefault > 0)
		{
			if (valueOrDefault >= num)
			{
				DecItemDebts(logicPlayer, cfgItem.Id, num, notify: true);
				num = 0;
			}
			else
			{
				DecItemDebts(logicPlayer, cfgItem.Id, valueOrDefault, notify: true);
				num -= valueOrDefault;
			}
		}
		if (num == 0)
		{
			return 0;
		}
		int max;
		if (fromDataSyncEvent)
		{
			max = int.MaxValue;
		}
		else
		{
			max = ((cfgItem.MaxNum == 0) ? int.MaxValue : cfgItem.MaxNum);
		}
		int valueOrDefault2 = logicPlayer.basicItems.GetValueOrDefault(cfgItem.Id, 0);
		int num2 = SumAndClamp(valueOrDefault2, num, 0, max);
		if (num2 <= valueOrDefault2)
		{
			return 0;
		}
		logicPlayer.basicItems.set_Item(cfgItem.Id, num2);
		return num2 - valueOrDefault2;
	}

	private int CostBasicItem(LogicPlayer logicPlayer, CfgItem cfgItem, int num)
	{
		if (num < 0)
		{
			throw new ArgumentException($"num < 0, heroCid{cfgItem.Id}, num: {num}");
		}
		if (num == 0)
		{
			return 0;
		}
		if (cfgItem.Id == 3)
		{
			throw new Exception("can't cost paypoint virtual item");
		}
		int valueOrDefault = logicPlayer.basicItems.GetValueOrDefault(cfgItem.Id, 0);
		int num2 = SumAndClamp(valueOrDefault, -num);
		int num3;
		if (num2 < 0)
		{
			if (fromDataSyncEvent)
			{
				IncItemDebts(logicPlayer, cfgItem.Id, -num2, notify: true);
			}
			else
			{
				LogicLog.Log($"num overflow, cid {cfgItem.Id}, num: {num}");
			}
			num3 = 0;
		}
		else
		{
			num3 = num2;
		}
		if (num3 >= valueOrDefault)
		{
			return 0;
		}
		logicPlayer.basicItems.set_Item(cfgItem.Id, num3);
		return valueOrDefault - num3;
	}

	private int IncItemDebts(LogicPlayer logicPlayer, int cid, int num, bool notify)
	{
		if (num < 0)
		{
			throw new ArgumentException($"num < 0, heroCid{cid}, num: {num}");
		}
		if (num == 0)
		{
			return 0;
		}
		int valueOrDefault = logicPlayer.itemDebts.GetValueOrDefault(cid, 0);
		int num2 = SumAndClamp(valueOrDefault, num, 0, int.MaxValue);
		if (num2 <= valueOrDefault)
		{
			return 0;
		}
		logicPlayer.itemDebts.set_Item(cid, num2);
		int num3 = num2 - valueOrDefault;
		if (notify)
		{
			PushItemDebtsEvent(logicPlayer, DataSyncType.IncItemDebts, cid, num3);
		}
		return num3;
	}

	private int DecItemDebts(LogicPlayer logicPlayer, int cid, int num, bool notify)
	{
		if (num < 0)
		{
			throw new ArgumentException($"num < 0, heroCid{cid}, num: {num}");
		}
		if (num == 0)
		{
			return 0;
		}
		int valueOrDefault = logicPlayer.itemDebts.GetValueOrDefault(cid, 0);
		int num2 = SumAndClamp(valueOrDefault, -num, 0, int.MaxValue);
		if (num2 >= valueOrDefault)
		{
			return 0;
		}
		logicPlayer.itemDebts.set_Item(cid, num2);
		int num3 = valueOrDefault - num2;
		if (notify)
		{
			PushItemDebtsEvent(logicPlayer, DataSyncType.DecItemDebts, cid, num3);
		}
		return num3;
	}

	private void PushItemDebtsEvent(LogicPlayer logicPlayer, DataSyncType type, int cid, int delta)
	{
		if (delta > 0)
		{
			LogicDataSyncModule.Instance.Push(logicPlayer, new DataSyncEventPOD
			{
				type = type,
				dicParams = { { cid, delta } }
			});
		}
	}

	private static int SumAndClamp(int value, int delta)
	{
		return (int)Math.Clamp((long)value + (long)delta, 2147483647L, 2147483647L);
	}

	private static int SumAndClamp(int value, int delta, int min, int max)
	{
		if (min > max)
		{
			throw new ArgumentException($"min: {min}, max: {max}");
		}
		return (int)Math.Clamp((long)value + (long)delta, min, max);
	}

	private static void IntListToDictionary(IReadOnlyList<int> list, Dictionary<int, int> dic)
	{
		for (int i = 0; i < list.Count - 1; i += 2)
		{
			int num = list.get_Item(i);
			int num2 = list.get_Item(i + 1);
			if (num2 < 0)
			{
				throw new ArgumentException($"num < 0, heroCid{num}, num: {num2}");
			}
			if (num2 != 0)
			{
				dic.set_Item(num, dic.GetValueOrDefault(num, 0) + num2);
			}
		}
	}

	private void TriggerEffectItem(LogicPlayer logicPlayer, Dictionary<int, int> effectItems)
	{
		if (effectItems.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, int> effectItem in effectItems)
		{
			int key = effectItem.Key;
			int value = effectItem.Value;
			ExecLevelService(logicPlayer, key, value);
		}
	}

	private static void ExecLevelService(LogicPlayer logicPlayer, int itemId, int num)
	{
		int num2 = TableCenter.item.Get(itemId)?.ItemEffectID ?? 0;
		if (num2 != 0)
		{
			CfgSystemEffect cfgSystemEffect = TableCenter.systemEffect.Get(num2);
			if (cfgSystemEffect.Type == 109)
			{
				LevelServiceModule.TriggerSystemServices(logicPlayer, cfgSystemEffect.Params);
			}
		}
	}

	public void TriggerPortableAddEffect(LogicPlayer logicPlayer, LogicItemData itemData)
	{
		if (itemData == null || itemData.cfg.Type != ItemType.Portable)
		{
			return;
		}
		LevelServiceModule.TriggerSystemServices(logicPlayer, itemData.cfg.AddService);
		foreach (int part in itemData.portableData.parts)
		{
			CfgPortablePart cfgByItemIdAndPartId = TableCenter.portablePart.GetCfgByItemIdAndPartId(itemData.cid, part);
			if (cfgByItemIdAndPartId != null)
			{
				logicPlayer.triggeringParts.Add(part);
				LevelServiceModule.TriggerSystemServices(logicPlayer, cfgByItemIdAndPartId.AddService);
			}
		}
	}

	public void TriggerPortableNewPartsEffect(LogicPlayer logicPlayer, LogicItemData itemData)
	{
		if (itemData == null || itemData.cfg.Type != ItemType.Portable)
		{
			return;
		}
		foreach (int part in itemData.portableData.parts)
		{
			if (!logicPlayer.triggeringParts.Contains(part))
			{
				CfgPortablePart cfgByItemIdAndPartId = TableCenter.portablePart.GetCfgByItemIdAndPartId(itemData.cid, part);
				if (cfgByItemIdAndPartId != null)
				{
					logicPlayer.triggeringParts.Add(part);
					LevelServiceModule.TriggerSystemServices(logicPlayer, cfgByItemIdAndPartId.AddService);
				}
			}
		}
	}

	public void TriggerPortableRemoveEffect(LogicPlayer logicPlayer, LogicItemData itemData)
	{
		if (itemData == null || itemData.cfg.Type != ItemType.Portable)
		{
			return;
		}
		LevelServiceModule.TriggerSystemServices(logicPlayer, itemData.cfg.RemoveService);
		foreach (int part in itemData.portableData.parts)
		{
			if (logicPlayer.triggeringParts.Remove(part))
			{
				CfgPortablePart cfgByItemIdAndPartId = TableCenter.portablePart.GetCfgByItemIdAndPartId(itemData.cid, part);
				LevelServiceModule.TriggerSystemServices(logicPlayer, cfgByItemIdAndPartId.RemoveService);
			}
		}
	}

	public void TriggerPortableUseEffect(LogicPlayer logicPlayer, LogicItemData itemData)
	{
		if (itemData == null || itemData.cfg.Type != ItemType.Portable)
		{
			return;
		}
		foreach (int part in itemData.portableData.parts)
		{
			CfgPortablePart cfgByItemIdAndPartId = TableCenter.portablePart.GetCfgByItemIdAndPartId(itemData.cid, part);
			if (cfgByItemIdAndPartId != null)
			{
				LevelServiceModule.TriggerSystemServices(logicPlayer, cfgByItemIdAndPartId.UseService);
			}
		}
	}
}
