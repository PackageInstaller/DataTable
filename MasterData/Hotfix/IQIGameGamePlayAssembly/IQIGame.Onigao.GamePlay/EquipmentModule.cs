using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class EquipmentModule : Singleton<EquipmentModule>, CNetEquip, INetClientModule
{
	private ItemEquipmentData _currentCheckEquip;

	public static CNetEquip NetCore => Singleton<EquipmentModule>.Instance;

	private EquipmentModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.equipSkins = playerPOD.equipSkins;
		InitRedDot();
		MsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, ItemChangeRedDot);
		MsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	public void ClearModule()
	{
		GameDataCenter.PlayerData.equipSkins = null;
		MsgDispatcher.RemoveListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, ItemChangeRedDot);
		MsgDispatcher.RemoveListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetEquip.SC_notifySkinActive(ISession session, int skinCid)
	{
		List<int> equipSkins = GameDataCenter.PlayerData.equipSkins;
		if (!equipSkins.Contains(skinCid))
		{
			equipSkins.Add(skinCid);
		}
	}

	public bool IsHasEquipSkin(int cid)
	{
		return GameDataCenter.PlayerData.equipSkins?.Contains(cid) ?? false;
	}

	private bool CalcReUpStarLvCosts(ItemEquipmentData equipData, ref Dictionary<int, int> ret)
	{
		if (equipData.level == 1 && equipData.star == 1 && equipData.exp == 0)
		{
			return false;
		}
		if (ret == null)
		{
			ret = new Dictionary<int, int>(4);
		}
		for (int i = 1; i < equipData.star; i++)
		{
			CfgEquipStar cfg = TableCenter.equipStar.GetCfg(equipData.cid, i);
			if (cfg != null)
			{
				int j = 0;
				for (int count = cfg.CostItems.Count; j < count; j += APIUIEquip.OneCostItemCount)
				{
					ret.TryGetValue(cfg.CostItems.get_Item(j), out var value);
					value += cfg.CostItems.get_Item(j + 1);
					ret.set_Item(cfg.CostItems.get_Item(j), value);
				}
				if (cfg.CostBasicEquipNum > 0)
				{
					ret.TryGetValue(equipData.cid, out var value2);
					ret.set_Item(equipData.cid, value2 + cfg.CostBasicEquipNum);
				}
			}
		}
		int num = equipData.exp;
		for (int k = 1; k < equipData.level; k++)
		{
			CfgEquipLevel cfgEquipLevel = TableCenter.equipLevel.Get(k);
			num += cfgEquipLevel.NextExp;
		}
		if (num > 0)
		{
			IReadOnlyList<int> upLvCostMoney = APIUIEquip.UpLvCostMoney;
			if (upLvCostMoney.Count == APIUIEquip.OneCostItemCount)
			{
				ret.TryGetValue(upLvCostMoney.get_Item(0), out var value3);
				value3 += upLvCostMoney.get_Item(1) * num;
				ret.set_Item(upLvCostMoney.get_Item(0), value3);
			}
			IReadOnlyList<int> upLvCostItems = APIUIEquip.UpLvCostItems;
			int num2 = (upLvCostItems.Count / APIUIEquip.OneCostItemCount - 1) * APIUIEquip.OneCostItemCount;
			if (num2 >= 0)
			{
				int num3 = 0;
				while (num > 0 && num2 >= 0)
				{
					num3 = upLvCostItems.get_Item(num2 + 1);
					if (num3 <= 0)
					{
						num2 -= APIUIEquip.OneCostItemCount;
						continue;
					}
					if (num3 > num)
					{
						num2 -= APIUIEquip.OneCostItemCount;
						continue;
					}
					int num4 = num / num3;
					num -= num3 * num4;
					ret.TryGetValue(upLvCostItems.get_Item(num2), out var value4);
					value4 += num4;
					ret.set_Item(upLvCostItems.get_Item(num2), value4);
				}
			}
		}
		return true;
	}

	public Dictionary<int, int> CalcRebornCosts(ItemEquipmentData equipItem)
	{
		Dictionary<int, int> ret = null;
		if (!CalcReUpStarLvCosts(equipItem, ref ret))
		{
			return null;
		}
		return ret;
	}

	private void CalcDecomposeCosts(ItemEquipmentData equipItem, ref Dictionary<int, int> ret)
	{
		CalcReUpStarLvCosts(equipItem, ref ret);
		if (ret == null)
		{
			ret = new Dictionary<int, int>();
		}
		ret.TryGetValue(equipItem.cid, out var value);
		ret.Remove(equipItem.cid);
		value++;
		IReadOnlyList<int> decomposeReward = equipItem.cfgData.DecomposeReward;
		for (int i = 0; i < decomposeReward.Count; i += 2)
		{
			ret.TryGetValue(decomposeReward.get_Item(i), out var value2);
			value2 += decomposeReward.get_Item(i + 1) * value;
			ret.set_Item(decomposeReward.get_Item(i), value2);
		}
	}

	public void CalcDecomposeCosts(List<long> equipIds, ref Dictionary<int, int> ret)
	{
		if (equipIds == null || equipIds.Count == 0)
		{
			return;
		}
		if (ret == null)
		{
			ret = new Dictionary<int, int>(8);
		}
		foreach (long equipId in equipIds)
		{
			if (Singleton<ItemModule>.Instance.GetItemById(equipId) is ItemEquipmentData equipItem)
			{
				CalcDecomposeCosts(equipItem, ref ret);
			}
		}
	}

	public bool CheckCanLevelUp(ItemEquipmentData equipment)
	{
		if (equipment.level >= equipment.maxLv)
		{
			return false;
		}
		int num = TableCenter.equipLevel.Get(equipment.level).NextExp - equipment.exp;
		if (num <= 0)
		{
			return false;
		}
		long num2 = 0L;
		int num3 = 0;
		IReadOnlyList<int> upLvCostItems = APIUIEquip.UpLvCostItems;
		for (int i = 0; i + 1 < upLvCostItems.Count; i += APIUIEquip.OneCostItemCount)
		{
			int num4 = upLvCostItems.get_Item(i + 1);
			int num5 = Singleton<ItemModule>.Instance.GetNum(upLvCostItems.get_Item(i));
			if (num4 > 0 && num5 > 0)
			{
				int num6 = Math.Min(num5, (num - 1) / num4);
				int num7 = num6 * num4;
				num2 += num7;
				num -= num7;
				if (num3 == 0 && num6 < num5)
				{
					num3 = num4;
				}
			}
		}
		if (num3 == 0)
		{
			return false;
		}
		num2 += num3;
		long num8 = num2 * APIUIEquip.UpLvCostMoney.get_Item(1);
		return Singleton<ItemModule>.Instance.GetNum(APIUIEquip.UpLvCostMoney.get_Item(0)) >= num8;
	}

	private bool FilterCostItem(ItemData item)
	{
		if (item == null)
		{
			return false;
		}
		if (item is ItemEquipmentData { level: <=1, star: <=1 } itemEquipmentData)
		{
			if (!itemEquipmentData.isLock && itemEquipmentData.currWearer == null)
			{
				return itemEquipmentData != _currentCheckEquip;
			}
			return false;
		}
		return false;
	}

	public bool CheckCanStarUpLvCosts(ItemEquipmentData equipment)
	{
		CfgEquipStar cfgStar = equipment.cfgStar;
		if (equipment.star >= equipment.maxStar)
		{
			return false;
		}
		if (cfgStar.CostBasicEquipNum > 0)
		{
			_currentCheckEquip = equipment;
			int num = Singleton<ItemModule>.Instance.GetNum(equipment.cid, FilterCostItem);
			_currentCheckEquip = null;
			if (num < cfgStar.CostBasicEquipNum)
			{
				return false;
			}
		}
		int num2 = -1;
		int i = 0;
		for (int count = cfgStar.CostItems.Count; i < count; i += APIUIEquip.OneCostItemCount)
		{
			CfgItem cfgItem = TableCenter.item.Get(cfgStar.CostItems.get_Item(i));
			if (cfgItem != null && cfgItem.Type == ItemType.Basic)
			{
				num2 = i;
			}
		}
		if (num2 >= 0)
		{
			int cid = cfgStar.CostItems.get_Item(num2);
			int num3 = cfgStar.CostItems.get_Item(num2 + 1);
			if (Singleton<ItemModule>.Instance.GetNum(cid) < num3)
			{
				return false;
			}
		}
		return true;
	}

	private void InitRedDot()
	{
		foreach (ItemEquipmentData value in GameDataCenter.PlayerData.item.equips.Values)
		{
			AddOneEquipmentRedDot(value);
			RefreshOneEquipmentRedDot(value);
		}
	}

	public void RefreshEquipmentRedDot()
	{
		foreach (ItemEquipmentData value in GameDataCenter.PlayerData.item.equips.Values)
		{
			RefreshOneEquipmentRedDot(value);
		}
	}

	private void RefreshOneEquipmentRedDot(ItemEquipmentData equipment)
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(10012) && equipment.cfgData.Quality >= 5)
		{
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.EquipmentUpdate, equipment.id, CheckCanLevelUp(equipment) ? 1 : 0);
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.EquipmentUpStar, equipment.id, CheckCanStarUpLvCosts(equipment) ? 1 : 0);
		}
	}

	private void RefreshEquipmentRedDotByCid(int cid)
	{
		List<ItemEquipmentData> list = ListPool<ItemEquipmentData>.Get();
		GameDataCenter.PlayerData.item.GetEquipList(cid, list);
		foreach (ItemEquipmentData item in list)
		{
			RefreshOneEquipmentRedDot(item);
		}
		ListPool<ItemEquipmentData>.Put(list);
	}

	private void AddOneEquipmentRedDot(ItemEquipmentData equipment)
	{
		if (equipment.cfgData.Quality >= 5)
		{
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.EquipmentItem, equipment.id, 0L);
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.EquipmentUpdate, equipment.id, equipment.id);
			Singleton<RedDotManager>.Instance.AddNode(RedDotId.EquipmentUpStar, equipment.id, equipment.id);
		}
	}

	private void ItemChangeRedDot(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (itemData.cid == APIUIEquip.UpLvCostMoney.get_Item(0))
		{
			RefreshEquipmentRedDot();
			return;
		}
		for (int i = 0; i < APIUIEquip.UpLvCostItems.Count; i += APIUIEquip.OneCostItemCount)
		{
			if (itemData.cid == APIUIEquip.UpLvCostItems.get_Item(i))
			{
				RefreshEquipmentRedDot();
				return;
			}
		}
		if (itemData.cfgData.Type == ItemType.Equip)
		{
			switch (itemChangeType)
			{
			case ItemChangeType.Add:
				AddOneEquipmentRedDot(itemData as ItemEquipmentData);
				break;
			case ItemChangeType.Remove:
				Singleton<RedDotManager>.Instance.RemoveNode(10040, itemData.id);
				break;
			}
			RefreshEquipmentRedDotByCid(itemData.cid);
		}
	}

	private void CheckFuncOpen(int functionType)
	{
		if (functionType == 10012)
		{
			RefreshEquipmentRedDot();
		}
	}
}
