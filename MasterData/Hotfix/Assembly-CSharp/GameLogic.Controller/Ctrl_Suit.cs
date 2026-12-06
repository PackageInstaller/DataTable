using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_Suit : UIController<SuitModel>
{
	private class Suit2GroupOption
	{
		public int groupId1;

		public int groupId2;

		public List<(int slot, ProtoData_Item suit)> suits1 = new List<(int, ProtoData_Item)>();

		public List<(int slot, ProtoData_Item suit)> suits2 = new List<(int, ProtoData_Item)>();

		private ProtoData_Item[] _wearList;

		public Suit2GroupOption(ProtoData_Item[] wearList)
		{
			_wearList = wearList;
		}

		public void Clear()
		{
			groupId1 = 0;
			groupId2 = 0;
			suits1.Clear();
			suits2.Clear();
		}

		public void SetSuitGroup1(int groupId)
		{
			groupId1 = groupId;
			suits1.Clear();
			if (_wearList == null)
			{
				return;
			}
			for (int i = 0; i < _wearList.Length; i++)
			{
				if (_wearList[i] != null)
				{
					GameData_EquipSuit data = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(_wearList[i].cItemId);
					if (data != null && data.groupId == groupId1)
					{
						suits1.Add((i, _wearList[i]));
					}
				}
			}
		}

		public void SetSuitGroup2(int groupId)
		{
			groupId2 = groupId;
			suits2.Clear();
			if (_wearList == null)
			{
				return;
			}
			for (int i = 0; i < _wearList.Length; i++)
			{
				if (_wearList[i] != null)
				{
					GameData_EquipSuit data = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(_wearList[i].cItemId);
					if (data != null && data.groupId == groupId2)
					{
						suits2.Add((i, _wearList[i]));
					}
				}
			}
		}

		public void SetSuits1((int, ProtoData_Item)[] match)
		{
			suits1.Clear();
			if (match != null)
			{
				for (int i = 0; i < match.Length; i++)
				{
					suits1.Add(match[i]);
				}
			}
		}

		public void SetSuits2(ProtoData_Item[] option, List<int> ignore)
		{
			suits2.Clear();
			if (option == null)
			{
				return;
			}
			for (int i = 0; i < option.Length; i++)
			{
				if (!ignore.Contains(i))
				{
					suits2.Add((i, option[i]));
				}
			}
		}

		public List<(int slot, ProtoData_Item suit)[]> GetSuitGroup1MatchList(ProtoData_Item[] option)
		{
			List<(int, ProtoData_Item)[]> list = new List<(int, ProtoData_Item)[]>();
			if (suits1.Count == 0)
			{
				if (option != null)
				{
					for (int i = 0; i < option.Length; i++)
					{
						if ((_wearList != null && i < _wearList.Length && _wearList[i] != null) || option[i] == null)
						{
							continue;
						}
						for (int j = i + 1; j < option.Length; j++)
						{
							if ((_wearList == null || j >= _wearList.Length || _wearList[j] == null) && option[j] != null)
							{
								list.Add(new (int, ProtoData_Item)[2]
								{
									(i, option[i]),
									(j, option[j])
								});
							}
						}
					}
				}
			}
			else if (suits1.Count == 1)
			{
				if (option != null)
				{
					for (int k = 0; k < option.Length; k++)
					{
						if ((_wearList == null || k >= _wearList.Length || _wearList[k] == null) && k != suits1.get_Item(0).Item1 && option[k] != null)
						{
							list.Add(new (int, ProtoData_Item)[2]
							{
								suits1.get_Item(0),
								(k, option[k])
							});
						}
					}
				}
			}
			else
			{
				list.Add(new (int, ProtoData_Item)[2]
				{
					suits1.get_Item(0),
					suits1.get_Item(1)
				});
			}
			return list;
		}

		public void CopyData(Suit2GroupOption groupOption)
		{
			if (groupOption != null)
			{
				Clear();
				groupId1 = groupOption.groupId1;
				groupId2 = groupOption.groupId2;
				for (int i = 0; i < groupOption.suits1.Count; i++)
				{
					suits1.Add(groupOption.suits1.get_Item(i));
				}
				for (int j = 0; j < groupOption.suits2.Count; j++)
				{
					suits2.Add(groupOption.suits2.get_Item(j));
				}
			}
		}
	}

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddyData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_SelectSeat>(CallBack_SelectSeat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitStorage_ChangeWear>(CallBack_RefreshChangeSuit);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_PromoteSuccess>(CallBack_RefreshSuitData);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddyData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_SelectSeat>(CallBack_SelectSeat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitStorage_ChangeWear>(CallBack_RefreshChangeSuit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_PromoteSuccess>(CallBack_RefreshSuitData);
	}

	public void RP_OpenMainPage()
	{
		Model.RefreshSuitData();
		FlushData_RefreshOperate();
		FlushData_RefreshWearData(null);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateSeat>()?.Invoke(null);
		CompSuitData[] arrSuitData = Model.ArrSuitData;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateAttr>()?.Invoke(arrSuitData, Model.CurrentBuddy, AnimDir.None);
		FlushData_RefreshGroupData();
	}

	public void RP_GotoMerge()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitMerge });
	}

	public void RP_CloseStorage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_SuitStorage });
	}

	public void RP_GotoStorage(int seat)
	{
		Model.CurrentSeat = seat;
		if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_SuitStorage))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitStorage });
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__SuitStorage_ClickSuitWear>()?.Invoke(seat);
		}
	}

	public bool CheckCurrentBuddyIsVirtual()
	{
		if (Model.CurrentBuddy != null)
		{
			return Model.CurrentBuddy.IsVirtual;
		}
		return false;
	}

	public void RP_OpenDetail()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipSuitDetail });
		CompSuitData[] arrSuitData = Model.ArrSuitData;
		List<CompSuitGroupData> activeEffectSuitGroup = Model.CurrentBuddy.EquipWear.GetActiveEffectSuitGroup();
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitDetail_UpdateAttr>()?.Invoke(arrSuitData, Model.CurrentBuddy, activeEffectSuitGroup);
	}

	public void RP_WearAllSuit(Action finish)
	{
		if (Model.CurrentBuddy == null)
		{
			return;
		}
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		for (int i = 0; i < itemOfType.Count; i++)
		{
			if (Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(itemOfType.get_Item(i).cItemId) != null)
			{
				Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(itemOfType.get_Item(i).itemId);
				if (!(equipOwner != null) || equipOwner.OwnerBuddy == Model.CurrentBuddy)
				{
					list.Add(itemOfType.get_Item(i));
				}
			}
		}
		Dictionary<int, ProtoData_Item[]> dictionary = new Dictionary<int, ProtoData_Item[]>();
		for (int j = 0; j < list.Count; j++)
		{
			GameData_EquipSuit data = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(list.get_Item(j).cItemId);
			if (data != null)
			{
				if (!dictionary.ContainsKey(data.groupId))
				{
					dictionary.Add(data.groupId, new ProtoData_Item[GlobalConfig.SUIT_SEAT_MAX]);
				}
				ProtoData_Item suitA = dictionary.get_Item(data.groupId)[data.seat - 1];
				dictionary.get_Item(data.groupId)[data.seat - 1] = CompareSuit(Model.CurrentBuddy, suitA, list.get_Item(j));
			}
		}
		ProtoData_Item[] array = new ProtoData_Item[GlobalConfig.SUIT_SEAT_MAX];
		for (int k = 0; k < GlobalConfig.SUIT_SEAT_MAX; k++)
		{
			int slot = k + 1;
			long num = Model.CurrentBuddy.EquipWear[(EnumSuitSlot)slot];
			if (num > 0)
			{
				array[k] = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(num);
			}
		}
		int num2 = 0;
		foreach (KeyValuePair<int, ProtoData_Item[]> item3 in dictionary)
		{
			int groupCount = GetGroupCount(item3.Key, item3.Value, array, null, extra: false);
			if (groupCount < 4)
			{
				continue;
			}
			if (num2 > 0)
			{
				ProtoData_Item[] array2 = dictionary.get_Item(num2);
				int groupCount2 = GetGroupCount(num2, array2, array, null, extra: false);
				if (groupCount > groupCount2)
				{
					num2 = item3.Key;
				}
				else
				{
					if (groupCount != groupCount2)
					{
						continue;
					}
					ProtoData_Item mostValuableSuit = GetMostValuableSuit(item3.Value, null);
					ProtoData_Item mostValuableSuit2 = GetMostValuableSuit(array2, null);
					ProtoData_Item protoData_Item = CompareSuit(Model.CurrentBuddy, mostValuableSuit, mostValuableSuit2);
					if (protoData_Item != null)
					{
						GameData_EquipSuit data2 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(protoData_Item.cItemId);
						if (data2 != null)
						{
							num2 = data2.groupId;
						}
					}
				}
			}
			else
			{
				num2 = item3.Key;
			}
		}
		if (num2 > 0 && dictionary.ContainsKey(num2))
		{
			ProtoData_Item[] array3 = dictionary.get_Item(num2);
			if (array3 != null)
			{
				for (int l = 0; l < array3.Length; l++)
				{
					if (l < array.Length && array[l] == null && array3[l] != null)
					{
						array[l] = array3[l];
					}
				}
			}
		}
		else
		{
			Suit2GroupOption suit2GroupOption = new Suit2GroupOption(array);
			Suit2GroupOption suit2GroupOption2 = new Suit2GroupOption(array);
			foreach (KeyValuePair<int, ProtoData_Item[]> item4 in dictionary)
			{
				int groupCount3 = GetGroupCount(item4.Key, item4.Value, array, null, extra: false);
				if (groupCount3 > 3 || groupCount3 < 2)
				{
					continue;
				}
				suit2GroupOption2.Clear();
				suit2GroupOption2.SetSuitGroup1(item4.Key);
				List<(int, ProtoData_Item)[]> suitGroup1MatchList = suit2GroupOption2.GetSuitGroup1MatchList(item4.Value);
				if (suitGroup1MatchList.Count <= 0)
				{
					continue;
				}
				for (int m = 0; m < suitGroup1MatchList.Count; m++)
				{
					(int, ProtoData_Item)[] array4 = suitGroup1MatchList.get_Item(m);
					suit2GroupOption2.SetSuits1(array4);
					List<int> ignore = new List<int>
					{
						array4[0].Item1,
						array4[1].Item1
					};
					foreach (KeyValuePair<int, ProtoData_Item[]> item5 in dictionary)
					{
						if (item5.Key == item4.Key || GetGroupCount(item5.Key, item5.Value, array, ignore, extra: false) != 2)
						{
							continue;
						}
						if (suit2GroupOption2.groupId2 > 0 && suit2GroupOption2.suits2.Count > 0)
						{
							ProtoData_Item mostValuableSuit3 = GetMostValuableSuit(item5.Value, ignore);
							ProtoData_Item mostValuableSuit4 = GetMostValuableSuit(suit2GroupOption2.suits2);
							if (CompareSuit(Model.CurrentBuddy, mostValuableSuit3, mostValuableSuit4) == mostValuableSuit3)
							{
								suit2GroupOption2.SetSuitGroup2(item5.Key);
								suit2GroupOption2.SetSuits2(item5.Value, ignore);
							}
						}
						else
						{
							suit2GroupOption2.SetSuitGroup2(item5.Key);
							suit2GroupOption2.SetSuits2(item5.Value, ignore);
						}
					}
					if (suit2GroupOption.groupId1 > 0 && dictionary.ContainsKey(suit2GroupOption.groupId1))
					{
						if ((suit2GroupOption.groupId2 > 0 && suit2GroupOption2.groupId2 > 0) || (suit2GroupOption.groupId2 == 0 && suit2GroupOption2.groupId2 == 0))
						{
							ProtoData_Item mostValuableSuit5 = GetMostValuableSuit(suit2GroupOption2.suits1);
							ProtoData_Item mostValuableSuit6 = GetMostValuableSuit(suit2GroupOption.suits1);
							if (CompareSuit(Model.CurrentBuddy, mostValuableSuit5, mostValuableSuit6) == mostValuableSuit5)
							{
								suit2GroupOption.CopyData(suit2GroupOption2);
							}
						}
						else if (suit2GroupOption.groupId2 == 0)
						{
							suit2GroupOption.CopyData(suit2GroupOption2);
						}
					}
					else
					{
						suit2GroupOption.CopyData(suit2GroupOption2);
					}
				}
			}
			if (suit2GroupOption.groupId1 > 0 && suit2GroupOption.suits1.Count >= 2)
			{
				for (int n = 0; n < 2; n++)
				{
					var (num3, protoData_Item2) = suit2GroupOption.suits1.get_Item(n);
					if (num3 < array.Length && array[num3] == null && protoData_Item2 != null)
					{
						array[num3] = protoData_Item2;
					}
				}
				if (suit2GroupOption.groupId2 > 0 && suit2GroupOption.suits2.Count >= 2)
				{
					for (int num4 = 0; num4 < 2; num4++)
					{
						var (num5, protoData_Item3) = suit2GroupOption.suits2.get_Item(num4);
						if (num5 < array.Length && array[num5] == null && protoData_Item3 != null)
						{
							array[num5] = protoData_Item3;
						}
					}
				}
			}
		}
		bool flag = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.SuitSeat);
		if (flag)
		{
			int num6 = 0;
			foreach (KeyValuePair<int, ProtoData_Item[]> item6 in dictionary)
			{
				int groupCount4 = GetGroupCount(item6.Key, item6.Value, array, null, extra: true);
				if (groupCount4 < 1)
				{
					continue;
				}
				if (num6 > 0)
				{
					ProtoData_Item[] array5 = dictionary.get_Item(num6);
					int groupCount5 = GetGroupCount(num6, array5, array, null, extra: true);
					if (groupCount4 > groupCount5)
					{
						num6 = item6.Key;
					}
					else
					{
						if (groupCount4 != groupCount5)
						{
							continue;
						}
						ProtoData_Item mostValuableSuit7 = GetMostValuableSuit(item6.Value, null);
						ProtoData_Item mostValuableSuit8 = GetMostValuableSuit(array5, null);
						ProtoData_Item protoData_Item4 = CompareSuit(Model.CurrentBuddy, mostValuableSuit7, mostValuableSuit8);
						if (protoData_Item4 != null)
						{
							GameData_EquipSuit data3 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(protoData_Item4.cItemId);
							if (data3 != null)
							{
								num6 = data3.groupId;
							}
						}
					}
				}
				else
				{
					num6 = item6.Key;
				}
			}
			if (num6 > 0)
			{
				ProtoData_Item[] array6 = dictionary.get_Item(num6);
				if (array6 != null)
				{
					for (int num7 = 0; num7 < array6.Length; num7++)
					{
						if (num7 < array.Length && array[num7] == null && array6[num7] != null)
						{
							array[num7] = array6[num7];
						}
					}
				}
			}
		}
		for (int num8 = 0; num8 < array.Length; num8++)
		{
			if (array[num8] != null)
			{
				continue;
			}
			int num9 = num8 + 1;
			if (!flag && num9 > 4)
			{
				continue;
			}
			ProtoData_Item protoData_Item5 = null;
			for (int num10 = 0; num10 < list.Count; num10++)
			{
				GameData_EquipSuit data4 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(list.get_Item(num10).cItemId);
				if (data4 != null && data4.seat == num9)
				{
					protoData_Item5 = CompareSuit(Model.CurrentBuddy, protoData_Item5, list.get_Item(num10));
				}
			}
			if (protoData_Item5 != null)
			{
				array[num8] = protoData_Item5;
			}
		}
		List<long> target = new List<long>();
		for (int num11 = 0; num11 < array.Length; num11++)
		{
			if (array[num11] != null)
			{
				target.Add(array[num11].itemId);
			}
		}
		if (target.Count <= 0)
		{
			return;
		}
		Singleton<EquipManager>.Get().WearEquip(Model.CurrentBuddy.ID, target, () =>
		{
			Singleton<RedManager>.Get().UpdateAllCharacterSuitReplaceRed();
			List<CompSuitData> list2 = new List<CompSuitData>();
			for (int num12 = 0; num12 < target.Count; num12++)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(target.get_Item(num12));
				CompSuitData item2 = new CompSuitData(item);
				if (item2.Valid())
				{
					list2.Add(item2);
				}
			}
			CallBack_RefreshChangeSuit(list2);
			Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateSuitInfo>()?.Invoke();
			finish?.Invoke();
		}, () =>
		{
			UnityEngine.Debug.LogError("One Key Wear Suits Fail");
		});
	}

	public void RP_UnwearAllSuit()
	{
		if (Model.CurrentBuddy == null)
		{
			return;
		}
		List<long> list = new List<long>();
		Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		for (int i = 0; i < GlobalConfig.SUIT_SEAT_MAX; i++)
		{
			int slot = i + 1;
			long num = Model.CurrentBuddy.EquipWear[(EnumSuitSlot)slot];
			if (num > 0)
			{
				list.Add(num);
			}
		}
		if (list.Count > 0)
		{
			Singleton<EquipManager>.Get().UnwearEquip(Model.CurrentBuddy.ID, list, () =>
			{
				Singleton<RedManager>.Get().UpdateAllCharacterSuitReplaceRed();
				CallBack_RefreshChangeSuit(null);
				Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateSuitInfo>()?.Invoke();
			}, () =>
			{
				UnityEngine.Debug.LogError("One Key Unwear Suits Fail");
			});
		}
	}

	private void CallBack_RefreshBuddyData(GameData_CharacterPlayer buddyData, AnimDir dir)
	{
		Model.RefreshSuitData();
		FlushData_RefreshOperate();
		FlushData_RefreshWearData(null);
		CompSuitData[] arrSuitData = Model.ArrSuitData;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateAttr>()?.Invoke(arrSuitData, Model.CurrentBuddy, dir);
		FlushData_RefreshGroupData();
	}

	private void CallBack_SelectSeat(int seat)
	{
		Model.CurrentSeat = seat;
	}

	private void CallBack_RefreshChangeSuit(List<CompSuitData> change)
	{
		Model.RefreshSuitData();
		FlushData_RefreshWearData(change);
		CompSuitData[] arrSuitData = Model.ArrSuitData;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateAttr>()?.Invoke(arrSuitData, Model.CurrentBuddy, AnimDir.None);
		FlushData_RefreshGroupData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
	}

	private void CallBack_RefreshSuitData(long itemId)
	{
		Model.RefreshSuitData();
		FlushData_RefreshWearData(null);
		CompSuitData[] arrSuitData = Model.ArrSuitData;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateAttr>()?.Invoke(arrSuitData, Model.CurrentBuddy, AnimDir.None);
		FlushData_RefreshGroupData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
	}

	private void FlushData_RefreshOperate()
	{
		if (Model.CurrentBuddy != null && !Model.CurrentBuddy.IsVirtual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateOperate>()?.Invoke(enabled: true);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateOperate>()?.Invoke(enabled: false);
		}
	}

	private void FlushData_RefreshWearData(List<CompSuitData> change)
	{
		CompSuitData[] arrSuitData = Model.ArrSuitData;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateWearData>()?.Invoke(arrSuitData);
		if (change == null || change.Count <= 0)
		{
			return;
		}
		List<VecInt2> suitGroupState = Model.CurrentBuddy.EquipWear.GetSuitGroupState();
		List<int> list = new List<int>();
		for (int i = 0; i < arrSuitData.Length; i++)
		{
			if (!arrSuitData[i].Valid())
			{
				continue;
			}
			for (int j = 0; j < suitGroupState.Count; j++)
			{
				if (suitGroupState.get_Item(j).x != arrSuitData[i].Group.ID || !GlobalConfig.SuitEffectStage.Contains(suitGroupState.get_Item(j).y))
				{
					continue;
				}
				for (int k = 0; k < change.Count; k++)
				{
					if (change.get_Item(k).Valid() && arrSuitData[i].Group.ID == change.get_Item(k).Group.ID && !list.Contains(i))
					{
						list.Add(i);
						break;
					}
				}
				break;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateActiveEffect>()?.Invoke(list);
	}

	private void FlushData_RefreshGroupData()
	{
		if (Model.CurrentBuddy == null)
		{
			return;
		}
		List<VecInt2> suitGroupState = Model.CurrentBuddy.EquipWear.GetSuitGroupState();
		for (int num = suitGroupState.Count - 1; num >= 0; num--)
		{
			if (suitGroupState.get_Item(num).y < GlobalConfig.SuitEffectStage.get_Item(0))
			{
				suitGroupState.RemoveAt(num);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateGroupEffect>()?.Invoke(suitGroupState);
	}

	private int GetGroupCount(int groupId, ProtoData_Item[] pool, ProtoData_Item[] wear, List<int> ignore, bool extra)
	{
		int num = 0;
		if (pool != null)
		{
			for (int i = 0; i < pool.Length; i++)
			{
				if (ignore != null && ignore.Contains(i))
				{
					continue;
				}
				int num2 = i + 1;
				if ((extra && num2 != 5 && num2 != 6) || (!extra && (num2 == 5 || num2 == 6)))
				{
					continue;
				}
				if (wear != null && i < wear.Length && wear[i] != null)
				{
					GameData_EquipSuit data = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(wear[i].cItemId);
					if (data != null && groupId == data.groupId)
					{
						num++;
					}
				}
				else if (pool[i] != null)
				{
					num++;
				}
			}
		}
		return num;
	}

	private ProtoData_Item GetMostValuableSuit(ProtoData_Item[] arrItem, List<int> ignore)
	{
		ProtoData_Item protoData_Item = null;
		if (arrItem != null)
		{
			for (int i = 0; i < arrItem.Length; i++)
			{
				if ((ignore == null || !ignore.Contains(i)) && arrItem[i] != null && arrItem[i].Csv != null)
				{
					protoData_Item = CompareSuit(Model.CurrentBuddy, protoData_Item, arrItem[i]);
				}
			}
		}
		return protoData_Item;
	}

	private ProtoData_Item GetMostValuableSuit(List<(int slot, ProtoData_Item suit)> listItem)
	{
		ProtoData_Item protoData_Item = null;
		if (listItem != null)
		{
			for (int i = 0; i < listItem.Count; i++)
			{
				if (listItem.get_Item(i).Item2 != null && listItem.get_Item(i).Item2.Csv != null)
				{
					protoData_Item = CompareSuit(Model.CurrentBuddy, protoData_Item, listItem.get_Item(i).Item2);
				}
			}
		}
		return protoData_Item;
	}

	private ProtoData_Item CompareSuit(Buddy buddy, ProtoData_Item suitA, ProtoData_Item suitB)
	{
		if (suitA == null && suitB == null)
		{
			return null;
		}
		if (suitA == null)
		{
			return suitB;
		}
		if (suitB == null)
		{
			return suitA;
		}
		if (buddy != null && buddy.RecSuitGroups != null && buddy.RecSuitGroups.Count > 0)
		{
			GameData_EquipSuit data = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(suitA.cItemId);
			GameData_EquipSuit data2 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(suitB.cItemId);
			if (data != null && data2 != null)
			{
				GameData_EquipSuitGroup data3 = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(data.groupId);
				GameData_EquipSuitGroup data4 = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(data2.groupId);
				if (data3 != null && data4 != null)
				{
					int num = buddy.RecSuitGroups.IndexOf(data3.ID);
					int num2 = buddy.RecSuitGroups.IndexOf(data4.ID);
					if (num != num2)
					{
						if (num != -1 && num2 != -1)
						{
							if (num2 >= num)
							{
								return suitA;
							}
							return suitB;
						}
						if (num == -1)
						{
							return suitB;
						}
						return suitA;
					}
				}
				else
				{
					if (data3 != null)
					{
						return suitA;
					}
					if (data4 != null)
					{
						return suitB;
					}
				}
			}
			else
			{
				if (data != null)
				{
					return suitA;
				}
				if (data2 != null)
				{
					return suitB;
				}
			}
		}
		if (suitA.Csv != null && suitB.Csv != null && suitA.Csv.rare != suitB.Csv.rare)
		{
			if (suitA.Csv.rare > suitB.Csv.rare)
			{
				return suitA;
			}
			return suitB;
		}
		if (suitA.level >= suitB.level)
		{
			return suitA;
		}
		return suitB;
	}
}
