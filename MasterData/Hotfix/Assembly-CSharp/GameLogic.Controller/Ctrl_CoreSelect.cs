using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_CoreSelect : UIController<CoreSelectModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public CompWeaponData GetCurrSelectCore()
	{
		return Model.CurrSelectCore;
	}

	public void RP_RequestData()
	{
		Model.UpdateCoreDataList();
		Model.CurrSelectItem = new ProtoData_Item(null);
		FlushData_RefreshCurrPage();
		FlushData_RefreshItemSort();
		FlushData_RefreshItemList();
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

	public void RP_SureSelect(Action action)
	{
		if (CheckExistEquipedCore(Model.SelectItemList))
		{
			CommonUI.ShowConfirmTips(GLMisc.StringText("UI_CoreEquipedTips"), string.Empty, null, clickSpace: false);
			return;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_SureSelect>()?.Invoke(Model.SelectItemList);
		action?.Invoke();
	}

	public void RP_CoreLock(Action action)
	{
		ProtoData_Item protoData = Model.CurrSelectItem;
		if (!protoData.Valid())
		{
			return;
		}
		if (protoData.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(protoData.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_LockChange>()?.Invoke(protoData);
				action?.Invoke();
			}, null);
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(protoData.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_LockChange>()?.Invoke(protoData);
				action?.Invoke();
			}, null);
		}
	}

	public void RP_SelectItemFake(ProtoData_Item selectItem)
	{
		Model.CurrSelectItem = selectItem;
		if (Model.CurrStrengthPage == CoreStrengthPage.Upgrade && CheckUpgradeItemIsMax())
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_CoreText23"));
			FlushData_RefreshCurrPage();
		}
	}

	public void RP_SelectItem(ProtoData_Item selectItem, Action success)
	{
		Model.CurrSelectItem = selectItem;
		if (Model.CurrStrengthPage == CoreStrengthPage.Upgrade && CheckUpgradeItemIsMax())
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_CoreText23"));
			FlushData_RefreshCurrPage();
		}
		else if (Model.AddSelectItem(selectItem))
		{
			success?.Invoke();
			FlushData_RefreshCurrPage();
		}
		else
		{
			FlushData_RefreshCurrPage();
		}
	}

	public void RP_ReduceItem(ProtoData_Item selectItem, Action success)
	{
		if (Model.ReduceSelectItem(selectItem))
		{
			success?.Invoke();
			FlushData_RefreshCurrPage();
		}
	}

	private void FlushData_RefreshCurrPage()
	{
		if (Model.CurrStrengthPage == CoreStrengthPage.Upgrade)
		{
			FlushData_RefreshUpgradeData();
		}
		else
		{
			FlushData_RefreshAwakenData();
		}
	}

	private void FlushData_RefreshUpgradeData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateCoreInfo>()?.Invoke(Model.CurrSelectItem);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateUpgradePage>()?.Invoke(Model.SelectItemList, Model.CurrSelectCore);
	}

	private void FlushData_RefreshAwakenData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateCoreInfo>()?.Invoke(Model.CurrSelectItem);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateAwakenPage>()?.Invoke(Model.SelectItemList, Model.CurrSelectCore);
	}

	private void FlushData_RefreshItemSort()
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
			list2.Add(GLMisc.GetSortTypeText(list.get_Item(j)));
			if (list.get_Item(j) == Model.FilterData.CurrentType)
			{
				idx = j;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateItemSorter>()?.Invoke(list, list2, Model.FilterData.Order, idx);
	}

	private void FlushData_RefreshItemList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateItemList>()?.Invoke(Model.AllItemList, Model.SelectItemList);
	}

	private bool CheckUpgradeItemIsMax()
	{
		int level = Model.CurrSelectCore.Proto.level;
		int iD = Model.CurrSelectCore.Item.ID;
		int equipLvEdge = DataMisc.GetEquipLvEdge(iD, Model.CurrSelectCore.Proto.level_break);
		int curexp = Model.CurrSelectCore.Proto.curexp;
		int num = DataMisc.GetBetweenEquipLevelExp(iD, level, equipLvEdge) - curexp;
		int num2 = 0;
		for (int i = 0; i < Model.SelectItemList.Count; i++)
		{
			ProtoData_Item protoData_Item = Model.SelectItemList.get_Item(i);
			if (protoData_Item.Csv.itemType == 23)
			{
				int itemEffectValue = DataMisc.GetItemEffectValue(protoData_Item.cItemId);
				num2 += itemEffectValue * protoData_Item.selectNum;
			}
			else
			{
				num2 += DataMisc.GetEquipSupplyExp(new CompWeaponData(protoData_Item));
			}
		}
		return num2 >= num;
	}

	private bool CheckExistEquipedCore(List<ProtoData_Item> selectList)
	{
		if (selectList != null)
		{
			for (int i = 0; i < selectList.Count; i++)
			{
				if (Singleton<EquipManager>.Get().GetEquipOwner(selectList.get_Item(i).itemId) != null)
				{
					return true;
				}
			}
		}
		return false;
	}
}
