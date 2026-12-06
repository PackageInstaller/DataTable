using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class PackageSystem
{
	private Player _ownerPlayer;

	public static bool NewBuddyInfo;

	private List<ProtoData_Item> _listPlayerItem = new List<ProtoData_Item>();

	private List<Proto_Player_PortraitState> _listPortraitState = new List<Proto_Player_PortraitState>();

	private Dictionary<int, List<ProtoData_Item>> _dictSuit = new Dictionary<int, List<ProtoData_Item>>();

	private List<int> _listShowBuddyItem = new List<int>();

	private Dictionary<int, int> _dictShardBuddyConvert = new Dictionary<int, int>();

	private ProtoData_Item _tmpItem = new ProtoData_Item(1, 1);

	private List<int> itemChangeTypeList = new List<int>();

	public List<ProtoData_Item> ListPlayerItem => _listPlayerItem;

	public List<Proto_Player_PortraitState> ListPortraitState => _listPortraitState;

	public PackageSystem(Player owner)
	{
		_ownerPlayer = owner;
	}

	public void Dispose()
	{
		_ownerPlayer = null;
		_listPlayerItem.Clear();
		_listPlayerItem = null;
		_listPortraitState.Clear();
		_listPortraitState = null;
		foreach (List<ProtoData_Item> value in _dictSuit.Values)
		{
			value.Clear();
		}
		_dictSuit.Clear();
		_dictSuit = null;
	}

	public void Request_Package__selectOptionalGift(int cItemId, int num, List<int> _listItemId, Action<ProtoData_Item[]> finish = null)
	{
		string url = Proto_Package_selectOptionalGift.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package_selectOptionalGift proto, string errorOrText) =>
		{
			if (proto.RESULT == 1)
			{
				UpdateData_numIncrease(proto.DATA.AddItemList);
				UpdateData_numDecrease(proto.DATA.UseItemList);
				finish?.Invoke(proto.DATA.AddItemList);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, cItemId, num, _listItemId);
	}

	public void Request_Package__consume(int in_id, int in_num, Action<ProtoData_Item[]> finish = null, Action finish2 = null)
	{
		string url = Proto_Package_consume.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package_consume proto, string errorOrText) =>
		{
			if (proto.RESULT == 1)
			{
				List<ProtoData_Item> getItemList = new List<ProtoData_Item>();
				UpdateData_numIncrease(proto.DATA.AddItemList);
				UpdateData_numDecrease(proto.DATA.UseItemList);
				if (proto.DATA.character.portrait != null)
				{
					List<Proto_Player_PortraitState> list = new List<Proto_Player_PortraitState>();
					for (int i = 0; i < proto.DATA.character.portrait.Length; i++)
					{
						list.Add(new Proto_Player_PortraitState
						{
							id = proto.DATA.character.portrait[i],
							expire = 0L
						});
					}
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.AddPortraits(list.ToArray());
				}
				if (proto.DATA.portrait != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.AddPortraits(proto.DATA.portrait);
				}
				Singleton<PayManager>.Get().DealMonthCard(proto.DATA.mothlyCard, (ProtoData_Item[] rewars) =>
				{
					getItemList.AddRange(rewars);
				});
				Singleton<PayManager>.Get().DealPassport(proto.DATA.passport, (ProtoData_Item[] rewars) =>
				{
					getItemList.AddRange(rewars);
				});
				if (proto.DATA.AddItemList != null)
				{
					getItemList.AddRange(proto.DATA.AddItemList);
				}
				finish?.Invoke(getItemList.ToArray());
				finish2?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, DataMisc.GetItemUid(in_id), in_num, 0, 0);
	}

	public void Request_Package__consume_items(List<VecLongInt> in_list, Action<ProtoData_Item[]> finish = null)
	{
		string url = Proto_Package_consume_items.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package_consume_items proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA.Length != 0)
			{
				List<ProtoData_Item> list = new List<ProtoData_Item>();
				List<ProtoData_UseItem> list2 = new List<ProtoData_UseItem>();
				for (int i = 0; i < proto.DATA.Length; i++)
				{
					ProtoData_Package_useData protoData_Package_useData = proto.DATA[i];
					for (int j = 0; j < protoData_Package_useData.AddItemList.Length; j++)
					{
						long itemId = protoData_Package_useData.AddItemList[j].itemId;
						bool flag = true;
						for (int k = 0; k < list.Count; k++)
						{
							if (list.get_Item(k).itemId == itemId)
							{
								list.get_Item(k).itemNum += protoData_Package_useData.AddItemList[j].itemNum;
								flag = false;
								break;
							}
						}
						if (flag)
						{
							list.Add(protoData_Package_useData.AddItemList[j]);
						}
					}
					for (int l = 0; l < protoData_Package_useData.useItemList.Length; l++)
					{
						long itemId2 = protoData_Package_useData.useItemList[l].itemId;
						bool flag2 = true;
						for (int m = 0; m < list2.Count; m++)
						{
							if (list2.get_Item(m).itemId == itemId2)
							{
								list2.get_Item(m).itemNum += protoData_Package_useData.useItemList[l].itemNum;
								flag2 = false;
								break;
							}
						}
						if (flag2)
						{
							list2.Add(protoData_Package_useData.useItemList[l]);
						}
					}
				}
				ProtoData_Item[] array = new ProtoData_Item[list.Count];
				for (int n = 0; n < list.Count; n++)
				{
					array[n] = list.get_Item(n);
				}
				ProtoData_UseItem[] array2 = new ProtoData_UseItem[list2.Count];
				for (int num = 0; num < list2.Count; num++)
				{
					array2[num] = list2.get_Item(num);
				}
				UpdateData_numIncrease(array);
				UpdateData_numDecrease(array2);
				finish?.Invoke(array);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_list);
	}

	public void Request_Package__add(int in_id, int in_num, int in_star, int in_level, int in_entry = 0, Action finish = null)
	{
		string url = Proto_Package_add.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package_add proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				UpdateData_numIncrease(proto._GET_ITEMLIST);
				finish?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_id, in_num, in_star, in_level, in_entry);
	}

	public void Request_Package__addItems(List<VecInt2> in_list, Action finish = null)
	{
		string url = Proto_Package_add.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package_addItems proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				UpdateData_numIncrease(proto._GET_ITEMLIST);
				finish?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_list);
	}

	public void Request_Package__decompose(List<VecLongInt> in_list, Action<ProtoData_Item[]> finish = null)
	{
		string url = Proto_Package__decompose.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package__decompose proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				UpdateData_numIncrease(proto.DATA._GET_ITEMLIST);
				UpdateData_numDecrease(proto.DATA._USE_ITEMLIST);
				finish?.Invoke(proto.DATA._GET_ITEMLIST);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_list);
	}

	public void ProtoPhrase_itemList(ProtoData_Item[] in_items)
	{
		if (in_items == null)
		{
			return;
		}
		DataMisc.ClearDictItemId();
		_listPlayerItem.Clear();
		foreach (ProtoData_Item protoData_Item in in_items)
		{
			if (protoData_Item == null)
			{
				continue;
			}
			GameData_Item csv = protoData_Item.Csv;
			if (csv != null && csv.itemType != 4)
			{
				DataMisc.AddDictItemId(protoData_Item.itemId, protoData_Item.cItemId);
				if (!updateParamterItem(csv.itemType, protoData_Item.itemNum, csv.ID))
				{
					_listPlayerItem.Add(protoData_Item);
				}
			}
		}
		for (int j = 0; j < _listPlayerItem.Count; j++)
		{
			GameData_Item csv2 = _listPlayerItem.get_Item(j).Csv;
			if (csv2 == null || csv2.itemType != 103)
			{
				continue;
			}
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(csv2.ID);
			if (equipSuit != null)
			{
				if (!_dictSuit.ContainsKey(equipSuit.seat))
				{
					_dictSuit.Add(equipSuit.seat, new List<ProtoData_Item>());
				}
				_dictSuit.get_Item(equipSuit.seat).Add(_listPlayerItem.get_Item(j));
			}
		}
	}

	public void ProtoPhrase_netPlayerItemListAppend(ProtoData_Item[] in_items)
	{
		if (in_items == null)
		{
			return;
		}
		foreach (ProtoData_Item protoData_Item in in_items)
		{
			if (protoData_Item != null)
			{
				GameData_Item csv = protoData_Item.Csv;
				if (csv != null && csv.itemType != 4 && GetItem(protoData_Item.itemId) == null && !updateParamterItem(csv.itemType, protoData_Item.itemNum, csv.ID))
				{
					_listPlayerItem.Add(protoData_Item);
				}
			}
		}
	}

	public List<ProtoData_Item> GetSeatSuit(int seat)
	{
		List<ProtoData_Item> result = null;
		if (_dictSuit.ContainsKey(seat))
		{
			result = _dictSuit.get_Item(seat);
		}
		return result;
	}

	public void UpdateItem_lock(long in_itemId, int in_lock)
	{
		for (int i = 0; i < _listPlayerItem.Count; i++)
		{
			if (_listPlayerItem.get_Item(i).itemId == in_itemId)
			{
				_listPlayerItem.get_Item(i).locked = in_lock;
				break;
			}
		}
	}

	public ProtoData_Item GetItem(long in_itemId)
	{
		for (int i = 0; i < _listPlayerItem.Count; i++)
		{
			if (_listPlayerItem.get_Item(i).itemId == in_itemId)
			{
				return _listPlayerItem.get_Item(i);
			}
		}
		return null;
	}

	public List<ProtoData_Item> GetItemList(int in_itemId)
	{
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		for (int i = 0; i < _listPlayerItem.Count; i++)
		{
			if (_listPlayerItem.get_Item(i).cItemId == in_itemId)
			{
				list.Add(_listPlayerItem.get_Item(i));
			}
		}
		return list;
	}

	public ProtoData_Item GetItemOfCsvId(int in_itemCsvId)
	{
		for (int i = 0; i < _listPlayerItem.Count; i++)
		{
			if (_listPlayerItem.get_Item(i).CsvId() == in_itemCsvId)
			{
				return _listPlayerItem.get_Item(i);
			}
		}
		return null;
	}

	public void UpdatePortraitState(Proto_Player_PortraitState[] states)
	{
		if (states != null)
		{
			for (int i = 0; i < states.Length; i++)
			{
				_listPortraitState.Add(states[i]);
			}
		}
	}

	public void AddPortraits(int[] in_portraitIds)
	{
		if (in_portraitIds == null)
		{
			return;
		}
		for (int i = 0; i < in_portraitIds.Length; i++)
		{
			for (int j = 0; j < _listPortraitState.Count; j++)
			{
				if (_listPortraitState.get_Item(j).id != in_portraitIds[i])
				{
					_listPortraitState.Add(new Proto_Player_PortraitState
					{
						id = in_portraitIds[i],
						expire = 0L
					});
				}
			}
		}
	}

	public void AddPortraits(Proto_Player_PortraitState[] in_portraitIds)
	{
		if (in_portraitIds == null)
		{
			return;
		}
		for (int i = 0; i < in_portraitIds.Length; i++)
		{
			if (!_listPortraitState.Contains(in_portraitIds[i]))
			{
				_listPortraitState.Add(in_portraitIds[i]);
			}
		}
	}

	public int GetItemNumber(int in_csvId)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(in_csvId);
		if (data == null)
		{
			return 0;
		}
		if (!GetParamterItemNum(data.itemType, out var ot_num))
		{
			return _listPlayerItem.Where((ProtoData_Item t) => t.cItemId == in_csvId).Sum((ProtoData_Item t) => t.itemNum);
		}
		return ot_num;
	}

	public int GetItemNumber_uid(long in_id, int in_csvId)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(in_csvId);
		if (data == null)
		{
			return 0;
		}
		int ot_num = 0;
		if (GetParamterItemNum(data.itemType, out ot_num))
		{
			return ot_num;
		}
		for (int i = 0; i < _listPlayerItem.Count; i++)
		{
			if (_listPlayerItem.get_Item(i).itemId == in_id)
			{
				return _listPlayerItem.get_Item(i).itemNum;
			}
		}
		return 0;
	}

	public List<ProtoData_Item> GetItemOfType(params int[] in_typeList)
	{
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		for (int i = 0; i < _listPlayerItem.Count; i++)
		{
			GameData_Item csv = _listPlayerItem.get_Item(i).Csv;
			if (csv != null && in_typeList.ArrayContains(csv.itemType))
			{
				list.Add(_listPlayerItem.get_Item(i));
			}
		}
		return list;
	}

	public long GetPortraitExpireTime(int portraitId)
	{
		for (int i = 0; i < _listPortraitState.Count; i++)
		{
			if (_listPortraitState.get_Item(i).id == portraitId)
			{
				return _listPortraitState.get_Item(i).expire;
			}
		}
		return 0L;
	}

	public bool CheckPortraitIsExpire(int portraitId)
	{
		long portraitExpireTime = GetPortraitExpireTime(portraitId);
		if (portraitExpireTime == 0L)
		{
			return false;
		}
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		return Misc.Timestamp2DateTime(portraitExpireTime / 1000) <= serverTime_dt;
	}

	public int GetDefalutPortraitId(int type)
	{
		int num = ((type == 0) ? 1 : 1003);
		for (int i = 0; i < _listPortraitState.Count; i++)
		{
			if (_listPortraitState.get_Item(i).expire == 0L)
			{
				GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(_listPortraitState.get_Item(i).id);
				if (data != null && data.chara_id == 1 && data.type == type && num > data.ID)
				{
					num = data.ID;
				}
			}
		}
		return num;
	}

	public void UpdateData_numIncrease(ProtoData_Item[] in_arrItem, Action<ProtoData_Item[]> finish = null)
	{
		if (in_arrItem == null)
		{
			return;
		}
		for (int i = 0; i < in_arrItem.Length; i++)
		{
			if (in_arrItem[i] != null)
			{
				UpdateData_numIncrease(in_arrItem[i], in_arrItem[i].itemNum, finish);
				CheckItemTypeBeforeUpdateRed(in_arrItem[i]);
			}
		}
		UpdateRedTypeListOnItemChange();
	}

	public void UpdateData_numIncrease(ProtoData_Item in_item, int in_addNum, Action<ProtoData_Item[]> finish = null)
	{
		UpdateData_numIncrease(in_item, in_addNum, in_force: true, finish);
	}

	public void UpdateData_numIncrease(ProtoData_Item in_item, int in_addNum, bool in_force, Action<ProtoData_Item[]> finish = null)
	{
		if (in_item != null)
		{
			int num = GetItemNumber_uid(in_item.itemId, in_item.cItemId) + in_addNum;
			if (num > 0)
			{
				UpdateData_numChange(in_item, num, in_force);
				ItemForceUse(in_item, in_addNum, finish);
			}
			StartCheckPackge();
		}
	}

	public void ItemForceUse(GameData_Item in_item, int in_useNum)
	{
		if (GetItemOfCsvId(in_item.ID) != null && in_item.itemType == 7)
		{
			Request_Package__consume(in_item.ID, in_useNum);
		}
	}

	private void ItemForceUse(ProtoData_Item in_item, int in_addNum, Action<ProtoData_Item[]> finish = null)
	{
		if (in_addNum <= 0)
		{
			return;
		}
		GameData_Item data = in_item.Csv;
		int cItemId = in_item.cItemId;
		if (data == null || data.forceUse != 1)
		{
			return;
		}
		if (data.itemType == 6 || data.itemType == 14)
		{
			if (data.itemType == 14)
			{
				int itemEffectValue = DataMisc.GetItemEffectValue(cItemId);
				if (Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(itemEffectValue) == null && !_listShowBuddyItem.Contains(itemEffectValue))
				{
					_listShowBuddyItem.Add(itemEffectValue);
				}
			}
			Request_Package__consume(cItemId, in_addNum, finish, () =>
			{
				if (data.itemType == 14)
				{
					Proto_regetPlayerBuddyInfo(null);
					Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(0);
				}
			});
		}
		else if (data.itemType == 33)
		{
			int characterAwakenMaxNeedShard = DataMisc.GetCharacterAwakenMaxNeedShard(cItemId);
			int itemNumber = GetItemNumber(cItemId);
			if (itemNumber > characterAwakenMaxNeedShard)
			{
				int num = itemNumber - characterAwakenMaxNeedShard;
				Request_Package__consume(cItemId, num, finish);
				UpdateShardBuddyDict(cItemId, num);
			}
			else
			{
				UpdateShardBuddyDict(cItemId, 0);
			}
		}
		else if (data.itemType == 31)
		{
			Request_Package__consume(cItemId, in_addNum, finish);
		}
	}

	public void UpdateData_numIncrease_force(ProtoData_Item in_item, int in_addNum)
	{
		UpdateData_numIncrease(in_item, in_addNum, in_force: false);
	}

	public void UpdateData_numDecrease(ProtoData_Item[] in_arrItem)
	{
		if (in_arrItem == null)
		{
			return;
		}
		for (int i = 0; i < in_arrItem.Length; i++)
		{
			if (in_arrItem[i] != null)
			{
				UpdateData_numDecrease(in_arrItem[i].itemId, in_arrItem[i].cItemId, in_arrItem[i].itemNum);
			}
		}
		UpdateRedTypeListOnItemChange();
	}

	public void UpdateData_numDecrease(ProtoData_UseItem[] in_arrItem)
	{
		if (in_arrItem == null)
		{
			return;
		}
		for (int i = 0; i < in_arrItem.Length; i++)
		{
			if (in_arrItem[i] != null)
			{
				UpdateData_numDecrease(in_arrItem[i].itemId, in_arrItem[i].cItemId, in_arrItem[i].itemNum);
			}
		}
		UpdateRedTypeListOnItemChange();
	}

	public void UpdateData_numDecrease(long in_id, int in_csvId, int in_decreaseNum)
	{
		int num = ((in_csvId == 0) ? DataMisc.GetItemCsvId(in_id) : in_csvId);
		int itemNumber_uid = GetItemNumber_uid(in_id, num);
		int num2 = Math.Max(0, itemNumber_uid - in_decreaseNum);
		if (num2 >= 0)
		{
			_tmpItem.itemId = in_id;
			_tmpItem.cItemId = num;
			_tmpItem.itemNum = num2;
			UpdateData_numChange(_tmpItem, num2, in_checkItemIdZero: true);
			CheckItemTypeBeforeUpdateRed(_tmpItem);
		}
		StartCheckPackge();
	}

	public void UpdateData_numChange(ProtoData_Item in_item, int in_num, bool in_checkItemIdZero)
	{
		if (in_item == null)
		{
			return;
		}
		GameData_Item csv = in_item.Csv;
		if (csv == null)
		{
			return;
		}
		if (!DataMisc.IsItemUidAdded(in_item.itemId))
		{
			DataMisc.AddDictItemId(in_item.itemId, in_item.cItemId);
		}
		int num = 0;
		if (checkItemNoNeedGoPackage(csv, in_item.itemId, in_checkItemIdZero))
		{
			return;
		}
		updateParamterItem(csv.itemType, in_num, csv.ID);
		bool flag = true;
		for (int num2 = _listPlayerItem.Count - 1; num2 >= 0; num2--)
		{
			if (_listPlayerItem.get_Item(num2).itemId == in_item.itemId)
			{
				if (in_num <= 0)
				{
					if (csv.itemType == 103)
					{
						GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(csv.ID);
						if (equipSuit != null)
						{
							List<ProtoData_Item> seatSuit = GetSeatSuit(equipSuit.seat);
							if (seatSuit != null && seatSuit.Count > 0)
							{
								for (int i = 0; i < seatSuit.Count; i++)
								{
									if (seatSuit.get_Item(i).itemId == in_item.itemId)
									{
										seatSuit.RemoveAt(i);
										break;
									}
								}
							}
						}
					}
					_listPlayerItem.RemoveAt(num2);
				}
				else
				{
					num = in_num - _listPlayerItem.get_Item(num2).itemNum;
					_listPlayerItem.get_Item(num2).itemNum = in_num;
				}
				flag = false;
				break;
			}
		}
		if (flag && in_num > 0)
		{
			num = in_num;
			ProtoData_Item protoData_Item = new ProtoData_Item(in_item);
			protoData_Item.itemNum = in_num;
			_listPlayerItem.Add(protoData_Item);
			if (csv.itemType == 103)
			{
				GameData_EquipSuit equipSuit2 = DataMisc.GetEquipSuit(csv.ID);
				if (equipSuit2 != null)
				{
					if (!_dictSuit.ContainsKey(equipSuit2.seat))
					{
						_dictSuit.Add(equipSuit2.seat, new List<ProtoData_Item>());
					}
					_dictSuit.get_Item(equipSuit2.seat).Add(protoData_Item);
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Player__HintInstigateAll>()?.Invoke();
		if (num > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Item__Increase>()?.Invoke(in_item.itemId, num);
		}
		if (csv.itemType == 32)
		{
			proto_getSkinPool();
		}
		Singleton<SignalManager>.Get().Find<Signal_Item__Change>()?.Invoke(in_item.cItemId);
	}

	public ProtoData_Item UpdateData_upgradeLevel(long in_id, int in_newLevel, int in_newExp)
	{
		ProtoData_Item result = null;
		for (int num = _listPlayerItem.Count - 1; num >= 0; num--)
		{
			if (_listPlayerItem.get_Item(num).itemId == in_id)
			{
				_listPlayerItem.get_Item(num).curexp = in_newExp;
				_listPlayerItem.get_Item(num).level = in_newLevel;
				result = _listPlayerItem.get_Item(num);
				break;
			}
		}
		return result;
	}

	public ProtoData_Item UpdateData_overstep(long in_id, int in_newRank)
	{
		ProtoData_Item result = null;
		for (int num = _listPlayerItem.Count - 1; num >= 0; num--)
		{
			if (_listPlayerItem.get_Item(num).itemId == in_id)
			{
				_listPlayerItem.get_Item(num).level_break = in_newRank;
				result = _listPlayerItem.get_Item(num);
				break;
			}
		}
		return result;
	}

	public ProtoData_Item UpdateData_awake(long in_id, int in_newAwake)
	{
		ProtoData_Item result = null;
		for (int num = _listPlayerItem.Count - 1; num >= 0; num--)
		{
			if (_listPlayerItem.get_Item(num).itemId == in_id)
			{
				_listPlayerItem.get_Item(num).awake = in_newAwake;
				result = _listPlayerItem.get_Item(num);
				break;
			}
		}
		return result;
	}

	public ProtoData_Item UpdateData_suitAttribute(long in_id, ProtoData_SuitEntry[] entrys)
	{
		return UpdateData_suitAttribute(in_id, entrys, null, null, updateEntrysEcho: false);
	}

	public ProtoData_Item UpdateData_suitAttribute(long in_id, ProtoData_SuitEntry[] entrys, ProtoData_SuitEntry[] entrys_echo)
	{
		return UpdateData_suitAttribute(in_id, entrys, entrys_echo, null, updateEntrysEcho: true);
	}

	public ProtoData_Item UpdateData_suitAttribute(long in_id, ProtoData_SuitEntry[] entrys, ProtoData_SuitEntry[] entrys_echo, int? echo)
	{
		return UpdateData_suitAttribute(in_id, entrys, entrys_echo, echo, updateEntrysEcho: true);
	}

	private ProtoData_Item UpdateData_suitAttribute(long in_id, ProtoData_SuitEntry[] entrys, ProtoData_SuitEntry[] entrys_echo, int? echo, bool updateEntrysEcho)
	{
		ProtoData_Item result = null;
		if (((entrys != null) | updateEntrysEcho) || echo.HasValue)
		{
			for (int num = _listPlayerItem.Count - 1; num >= 0; num--)
			{
				if (_listPlayerItem.get_Item(num).itemId == in_id)
				{
					if (entrys != null)
					{
						_listPlayerItem.get_Item(num).entrys = new ProtoData_SuitEntry[entrys.Length];
						for (int i = 0; i < entrys.Length; i++)
						{
							_listPlayerItem.get_Item(num).entrys[i] = new ProtoData_SuitEntry(entrys[i].id, entrys[i].value);
						}
						Singleton<SignalManager>.Get().Find<Signal_Item__Change>()?.Invoke(_listPlayerItem.get_Item(num).cItemId);
					}
					if (updateEntrysEcho)
					{
						if (entrys_echo != null)
						{
							_listPlayerItem.get_Item(num).entrys_echo = new ProtoData_SuitEntry[entrys_echo.Length];
							for (int j = 0; j < entrys_echo.Length; j++)
							{
								_listPlayerItem.get_Item(num).entrys_echo[j] = new ProtoData_SuitEntry(entrys_echo[j].id, entrys_echo[j].value);
							}
						}
						else
						{
							_listPlayerItem.get_Item(num).entrys_echo = null;
						}
					}
					if (echo.HasValue)
					{
						_listPlayerItem.get_Item(num).echo = echo.Value;
					}
					result = _listPlayerItem.get_Item(num);
					break;
				}
			}
		}
		return result;
	}

	public ProtoData_Item UpdateData_suitAttribute(ProtoData_Item in_suit)
	{
		return UpdateData_suitAttribute(in_suit.itemId, in_suit.entrys, in_suit.entrys_echo, in_suit.echo);
	}

	public bool GetParamterItemNum(int in_type, out int ot_num)
	{
		ot_num = 0;
		switch (in_type)
		{
		case 1:
			ot_num = Singleton<PlayerManager>.Get().Master.RmbGem;
			return true;
		case 2:
			ot_num = Singleton<PlayerManager>.Get().Master.Gold;
			return true;
		case 3:
			ot_num = Singleton<PlayerManager>.Get().Master.Stamina;
			return true;
		case 4:
			ot_num = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Main.Exp;
			return true;
		case 30:
			ot_num = Singleton<PlayerManager>.Get().Master.Gem;
			return true;
		default:
			return false;
		}
	}

	private bool checkItemNoNeedGoPackage(GameData_Item in_data, long in_itemId, bool in_checkItemIdZero)
	{
		if (in_data != null && in_data.forceUse == 1 && in_itemId == 0L)
		{
			if (in_data.itemType == 14)
			{
				if (GLMisc.InCity())
				{
					Proto_regetPlayerBuddyInfo(null);
				}
				else
				{
					NewBuddyInfo = true;
				}
			}
			else if (in_data.itemType == 32)
			{
				_ = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(in_data.ID)?.value;
			}
			return true;
		}
		if (in_itemId <= 0)
		{
			return in_checkItemIdZero;
		}
		return false;
	}

	private bool updateParamterItem(int in_type, int in_num, int in_csvId)
	{
		int num = 0;
		switch (in_type)
		{
		case 1:
			num = in_num - Singleton<PlayerManager>.Get().Master.RmbGem;
			Singleton<PlayerManager>.Get().Master.RmbGem = in_num;
			return in_num == 0;
		case 2:
			num = in_num - Singleton<PlayerManager>.Get().Master.Gold;
			Singleton<PlayerManager>.Get().Master.Gold = in_num;
			return in_num == 0;
		case 3:
			num = in_num - Singleton<PlayerManager>.Get().Master.Stamina;
			Singleton<PlayerManager>.Get().Master.Stamina = in_num;
			return true;
		case 30:
			num = in_num - Singleton<PlayerManager>.Get().Master.Gem;
			Singleton<PlayerManager>.Get().Master.Gem = in_num;
			return in_num == 0;
		default:
			if (num > 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_Item_Parameter__Increase>()?.Invoke(in_csvId, num);
			}
			return false;
		}
	}

	private void UpdateShardBuddyDict(int cItemId, int num)
	{
		if (!_dictShardBuddyConvert.ContainsKey(cItemId))
		{
			_dictShardBuddyConvert.Add(cItemId, 0);
		}
		_dictShardBuddyConvert.set_Item(cItemId, num);
	}

	public static void Proto_regetPlayerBuddyInfo(Action in_action)
	{
		NewBuddyInfo = false;
		string url = Proto_characterInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_characterInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.BuddySubSystem.Refresh(proto.DATA._charaList, proto.DATA.curCharaId);
				Singleton<PlayerManager>.Get().Master.ShowGirlSystem.CheckAndAddShowGirl();
				Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.GetTeam(0);
				bool flag = false;
				Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
				if (team != null && team.Standings != null)
				{
					for (int i = 0; i < team.Standings.Length - 1; i++)
					{
						if (team.Standings[i] == null)
						{
							for (int j = 0; j < collection.Length; j++)
							{
								if (!team.Standings.ArrayContains(collection[j]))
								{
									team.Standings[i] = collection[j];
									flag = true;
									break;
								}
							}
						}
					}
				}
				if (flag)
				{
					Singleton<TeamManager>.Get().Proto_SetTeam(team.ID, team.GetTeamName(), 0, team.Standings, null, null);
				}
				proto_regetTeamInfo();
				if (in_action != null)
				{
					in_action();
				}
				Singleton<SignalManager>.Get().Find<Signal_Buddy__CheckCharacterUnlock>()?.Invoke();
				Singleton<RedManager>.Get().UpdateGetNewShowGrilRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ShowGril>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private static void proto_regetTeamInfo()
	{
		string url = Proto_Team_getAll.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Team_getAll proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				proto_getSkinPool();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private static void proto_getSkinPool()
	{
		string url = Proto_Skin__getPool.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Skin__getPool proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				MonoSingleton<UIMgr>.Valid();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void ShowRewardListTip(ProtoData_Item[] listProtoDataItems)
	{
		CommonUI.ShowRewardList(listProtoDataItems.ToList());
	}

	public void CheckItemTypeBeforeUpdateRed(ProtoData_Item item)
	{
		if (item != null && item.Csv != null)
		{
			int itemType = item.Csv.itemType;
			if (!itemChangeTypeList.Contains(itemType))
			{
				itemChangeTypeList.Add(itemType);
			}
		}
	}

	public void UpdateRedTypeListOnItemChange()
	{
		for (int i = 0; i < itemChangeTypeList.Count; i++)
		{
			UpdateRedOnItemChange(itemChangeTypeList.get_Item(i));
		}
		itemChangeTypeList.Clear();
	}

	public void UpdateRedOnItemChange(int type)
	{
		Action action = null;
		switch (type)
		{
		case 2:
			action = () =>
			{
				Singleton<RedManager>.Get().UpdateAllCharacterUpgradeLevelRed();
				Singleton<RedManager>.Get().UpdateAllCharacterCoreLevelUpRed();
				Singleton<RedManager>.Get().UpdataAllCharacterSkillLvUpRed();
				Singleton<RedManager>.Get().UpdateAllCharacterTalentRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_GrowUP_GoldRed>()?.Invoke();
			};
			break;
		case 5:
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_GrowUp))
			{
				action = () =>
				{
					Singleton<RedManager>.Get().UpdateAllCharacterUpgradeLevelRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Character_LevelUpRed>()?.Invoke();
				};
			}
			break;
		case 22:
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_GrowUp))
			{
				action = () =>
				{
					Singleton<RedManager>.Get().UpdateAllCharacterCoreLevelUpRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreLevelUpRed>()?.Invoke();
				};
			}
			break;
		case 33:
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_GrowUp))
			{
				action = () =>
				{
					Singleton<RedManager>.Get().UpdateAllCharacterAwakenRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Character_AwakenRed>()?.Invoke();
				};
			}
			break;
		case 102:
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_GrowUp))
			{
				action = () =>
				{
					Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
				};
			}
			break;
		case 103:
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_GrowUp))
			{
				action = () =>
				{
					Singleton<RedManager>.Get().UpdateAllCharacterSuitReplaceRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
				};
			}
			break;
		case 99:
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_GrowUp))
			{
				action = () =>
				{
					Singleton<RedManager>.Get().UpdataAllCharacterSkillLvUpRed();
					Singleton<RedManager>.Get().UpdateAllCharacterCoreLevelUpRed();
					Singleton<RedManager>.Get().UpdateAllCharacterUpgradeLevelRed();
					Singleton<RedManager>.Get().UpdateAllCharacterTalentRed();
					Singleton<RedManager>.Get().UpdateGachaPoolTenTimesRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Gacha>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Character_LevelUpRed>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Character_SkillLvUpRed>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreLevelUpRed>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
				};
			}
			break;
		}
		if (action != null)
		{
			GameTimer.CreateOnce("UpdateRedOnItemChange" + type, 1f, null, action);
		}
	}

	public bool CheckBuddyItemIsConvertPiece(ProtoData_Item in_item)
	{
		GameData_Item csv = in_item.Csv;
		int cItemId = in_item.cItemId;
		if (csv.itemType == 14)
		{
			int itemEffectValue = DataMisc.GetItemEffectValue(cItemId);
			if (_listShowBuddyItem.Contains(itemEffectValue))
			{
				_listShowBuddyItem.Remove(itemEffectValue);
				return false;
			}
		}
		return true;
	}

	public void CheckItemNeedAutoUse()
	{
		if (GLMisc.InCity() && _listPlayerItem != null)
		{
			for (int i = 0; i < _listPlayerItem.Count; i++)
			{
				ItemForceUse(ListPlayerItem.get_Item(i), ListPlayerItem.get_Item(i).itemNum);
			}
		}
	}

	public int GetShardBuddyConvertNum(int cItemId)
	{
		if (_dictShardBuddyConvert.ContainsKey(cItemId))
		{
			return _dictShardBuddyConvert.get_Item(cItemId);
		}
		return 0;
	}

	public void StartCheckPackge()
	{
	}

	private void CheckPackageIsCorrect()
	{
	}

	private void ShowPackageErrorTips(ProtoData_Item myItem, ProtoData_Item severItem)
	{
		if (severItem == null)
		{
			CommonUI.ShowConfirmTips($"背包内物品数量不正确，\n ID为{myItem.cItemId}的道具不存在了 ", "警告", null, clickSpace: false);
		}
		else
		{
			CommonUI.ShowConfirmTips($"背包内物品数量不正确，\n ID为{myItem.cItemId}的道具数量不一致， \n 服务器为{severItem.itemNum}, 本地为{myItem.itemNum} ", "警告", null, clickSpace: false);
		}
	}
}
