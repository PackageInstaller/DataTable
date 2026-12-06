using System.Collections.Generic;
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

public class Ctrl_SuitDecompose : UIController<SuitDecomposeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitDecompose_ClickItem>(CallBack_ClickItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitDecompose_ItemSorterClick>(CallBack_SorterClick);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__PopSuitFilter_Confirm>(CallBack_ConfirmFilter);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitDecompose_ClickItem>(CallBack_ClickItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitDecompose_ItemSorterClick>(CallBack_SorterClick);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__PopSuitFilter_Confirm>(CallBack_ConfirmFilter);
	}

	public void RP_GetDecomposeData()
	{
		FlushData_UpdateProduct();
		FlushData_UpdateSelectCount();
		FlushData_RefreshSeatSelect();
	}

	public void RP_Decompose()
	{
		SuitDecomposeModel decomposeModel = GetBindModel();
		if (decomposeModel.GetSelectItemCount() == 0)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.DecomposeEmpty,
				string.Empty
			});
			return;
		}
		Singleton<EquipManager>.Get().DecomposeSuit(decomposeModel.SelectItemList, (ProtoData_UseItem[] useItems, ProtoData_Item[] getItems) =>
		{
			CommonUI.ShowRewardList(new List<ProtoData_Item>(getItems));
			decomposeModel.UpdateSuitDataList();
			decomposeModel.SelectItemList.Clear();
			SuitStorageModel suitStorageModel = Singleton<DataModelManager>.Get().ReferModel<SuitStorageModel>();
			suitStorageModel?.UpdateSuitDataList();
			suitStorageModel?.UpdateGroupDataList();
			FlushData_UpdateProduct();
			FlushData_UpdateSelectCount();
			FlushData_RefreshSuitList();
		}, () =>
		{
			UnityEngine.Debug.LogError("Decompose Suit Fail");
		});
	}

	public void RP_SetFilter()
	{
		SuitDecomposeModel bindModel = GetBindModel();
		Singleton<SignalManager>.Get().Find<Signal_UI__PopSuitFilter>()?.Invoke(Name_UI.UI_SuitDecompose, bindModel.SeatFilterArr, bindModel.StarFilterArr, bindModel.HideWear);
	}

	public void RP_QuickSelect()
	{
		SuitDecomposeModel bindModel = GetBindModel();
		List<CompSuitData> suitDataList = bindModel.SuitDataList;
		if (suitDataList == null || suitDataList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < suitDataList.Count; i++)
		{
			if (suitDataList.get_Item(i).Valid() && suitDataList.get_Item(i).Rarity < 4 && suitDataList.get_Item(i).Proto.level <= 1)
			{
				bindModel.AddItem(suitDataList.get_Item(i).Proto.itemId, 1);
			}
		}
		FlushData_RefreshSuitList();
		FlushData_UpdateProduct();
		FlushData_UpdateSelectCount();
	}

	public void RP_SelectSeat(int seat)
	{
		GetBindModel().SingleSetSeatFilter(seat);
		FlushData_RefreshSeatSelect();
		FlushData_RefreshSuitList();
		FlushData_UpdateProduct();
		FlushData_UpdateSelectCount();
	}

	private void CallBack_ClickItem(int index)
	{
		SuitDecomposeModel bindModel = GetBindModel();
		if (index >= bindModel.SuitDataList.Count)
		{
			return;
		}
		CompSuitData compSuitData = bindModel.SuitDataList.get_Item(index);
		if (!compSuitData.Valid())
		{
			return;
		}
		if (bindModel.GetSelectItemCount(compSuitData.Proto.itemId) > 0)
		{
			bindModel.ReduceItem(compSuitData.Proto.itemId, 1);
		}
		else
		{
			if (compSuitData.Proto.locked == 1)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.LockTip,
					string.Empty
				});
				return;
			}
			if (compSuitData.Owner != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.WearTip,
					string.Empty
				});
				return;
			}
			bindModel.AddItem(compSuitData.Proto.itemId, 1);
		}
		FlushData_UpdateProduct();
		FlushData_UpdateSelectCount();
	}

	private void CallBack_SorterClick(List<SortType> sort, SortOrder order)
	{
		GetBindModel().RefreshSorter(sort, order);
		FlushData_RefreshSuitList();
	}

	private void CallBack_ConfirmFilter(string ui, bool[] seatFilter, bool[] starFilter, bool hideWear)
	{
		if (!(ui != Name_UI.UI_SuitDecompose))
		{
			GetBindModel().SetFilterForce(seatFilter, starFilter, hideWear);
			FlushData_RefreshSeatSelect();
			FlushData_RefreshSuitList();
		}
	}

	private void FlushData_UpdateProduct()
	{
		List<CompItemData> decomposeReward = GetDecomposeReward();
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitDecompose_UpdateProduct>()?.Invoke(decomposeReward);
	}

	private void FlushData_UpdateSelectCount()
	{
		SuitDecomposeModel bindModel = GetBindModel();
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitDecompose_UpdateSelect>()?.Invoke(bindModel.SelectItemList.Count);
	}

	private void FlushData_RefreshSuitList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitDecompose_UpdateSuitList>()?.Invoke();
	}

	private void FlushData_RefreshSeatSelect()
	{
		SuitDecomposeModel bindModel = GetBindModel();
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitDecompose_UpdateFilter>()?.Invoke(bindModel.SeatFilterArr);
	}

	private List<CompItemData> GetDecomposeReward()
	{
		SuitDecomposeModel bindModel = GetBindModel();
		List<CompItemData> list = new List<CompItemData>();
		List<Vector2> list2 = new List<Vector2>();
		for (int i = 0; i < bindModel.SelectItemList.Count; i++)
		{
			ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(bindModel.SelectItemList.get_Item(i).x);
			if (item == null)
			{
				continue;
			}
			GameData_Item csv = item.Csv;
			if (csv == null || csv.itemType != 103)
			{
				continue;
			}
			List<Vector2> suitDecomposition = DataMisc.GetSuitDecomposition(item.level, csv.rare, bindModel.SelectItemList.get_Item(i).y);
			int count = list2.Count;
			for (int j = 0; j < suitDecomposition.Count; j++)
			{
				Vector2 item2 = suitDecomposition.get_Item(j);
				if (item2.x == 0f || item2.y <= 0f)
				{
					continue;
				}
				bool flag = false;
				for (int k = 0; k < count; k++)
				{
					if (list2.get_Item(k).x == item2.x)
					{
						list2.set_Item(k, new Vector2(list2.get_Item(k).x, list2.get_Item(k).y + item2.y));
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list2.Add(item2);
				}
			}
		}
		for (int l = 0; l < list2.Count; l++)
		{
			Vector2 vector = list2.get_Item(l);
			if (vector.x > 0f && vector.y > 0f)
			{
				list.Add(new CompItemData(new ProtoData_Item((int)vector.x, (int)vector.y)));
			}
		}
		return list;
	}
}
