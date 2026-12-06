using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_SuitMerge : UIController<SuitMergeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitMerge_ClickSuitItem>(CallBack_ClickSuitItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitMerge_ClickSuitGroup>(CallBack_SelectGroup);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitMerge_ItemSorterClick>(CallBack_SorterClick);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitMerge_ClickSuitItem>(CallBack_ClickSuitItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitMerge_ClickSuitGroup>(CallBack_SelectGroup);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitMerge_ItemSorterClick>(CallBack_SorterClick);
	}

	public void RP_RequestData()
	{
		Model.SetGroupId(0);
		Model.UpdateSuitDataList();
		Model.UpdateGroupDataList();
		FlushData_RefreshWearData();
		FlushData_RefreshSelectData();
		FlushData_RefrehGroupSwitchLabel(check: false);
		FlushData_RefreshSeatSelect();
		FlushData_RefreshSuitList();
		FlushData_RefreshGroupList();
	}

	private void CallBack_ClickSuitItem(int index)
	{
		CompSuitData suit = Model.GetDataByIndex(index);
		if (!suit.Valid())
		{
			return;
		}
		if (!Model.Merging)
		{
			Model.CurrentSuit = suit;
			Model.UpdateSuitDataList();
			Model.UpdateGroupDataList();
			FlushData_RefreshWearData();
			FlushData_RefreshSuitList();
			FlushData_RefreshGroupList();
			return;
		}
		if (suit.Proto.locked == 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LockTip,
				string.Empty
			});
			return;
		}
		if (suit.Owner != null)
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_ContinueUse"), string.Empty, () =>
			{
				Singleton<EquipManager>.Get().UnwearEquip(suit.Owner.OwnerBuddy.ID, suit.Proto.itemId, () =>
				{
					Model.SetCurrentSelectIndex(index);
					FlushData_RefreshSelectData();
					FlushData_RefreshSelectWear();
				}, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
					{
						"UI_UnWearFail",
						string.Empty
					});
				});
			});
		}
		Model.SetCurrentSelectIndex(index);
		FlushData_RefreshSelectData();
	}

	private void CallBack_SelectGroup(int index)
	{
		if (index >= 0 && index < Model.GroupDataList.Count)
		{
			Model.SetGroupId(Model.GroupDataList.get_Item(index).ID);
			FlushData_RefrehGroupSwitchLabel(check: true);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMerge_SelectGroup>()?.Invoke();
		}
	}

	private void CallBack_SorterClick(List<SortType> sort, SortOrder order)
	{
		Model.RefreshSorter(sort, order);
		FlushData_RefreshSuitList();
	}

	private void FlushData_RefreshWearData()
	{
		CompSuitData currentSuit = Model.CurrentSuit;
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMerge_UpdateWearData>()?.Invoke(currentSuit);
	}

	private void FlushData_RefreshSelectData()
	{
		Model.GetCurrentSelect();
	}

	private void FlushData_RefreshSuitList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMerge_UpdateSuitList>()?.Invoke();
	}

	private void FlushData_RefreshGroupList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMerge_UpdateGroupList>()?.Invoke();
	}

	private void FlushData_RefreshSeatSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMerge_UpdateSeatSelect>()?.Invoke(Model.SeatFilterArr);
	}

	private void FlushData_RefrehGroupSwitchLabel(bool check)
	{
		GameData_EquipSuitGroup gameData_EquipSuitGroup = null;
		bool all = false;
		if (Model.CurrentGroupId > 0)
		{
			gameData_EquipSuitGroup = DataMisc.GetEquipSuitGroupData(Model.CurrentGroupId);
		}
		else
		{
			all = check;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMerge_UpdateGroupSwitch>()?.Invoke(gameData_EquipSuitGroup, all);
	}

	private void FlushData_RefreshSelectWear()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMerge_UpdateSelectSuitWear>()?.Invoke();
	}
}
