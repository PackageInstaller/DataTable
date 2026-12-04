using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ItemModuleData
{
	public Dictionary<int, long> itemCdInfo;

	public Dictionary<long, ItemData> items { get; private set; }

	public Dictionary<long, ItemEquipmentData> equips { get; private set; }

	protected Dictionary<int, int> itemDebts { get; private set; }

	protected Dictionary<int, int> exchangeRecords { get; private set; }

	public ItemModuleData(PlayerPOD playerPOD)
	{
		itemDebts = playerPOD.itemDebts;
		itemCdInfo = playerPOD.itemCdInfo;
		exchangeRecords = playerPOD.exchangeRecords;
		items = new Dictionary<long, ItemData>(32);
		equips = new Dictionary<long, ItemEquipmentData>(32);
		foreach (KeyValuePair<int, int> basicItem in playerPOD.basicItems)
		{
			AddItem(ItemData.ConvertFromBasicItem(basicItem.Key, basicItem.Value));
		}
		foreach (ItemPOD item in playerPOD.items)
		{
			AddItem(ItemData.ConvertFromPOD(item));
			PODPool<ItemPOD>.Put(item);
		}
	}

	public void AddItem(ItemData itemData)
	{
		if (items.ContainsKey(itemData.id))
		{
			LogGame.LogError($"item is exist id = {itemData.id}");
			return;
		}
		items.Add(itemData.id, itemData);
		if (itemData is ItemEquipmentData itemEquipmentData)
		{
			equips.Add(itemEquipmentData.id, itemEquipmentData);
		}
	}

	public bool IsContainsItem(long id)
	{
		return items.ContainsKey(id);
	}

	public bool TryGetItem(long id, out ItemData item)
	{
		return items.TryGetValue(id, out item);
	}

	public bool TryRemoveItem(long id, out ItemData item)
	{
		if (items.TryGetValue(id, out item))
		{
			if (item is ItemEquipmentData)
			{
				equips.Remove(item.id);
			}
			return items.Remove(id);
		}
		return false;
	}

	public void GetEquipList(List<ItemEquipmentData> outList, Func<ItemEquipmentData, bool> filter = null)
	{
		foreach (ItemEquipmentData value in equips.Values)
		{
			if (filter == null || filter(value))
			{
				outList.Add(value);
			}
		}
	}

	public void GetEquipList(int cid, List<ItemEquipmentData> outList, Func<ItemEquipmentData, bool> filter = null)
	{
		foreach (ItemEquipmentData value in equips.Values)
		{
			if (value.cid == cid && (filter == null || filter(value)))
			{
				outList.Add(value);
			}
		}
	}

	public void UpItemDebts(Dictionary<int, int> itemDebts)
	{
		if (itemDebts == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> itemDebt in itemDebts)
		{
			this.itemDebts.set_Item(itemDebt.Key, itemDebt.Value);
		}
	}

	public void UpItemCdInfo(Dictionary<int, long> itemCdInfo)
	{
		if (itemCdInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, long> item in itemCdInfo)
		{
			this.itemCdInfo.set_Item(item.Key, item.Value);
		}
	}

	public void Clear()
	{
		foreach (ItemData value in items.Values)
		{
			value.Put2Pool();
		}
		items.Clear();
		itemDebts = null;
		itemCdInfo = null;
		exchangeRecords = null;
		equips.Clear();
	}
}
