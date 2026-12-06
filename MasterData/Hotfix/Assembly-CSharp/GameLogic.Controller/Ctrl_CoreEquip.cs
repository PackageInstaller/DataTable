using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_CoreEquip : UIController<CoreEquipModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_SelectCore>(CallBack_SelectCore);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StrengthCore_UpgradeCoreSuccess>(CallBack_UpgradeCoreSuccess);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StrengthCore_BreakCoreSuccess>(CallBack_BreakCoreSuccess);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StrengthCore_AwakenCoreSuccess>(CallBack_AwakenCoreSuccess);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_SelectCore>(CallBack_SelectCore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StrengthCore_UpgradeCoreSuccess>(CallBack_UpgradeCoreSuccess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StrengthCore_BreakCoreSuccess>(CallBack_BreakCoreSuccess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StrengthCore_AwakenCoreSuccess>(CallBack_AwakenCoreSuccess);
	}

	public void CallBack_SelectCore(CompWeaponData coreData)
	{
		Model.CurrSelectCore = coreData;
		FlushData_RefreshCoreData();
	}

	public void CallBack_UpgradeCoreSuccess(CompWeaponData coreData)
	{
		Model.UpdateCoreDataList();
		FlushData_RefreshCoreList();
		if (Model.CurrSelectCore.Proto.itemId == coreData.Proto.itemId)
		{
			FlushData_RefreshCoreData();
		}
	}

	public void CallBack_BreakCoreSuccess(CompWeaponData coreData)
	{
		Model.UpdateCoreDataList();
		FlushData_RefreshCoreList();
		if (Model.CurrSelectCore.Proto.itemId == coreData.Proto.itemId)
		{
			FlushData_RefreshCoreData();
		}
	}

	public void CallBack_AwakenCoreSuccess(CompWeaponData coreData)
	{
		Model.UpdateCoreDataList();
		FlushData_RefreshCoreList();
		if (Model.CurrSelectCore.Proto.itemId == coreData.Proto.itemId)
		{
			FlushData_RefreshCoreData();
		}
	}

	public void CallBack_UpdateCoreList()
	{
		Model.UpdateCoreDataList();
		FlushData_RefreshCoreList();
	}

	public void RP_RequestData()
	{
		Model.Reset();
		Model.UpdateCoreDataList();
		Model.SetDefaultSelect();
		FlushData_RefreshCoreList();
		FlushData_RefreshSuitSort();
		FlushData_RefreshCoreData();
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

	public void RP_CoreLock()
	{
		CompWeaponData coreData = Model.CurrSelectCore;
		if (!coreData.Valid())
		{
			return;
		}
		if (coreData.Proto.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(coreData.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_LockChange>()?.Invoke(coreData.Proto);
			}, null);
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(coreData.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_LockChange>()?.Invoke(coreData.Proto);
			}, null);
		}
	}

	public void RP_CoreReplace(Action finish)
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		CompWeaponData selectCore = Model.CurrSelectCore;
		if (currentBuddy == null || !selectCore.Valid())
		{
			return;
		}
		int buddyId = currentBuddy.ID;
		long curWearItemId = currentBuddy.EquipWear[EnumEquipSlot.Core];
		long curSelectItemId = selectCore.Proto.itemId;
		if (selectCore.Wear != null && selectCore.Wear != currentBuddy.BindChar)
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("UI_RequestCoreWear", selectCore.Wear.Name), Localization.Get("CS_AutoExportText130"), () =>
			{
				ReplaceEquip(buddyId, curWearItemId, curSelectItemId, selectCore.Wear.OwnerBuddy.ID);
			});
		}
		else if (curWearItemId == curSelectItemId)
		{
			UnwearEquip(buddyId, curSelectItemId);
		}
		else
		{
			finish = ((curWearItemId == 0L) ? null : finish);
			WearEquip(buddyId, curSelectItemId, finish);
		}
	}

	public void RP_CoreUpgrade()
	{
		CoreStrengthModel model = Singleton<DataModelManager>.Get().GetModel<CoreStrengthModel>();
		model.CurrentBuddy = Model.CurrentBuddy;
		model.UpdateCurrentCore(Model.CurrSelectCore);
		model.CurrSelectPage = CoreStrengthPage.Upgrade;
		model.SelectItemList.Clear();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreStrength });
	}

	public Buddy GetCurrBuddy()
	{
		return Model.CurrentBuddy;
	}

	public CompWeaponData GetCurrSelectCore()
	{
		return Model.CurrSelectCore;
	}

	public List<CompWeaponData> GetCoreDataList()
	{
		return Model.CoreDataList;
	}

	public void ReplaceEquip(int buddyId, long myEquipId, long tarEquipId, int tarBuddyId, Action finish = null)
	{
		if (myEquipId == 0L)
		{
			WearEquip(buddyId, tarEquipId, finish);
			return;
		}
		Singleton<EquipManager>.Get().WearEquip(buddyId, tarEquipId, () =>
		{
			WearEquip(tarBuddyId, myEquipId, finish);
		}, () =>
		{
			UnityEngine.Debug.LogError($"Replace Equip Fail :: Item --> {tarEquipId}");
		});
	}

	public void WearEquip(int buddyId, long equipId, Action finish = null)
	{
		Singleton<EquipManager>.Get().WearEquip(buddyId, equipId, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(Model.CurrSelectCore);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_WearEquip>()?.Invoke(Model.CurrSelectCore, Model.CurrentBuddy);
			Model.UpdateCoreDataList();
			FlushData_RefreshCoreList();
			CommonUI.ShowFloatText(GLMisc.StringText("UI_CoreEquipSuccess"));
			Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
			Singleton<RedManager>.Get().UpdateCharacterCoreLevelUpRed(Model.CurrentBuddy);
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreWearRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
			finish?.Invoke();
		}, () =>
		{
			UnityEngine.Debug.LogError($"Replace Equip Fail :: Item --> {equipId}");
		});
	}

	public void UnwearEquip(int buddyId, long equipId)
	{
		Singleton<EquipManager>.Get().UnwearEquip(buddyId, equipId, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(new CompWeaponData(null));
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_WearEquip>()?.Invoke(Model.CurrSelectCore, Model.CurrentBuddy);
			Model.UpdateCoreDataList();
			FlushData_RefreshCoreList();
			Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
			Singleton<RedManager>.Get().UpdateCharacterCoreLevelUpRed(Model.CurrentBuddy);
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreWearRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
		}, () =>
		{
			UnityEngine.Debug.LogError($"Replace Equip Fail :: Item --> {equipId}");
		});
	}

	private void FlushData_RefreshCoreData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_UpdateCoreInfo>()?.Invoke(Model.CurrSelectCore, Model.CurrentBuddy);
	}

	private void FlushData_RefreshCoreList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_UpdateCoreList>()?.Invoke(Model.CoreDataList);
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
			list2.Add(GLMisc.GetSortTypeText(list.get_Item(j)));
			if (list.get_Item(j) == Model.FilterData.CurrentType)
			{
				idx = j;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_UpdateCoreSorter>()?.Invoke(list, list2, Model.FilterData.Order, idx);
	}
}
