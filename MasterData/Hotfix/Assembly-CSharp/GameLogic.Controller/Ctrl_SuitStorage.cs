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

public class Ctrl_SuitStorage : UIController<SuitStorageModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitStorage_ClickSuitItem>(CallBack_ClickSuitItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitStorage_ClickSuitWear>(CallBack_RefreshOwnPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitStorage_CheckDetail>(CallBack_CheckDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopSuitSelect_UpdateSelectSuit>(CallBack_UpdateSuit);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopSuitSelect_CancelSelect>(CallBack_CancelSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_PromoteSuccess>(CallBack_RefreshSuitData);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_ClosePop>(CallBack_ResetSuitSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TipUpgradeResult>(CallBack_RefreshUpdateResult);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PageEquip_UpdateSuitInfo>(CallBack_RefreshAllSuit);
		Singleton<SignalManager>.Get().Subscribe<Signal_Suit_RefreshLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitStorage_ClickSuitItem>(CallBack_ClickSuitItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitStorage_ClickSuitWear>(CallBack_RefreshOwnPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitStorage_CheckDetail>(CallBack_CheckDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopSuitSelect_UpdateSelectSuit>(CallBack_UpdateSuit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopSuitSelect_CancelSelect>(CallBack_CancelSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_PromoteSuccess>(CallBack_RefreshSuitData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_ClosePop>(CallBack_ResetSuitSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TipUpgradeResult>(CallBack_RefreshUpdateResult);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PageEquip_UpdateSuitInfo>(CallBack_RefreshAllSuit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Suit_RefreshLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	public void RP_RequestData()
	{
		Model.Reset();
		FlushData_RefreshOperate();
		FlushData_RefreshWearData();
		FlushData_RefreshSeatSelect();
		FlushData_RefreshSuitList();
		FlushData_RefreshSuitSort();
	}

	public void RP_SwitchSuitPage()
	{
		Model.SetGroupId(0);
		Model.UpdateSuitDataList();
		FlushData_RefreshSeatSelect();
		FlushData_RefreshSuitList();
	}

	public void RP_SwitchGroupPage()
	{
		GetBindModel().SetGroupId(0);
	}

	public void RP_GotoUpgrade()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_SuitStorage });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgrade });
	}

	public void RP_SwitchPreBuddy()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Pop_ClosePop>()?.Invoke();
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		Buddy buddy = growupModel?.CurrentBuddy;
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection == null || collection.Length < 2)
		{
			return;
		}
		Buddy buddy2 = null;
		for (int i = 0; i < collection.Length; i++)
		{
			if (buddy.ID == collection[i].ID)
			{
				buddy2 = ((i != 0) ? collection[i - 1] : collection[collection.Length - 1]);
			}
		}
		if (buddy2 != null)
		{
			GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(buddy2.ID);
			if (data != null)
			{
				growupModel.SwitchBuddy(buddy2.ID);
				Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(data);
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
				Model.SortSuitList();
				FlushData_RefreshOperate();
				FlushData_RefreshWearData();
				FlushData_RefreshSuitList();
			}
		}
	}

	public void RP_SwitchNextBuddy()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Pop_ClosePop>()?.Invoke();
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		Buddy buddy = growupModel?.CurrentBuddy;
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection == null || collection.Length < 2)
		{
			return;
		}
		Buddy buddy2 = null;
		for (int i = 0; i < collection.Length; i++)
		{
			if (buddy.ID == collection[i].ID)
			{
				buddy2 = ((i != collection.Length - 1) ? collection[i + 1] : collection[0]);
			}
		}
		if (buddy2 != null)
		{
			growupModel.SwitchBuddy(buddy2.ID);
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(buddy.Data);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
			Model.SortSuitList();
			FlushData_RefreshOperate();
			FlushData_RefreshWearData();
			FlushData_RefreshSuitList();
		}
	}

	public void RP_LockWearSuit()
	{
		long currentSuit = Model.CurrentSuit;
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(currentSuit);
		CompSuitData suit = new CompSuitData(item);
		if (!suit.Valid())
		{
			return;
		}
		if (suit.Proto.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(suit.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateWearPopLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Unlock Suit Fail :: Item --> {suit.Proto.itemId}");
			});
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(suit.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateWearPopLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Lock Suit Fail :: Item --> {suit.Proto.itemId}");
			});
		}
	}

	public void RP_LockSelectSuit()
	{
		CompSuitData suit = Model.CurrentSelect;
		if (!suit.Valid())
		{
			return;
		}
		if (suit.Proto.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(suit.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSelectPopLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Unlock Suit Fail :: Item --> {suit.Proto.itemId}");
			});
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(suit.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSelectPopLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Lock Suit Fail :: Item --> {suit.Proto.itemId}");
			});
		}
	}

	public void RP_DiscardWearSuit()
	{
		long currentSuit = Model.CurrentSuit;
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(currentSuit);
		CompSuitData suit = new CompSuitData(item);
		if (suit.Valid())
		{
			long itemId = suit.Proto.itemId;
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
			Singleton<EquipManager>.Get().SetDiscardFlag(suit.Proto.itemId, !discardFlag, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshDiscard>()?.Invoke(suit);
			});
		}
	}

	public void RP_DiscardSelectSuit()
	{
		CompSuitData suit = Model.CurrentSelect;
		if (suit.Valid())
		{
			long itemId = suit.Proto.itemId;
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
			Singleton<EquipManager>.Get().SetDiscardFlag(suit.Proto.itemId, !discardFlag, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshDiscard>()?.Invoke(suit);
			});
		}
	}

	public void RP_MergeWearSuit()
	{
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(Model.CurrentSuit);
		if (item != null)
		{
			Singleton<DataModelManager>.Get().GetModel<SuitMergeModel>().CurrentSuit = new CompSuitData(item);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitMerge });
	}

	public void RP_MergeSelectSuit()
	{
		Singleton<DataModelManager>.Get().GetModel<SuitMergeModel>().CurrentSuit = Model.CurrentSelect;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitMerge });
	}

	public void RP_DecomposeWearSuit()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitDecompose });
	}

	public void RP_DecomposeSelectSuit()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitDecompose });
	}

	public void RP_SelectSeat(int seat)
	{
		CallBack_RefreshOwnPage(seat);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_SelectSeat>()?.Invoke(seat);
	}

	public void RP_WearSuit()
	{
		CompSuitData select = Model.CurrentSelect;
		if (!select.Valid())
		{
			return;
		}
		if (select.Owner != null)
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_PopConfirm_SuitWeared"), string.Empty, () =>
			{
				WearSuit(select);
			});
		}
		else
		{
			WearSuit(select);
		}
	}

	public void RP_SetOrder(SortType sortType, SortOrder order)
	{
		Model.FilterData.SetSortAndOrder(sortType, order);
	}

	public void RP_OpenFilter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()?.Invoke(Model.FilterData);
	}

	private void WearSuit(CompSuitData select)
	{
		Action success = () =>
		{
			Model.UpdateSuitDataList();
			CallBack_ClickSuitItem(-1);
			Model.SortSuitList();
			int seat = select.Suit.seat;
			Singleton<RedManager>.Get().UpdateCharacterSuitPosReplaceRed(seat);
			FlushData_RefreshWearData();
			FlushData_RefreshSuitList();
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_ChangeWear>()?.Invoke(new List<CompSuitData> { select });
		};
		CompSuitData suitData = Model.GetSuitData(select.Suit.seat);
		if (suitData.Valid() && select.Owner != null)
		{
			WearEquip(select.Owner.OwnerBuddy.ID, suitData.Proto.itemId, () =>
			{
				WearEquip(Model.CurrentBuddy.ID, select.Proto.itemId, success);
			});
		}
		else
		{
			WearEquip(Model.CurrentBuddy.ID, select.Proto.itemId, success);
		}
	}

	private void WearEquip(int buddyId, long itemId, Action success)
	{
		Singleton<EquipManager>.Get().WearEquip(buddyId, itemId, success, () =>
		{
			UnityEngine.Debug.LogError($"Wear Suit Fail :: Item --> {itemId}");
		});
	}

	public void RP_UnwearSuit()
	{
		long suitId = Model.CurrentSuit;
		Singleton<EquipManager>.Get().UnwearEquip(Model.CurrentBuddy.ID, suitId, () =>
		{
			ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(suitId);
			if (item != null && item.Csv.itemType == 103)
			{
				int seat = new CompSuitData(item).Suit.seat;
				Singleton<RedManager>.Get().UpdateCharacterSuitPosReplaceRed(seat);
				Model.UpdateSuitDataList();
				FlushData_RefreshWearData();
				FlushData_RefreshSuitList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_ChangeWear>()?.Invoke(null);
			}
		}, () =>
		{
			UnityEngine.Debug.LogError($"Unwear Suit Fail :: Item --> {suitId}");
		});
	}

	public void RP_WearAllSuit()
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
				ProtoData_Item suitA = dictionary.get_Item(data.groupId)[data.seat];
				dictionary.get_Item(data.groupId)[data.seat] = CompareSuit(suitA, list.get_Item(j));
			}
		}
		List<long> list2 = new List<long>();
		for (int k = 0; k < GlobalConfig.SUIT_SEAT_MAX; k++)
		{
			int slot = k + 1;
			long num = Model.CurrentBuddy.EquipWear[(EnumSuitSlot)slot];
			if (num > 0)
			{
				list2.Add(num);
			}
		}
		if (list2.Count > 0)
		{
			Model.CurrentBuddy.EquipWear.UpdateData_Unwear(list2);
		}
		long[] wearList = new long[GlobalConfig.SUIT_SEAT_MAX];
		List<int> list3 = new List<int>();
		for (int l = 0; l < GlobalConfig.SUIT_SEAT_MAX; l++)
		{
			list3.Add(l);
		}
		int num2 = 0;
		foreach (KeyValuePair<int, ProtoData_Item[]> item3 in dictionary)
		{
			int groupCount = GetGroupCount(item3.Value, list3);
			if (groupCount < 3)
			{
				continue;
			}
			if (num2 > 0)
			{
				ProtoData_Item[] array = dictionary.get_Item(num2);
				int groupCount2 = GetGroupCount(array, list3);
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
					ProtoData_Item mostValuableSuit = GetMostValuableSuit(item3.Value);
					ProtoData_Item mostValuableSuit2 = GetMostValuableSuit(array);
					ProtoData_Item protoData_Item = CompareSuit(mostValuableSuit, mostValuableSuit2);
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
		if (num2 > 0)
		{
			ProtoData_Item[] array2 = dictionary.get_Item(num2);
			if (array2 != null)
			{
				for (int m = 0; m < array2.Length; m++)
				{
					if (m < wearList.Length && array2[m] != null)
					{
						wearList[m] = array2[m].itemId;
					}
				}
			}
		}
		else
		{
			(int, int) tuple = (0, 0);
			foreach (KeyValuePair<int, ProtoData_Item[]> item4 in dictionary)
			{
				list3.Clear();
				for (int n = 0; n < GlobalConfig.SUIT_SEAT_MAX; n++)
				{
					list3.Add(n);
				}
				if (GetGroupCount(item4.Value, list3) != 2)
				{
					continue;
				}
				(int, int) tuple2 = (item4.Key, 0);
				ProtoData_Item[] array3 = dictionary.get_Item(item4.Key);
				for (int num3 = 0; num3 < array3.Length; num3++)
				{
					if (array3 != null && list3.Contains(num3))
					{
						list3.Remove(num3);
					}
				}
				foreach (KeyValuePair<int, ProtoData_Item[]> item5 in dictionary)
				{
					if (GetGroupCount(item4.Value, list3) != 2)
					{
						continue;
					}
					if (tuple2.Item2 > 0)
					{
						ProtoData_Item[] arrItem = dictionary.get_Item(tuple2.Item2);
						ProtoData_Item mostValuableSuit3 = GetMostValuableSuit(item5.Value);
						ProtoData_Item mostValuableSuit4 = GetMostValuableSuit(arrItem);
						ProtoData_Item protoData_Item2 = CompareSuit(mostValuableSuit3, mostValuableSuit4);
						if (protoData_Item2 != null)
						{
							GameData_EquipSuit data3 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(protoData_Item2.cItemId);
							if (data3 != null)
							{
								tuple2.Item2 = data3.groupId;
							}
						}
					}
					else
					{
						tuple2.Item2 = item4.Key;
					}
				}
				if (tuple.Item1 > 0)
				{
					if (tuple.Item2 > 0 && tuple2.Item2 > 0)
					{
						ProtoData_Item[] arrItem2 = dictionary.get_Item(tuple.Item1);
						ProtoData_Item mostValuableSuit5 = GetMostValuableSuit(item4.Value);
						ProtoData_Item mostValuableSuit6 = GetMostValuableSuit(arrItem2);
						ProtoData_Item protoData_Item3 = CompareSuit(mostValuableSuit5, mostValuableSuit6);
						if (protoData_Item3 != null)
						{
							GameData_EquipSuit data4 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(protoData_Item3.cItemId);
							if (data4 != null && tuple2.Item1 == data4.groupId)
							{
								tuple = tuple2;
							}
						}
					}
					else if (tuple.Item2 == 0)
					{
						tuple = tuple2;
					}
				}
				else
				{
					tuple = tuple2;
				}
			}
			if (tuple.Item1 > 0)
			{
				ProtoData_Item[] array4 = dictionary.get_Item(tuple.Item1);
				if (array4 != null)
				{
					for (int num4 = 0; num4 < array4.Length; num4++)
					{
						if (num4 < wearList.Length && array4[num4] != null)
						{
							wearList[num4] = array4[num4].itemId;
						}
					}
				}
				ProtoData_Item[] array5 = dictionary.get_Item(tuple.Item2);
				if (array5 != null)
				{
					for (int num5 = 0; num5 < array5.Length; num5++)
					{
						if (num5 < wearList.Length && array5[num5] != null)
						{
							wearList[num5] = array5[num5].itemId;
						}
					}
				}
			}
		}
		for (int num6 = 0; num6 < wearList.Length; num6++)
		{
			if (wearList[num6] > 0)
			{
				continue;
			}
			int num7 = num6 + 1;
			ProtoData_Item protoData_Item4 = null;
			for (int num8 = 0; num8 < list.Count; num8++)
			{
				GameData_EquipSuit data5 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(list.get_Item(num8).cItemId);
				if (data5 != null && data5.seat == num7)
				{
					protoData_Item4 = CompareSuit(protoData_Item4, list.get_Item(num6));
				}
			}
			if (protoData_Item4 != null)
			{
				wearList[num6] = protoData_Item4.itemId;
			}
		}
		List<long> target = new List<long>();
		for (int num9 = 0; num9 < wearList.Length; num9++)
		{
			if (wearList[num9] > 0)
			{
				target.Add(wearList[num9]);
			}
		}
		if (target.Count <= 0)
		{
			return;
		}
		Singleton<EquipManager>.Get().WearEquip(Model.CurrentBuddy.ID, target, () =>
		{
			Singleton<RedManager>.Get().UpdateAllCharacterSuitReplaceRed();
			FlushData_RefreshWearData();
			FlushData_RefreshSuitList();
			List<CompSuitData> list4 = new List<CompSuitData>();
			for (int num10 = 0; num10 < target.Count; num10++)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(wearList[num10]);
				CompSuitData item2 = new CompSuitData(item);
				if (item2.Valid())
				{
					list4.Add(item2);
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_ChangeWear>()?.Invoke(list4);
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
				FlushData_RefreshWearData();
				FlushData_RefreshSuitList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_ChangeWear>()?.Invoke(null);
			}, () =>
			{
				UnityEngine.Debug.LogError("One Key Unwear Suits Fail");
			});
		}
	}

	public void RP_UpgradeWear()
	{
		Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>().UpdateCurrentSuit(Model.CurrentSuit);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgrade });
	}

	public void RP_UpgradeSelect()
	{
		Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>().UpdateCurrentSuit(Model.CurrentSelectId);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgrade });
	}

	public void RP_CloseComparePage()
	{
		Model.SetCurrentSelect(-1);
	}

	public void RP_SetFilter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { Name_UI.UI_SuitStorage });
	}

	private void CallBack_UpdateSuit()
	{
		Model.UpdateSuitDataList();
		Model.SetCurrentSelect(-1);
		FlushData_RefreshSuitList();
	}

	private void CallBack_ClickSuitItem(int index)
	{
		Model.SetCurrentSelect(index);
		CompSuitData selectData = Model.GetSelectData();
		int activeEffect = 0;
		if (selectData.Valid())
		{
			List<VecInt2> suitGroupState = Model.CurrentBuddy.EquipWear.GetSuitGroupState();
			for (int i = 0; i < suitGroupState.Count; i++)
			{
				if (suitGroupState.get_Item(i).x == selectData.Group.ID)
				{
					activeEffect = suitGroupState.get_Item(i).y;
					break;
				}
			}
		}
		CompSuitGroupData groupData = new CompSuitGroupData(selectData.Group, activeEffect, 0);
		bool wear = false;
		if (selectData.Valid())
		{
			int seat = selectData.Suit.seat;
			wear = Model.CurrentBuddy.EquipWear[(EnumSuitSlot)seat] > 0;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSelectData>()?.Invoke(selectData, groupData, wear, Model.CurrentSuit <= 0);
		FlushData_RefreshSlotPop();
	}

	private void CallBack_RefreshOwnPage(int seat)
	{
		if (seat > 0)
		{
			if (Model.CurrentOwnSeat != seat)
			{
				Model.CurrentOwnSeat = seat;
			}
			Model.FilterData.OuterSetSeatSingle(seat);
			Model.UpdateSuitDataList();
			CallBack_ClickSuitItem(-1);
			FlushData_RefreshWearData();
			FlushData_RefreshSeatSelect();
			FlushData_RefreshSuitList();
		}
	}

	private void CallBack_CheckDetail(CompSuitData suit)
	{
		if (suit.Valid())
		{
			Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>().UpdateCurrentSuit(suit.Proto.itemId);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitDetail });
		}
	}

	private void CallBack_CancelSelect()
	{
		Model.SetCurrentSelect(-1);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSuitListSelect>()?.Invoke();
	}

	private void CallBack_RefreshSuitData(long itemId)
	{
		if (!Model.CurrentSelect.Valid())
		{
			CallBack_ClickSuitItem(-1);
		}
		Model.UpdateSuitDataList();
		Model.UpdateGroupDataList();
		if (Model.CurrentSelectId == itemId)
		{
			CompSuitData currentSelect = Model.CurrentSelect;
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdatePromoteData>()?.Invoke(currentSelect, wear: false);
		}
		if (Model.CurrentSuit == itemId)
		{
			CompSuitData currentSuitData = Model.CurrentSuitData;
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdatePromoteData>()?.Invoke(currentSuitData, wear: true);
		}
		FlushData_RefreshSuitList();
		FlushData_RefreshSeatSelect();
	}

	private void CallBack_ResetSuitSelect(string popName)
	{
		Model.SetCurrentSelect(-1);
		FlushData_RefreshSuitList();
	}

	private void CallBack_RefreshUpdateResult(ProtoData_Item ori, ProtoData_Item aft)
	{
		if (aft == null)
		{
			return;
		}
		if (aft.itemId == Model.CurrentSuit)
		{
			FlushData_RefreshWearData();
		}
		if (Model.CurrentSelect.Valid() && aft.itemId == Model.CurrentSelect.Proto.itemId)
		{
			CompSuitData currentSelect = Model.CurrentSelect;
			int activeEffect = 0;
			if (currentSelect.Valid())
			{
				List<VecInt2> suitGroupState = Model.CurrentBuddy.EquipWear.GetSuitGroupState();
				for (int i = 0; i < suitGroupState.Count; i++)
				{
					if (suitGroupState.get_Item(i).x == currentSelect.Group.ID)
					{
						activeEffect = suitGroupState.get_Item(i).y;
						break;
					}
				}
			}
			CompSuitGroupData groupData = new CompSuitGroupData(currentSelect.Group, activeEffect, 0);
			bool wear = false;
			if (currentSelect.Valid())
			{
				int seat = currentSelect.Suit.seat;
				wear = Model.CurrentBuddy.EquipWear[(EnumSuitSlot)seat] > 0;
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSelectData>()?.Invoke(currentSelect, groupData, wear, Model.CurrentSuit <= 0);
		}
		FlushData_RefreshSlotPop();
	}

	private void CallBack_RefreshAllSuit()
	{
		Model.UpdateSuitDataList();
		FlushData_RefreshWearData();
		FlushData_RefreshSuitList();
		if (!Model.CurrentSelect.Valid())
		{
			return;
		}
		CompSuitData currentSelect = Model.CurrentSelect;
		int activeEffect = 0;
		if (currentSelect.Valid())
		{
			List<VecInt2> suitGroupState = Model.CurrentBuddy.EquipWear.GetSuitGroupState();
			for (int i = 0; i < suitGroupState.Count; i++)
			{
				if (suitGroupState.get_Item(i).x == currentSelect.Group.ID)
				{
					activeEffect = suitGroupState.get_Item(i).y;
					break;
				}
			}
		}
		CompSuitGroupData groupData = new CompSuitGroupData(currentSelect.Group, activeEffect, 0);
		bool wear = false;
		if (currentSelect.Valid())
		{
			int seat = currentSelect.Suit.seat;
			wear = Model.CurrentBuddy.EquipWear[(EnumSuitSlot)seat] > 0;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSelectData>()?.Invoke(currentSelect, groupData, wear, Model.CurrentSuit <= 0);
		FlushData_RefreshSlotPop();
	}

	private void CallBack_RefreshLock(CompSuitData suit)
	{
		if (suit.Valid())
		{
			if (Model.CurrentSuit == suit.Proto.itemId)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateWearPopLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
			}
			else if (Model.CurrentSelectId == suit.Proto.itemId)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSelectPopLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
			}
			else
			{
				FlushData_RefreshSuitList();
			}
		}
	}

	private void CallBack_RefreshDiscard(CompSuitData suit)
	{
		if (suit.Valid())
		{
			long itemId = suit.Proto.itemId;
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
			if (Model.CurrentSuit == suit.Proto.itemId)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateWearPopDiscard>()?.Invoke(suit.Proto.itemId, discardFlag);
			}
			else if (Model.CurrentSelectId == suit.Proto.itemId)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSelectPopDiscard>()?.Invoke(suit.Proto.itemId, discardFlag);
			}
			else
			{
				FlushData_RefreshSuitList();
			}
		}
	}

	private void FlushData_RefreshOperate()
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null && !currentBuddy.IsVirtual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_EnableOperate>()?.Invoke(enabled: true);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_EnableOperate>()?.Invoke(enabled: false);
		}
	}

	private void FlushData_RefreshWearData()
	{
		if (Model.CurrentBuddy == null)
		{
			return;
		}
		long currentSuit = Model.CurrentSuit;
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(currentSuit);
		if (protoData_Item == null)
		{
			protoData_Item = Singleton<EquipManager>.Get().GetVirtualEquip(currentSuit);
		}
		CompSuitData suitData = new CompSuitData(protoData_Item);
		int activeEffect = 0;
		if (suitData.Valid())
		{
			List<VecInt2> suitGroupState = Model.CurrentBuddy.EquipWear.GetSuitGroupState();
			for (int i = 0; i < suitGroupState.Count; i++)
			{
				if (suitGroupState.get_Item(i).x == suitData.Group.ID)
				{
					activeEffect = suitGroupState.get_Item(i).y;
					break;
				}
			}
		}
		CompSuitGroupData groupData = new CompSuitGroupData(suitData.Group, activeEffect, 0);
		bool wear = false;
		if (suitData.Valid())
		{
			int seat = suitData.Suit.seat;
			wear = Model.CurrentBuddy.EquipWear[(EnumSuitSlot)seat] > 0;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateWearData>()?.Invoke(suitData, groupData, wear, !Model.CurrentBuddy.IsVirtual);
		FlushData_RefreshSlotPop();
	}

	private void FlushData_RefreshSlotPop()
	{
		bool slot = Model.CurrentSuit <= 0 || Model.CurrentSelectId <= 0;
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_EnableSlot>()?.Invoke(slot);
		if (Model.CurrentSelectId > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_OffsetSelectData>()?.Invoke(Model.CurrentSuit <= 0);
		}
	}

	private void FlushData_RefreshSeatSelect()
	{
		List<int> list = Model.FilterData.Filters.get_Item(FiltType.Seat);
		bool[] array = new bool[GlobalConfig.SUIT_SEAT_MAX];
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i) - 1;
			if (num >= 0 && num < array.Length)
			{
				array[num] = true;
			}
		}
		Model.UpdateSuitDataList();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Suit_UpdateSeat>()?.Invoke(array);
	}

	private void FlushData_RefreshSuitList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSuitList>()?.Invoke();
	}

	private void FlushData_RefreshSuitSort()
	{
		List<SortType> list = new List<SortType>();
		for (int i = 0; i < Model.FilterData.Types.Count; i++)
		{
			list.Add(Model.FilterData.Types.get_Item(i));
		}
		List<string> list2 = new List<string>();
		int idx = 0;
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j) == SortType.Star)
			{
				list2.Add(GLMisc.GetSortTypeText(list.get_Item(j), isSuit: true));
			}
			else
			{
				list2.Add(GLMisc.GetSortTypeText(list.get_Item(j)));
			}
			if (list.get_Item(j) == Model.FilterData.CurrentType)
			{
				idx = j;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSuitSorter>()?.Invoke(list, list2, Model.FilterData.Order, idx);
	}

	private int GetGroupCount(ProtoData_Item[] arr, List<int> slots)
	{
		int num = 0;
		if (slots != null && arr != null)
		{
			for (int i = 0; i < slots.Count; i++)
			{
				if (slots.get_Item(i) < arr.Length && arr[i] != null)
				{
					num++;
				}
			}
		}
		return num;
	}

	private ProtoData_Item GetMostValuableSuit(ProtoData_Item[] arrItem)
	{
		ProtoData_Item protoData_Item = null;
		if (arrItem != null)
		{
			for (int i = 0; i < arrItem.Length; i++)
			{
				if (arrItem[i] != null && arrItem[i].Csv != null)
				{
					protoData_Item = CompareSuit(protoData_Item, arrItem[i]);
				}
			}
		}
		return protoData_Item;
	}

	private ProtoData_Item CompareSuit(ProtoData_Item suitA, ProtoData_Item suitB)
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
