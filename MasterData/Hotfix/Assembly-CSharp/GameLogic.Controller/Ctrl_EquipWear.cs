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

public class Ctrl_EquipWear : UIController<EquipWearModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__EquipWear_ClickItemList>(CallBack_ClickItemList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_ItemSorterClick>(CallBack_ClickItemSorter);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SwitchBuddy>(CallBack_RefreshBuddy);
		Singleton<SignalManager>.Get().Subscribe<Signal_EquipAwake_AwakeSuccess>(CallBack_RefreshEquip);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__EquipWear_ClickItemList>(CallBack_ClickItemList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_ItemSorterClick>(CallBack_ClickItemSorter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SwitchBuddy>(CallBack_RefreshBuddy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EquipAwake_AwakeSuccess>(CallBack_RefreshEquip);
	}

	public Buddy GetCurrBuddy()
	{
		return GetBindModel().CurrentBuddy;
	}

	public byte RP_GetFilterSoulType()
	{
		return GetBindModel().SoulType;
	}

	public void RP_InitBuddy()
	{
		EquipWearModel bindModel = GetBindModel();
		if (bindModel.CurrentBuddy != null)
		{
			return;
		}
		GrowupModel model = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
		if ((model.Ori != model.Current || bindModel.CurrentBuddy == null) && model.GetBuddyData(model.Current) != null)
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(model.Current);
			if (buddy != null)
			{
				bindModel.CurrentBuddy = buddy;
			}
		}
	}

	public void RP_InitCommonFilter()
	{
		EquipWearModel bindModel = GetBindModel();
		Singleton<SignalManager>.Get().Find<Signal_UI__CommonFilterInitState>()?.Invoke(bindModel.SoulType, bindModel.SortType, bindModel.SortOrder, bindModel.HideWear, bindModel.HideLock, bindModel.StarNum);
	}

	public void RP_GetSelectData()
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		ProtoData_Item current = null;
		if (currentBuddy != null)
		{
			current = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(currentBuddy.EquipWear[EnumEquipSlot.Core]);
		}
		ProtoData_Item selectEquip = Model.SelectEquip;
		FlushData_RefreshBaseInfo(Model.WeaponList.Count == 0, current, selectEquip, Model.CurrentBuddy.BindChar);
		FlushData_RefreshCurrentCharacter();
	}

	public void CallBack_FilterAction(byte soulType, List<SortType> sortType, SortOrder sortOrder, byte starNum)
	{
		GetBindModel().RefreshSorter(soulType, sortType, sortOrder, starNum);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateEquipList>()?.Invoke(-1L);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Sorter_RefreshText>()?.Invoke(sortType.get_Item(0), sortOrder);
	}

	public void CallBack_ResetAction()
	{
		GetBindModel().RefreshSorter(0, new List<SortType> { SortType.Level }, SortOrder.Ascend, 0);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateEquipList>()?.Invoke(-1L);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Sorter_RefreshText>()?.Invoke(SortType.Level, SortOrder.Ascend);
	}

	public void CallBack_SetHidden(bool wearStage, bool lockStage)
	{
		EquipWearModel bindModel = GetBindModel();
		if (wearStage != bindModel.HideWear)
		{
			bindModel.HideWear = wearStage;
		}
		bindModel.RefreshItemListData(lockStage);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateEquipList>()?.Invoke(-1L);
	}

	public void RP_GotoDetail()
	{
		Singleton<DataModelManager>.Get().GetModel<EquipViewModel>().ShowEquip = Model.SelectEquip;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipView });
	}

	public void RP_Replace()
	{
		EquipWearModel bindModel = GetBindModel();
		if (bindModel.SelectEquip == null || bindModel.CurrentBuddy == null)
		{
			return;
		}
		Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(bindModel.SelectEquip.itemId);
		if (equipOwner != null && bindModel.CurrentBuddy.BindChar != equipOwner)
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_RequestCoreWear"), string.Empty, () =>
			{
				Replace();
			});
		}
		else
		{
			Replace();
		}
	}

	private void Replace()
	{
		if (Model.SelectEquip == null || Model.CurrentBuddy == null)
		{
			return;
		}
		long selectEquipId = Model.SelectEquip.itemId;
		Buddy owner = Model.CurrentBuddy;
		if (owner.EquipWear[EnumEquipSlot.Core] != Model.SelectEquip.itemId)
		{
			Singleton<EquipManager>.Get().WearEquip(owner.ID, selectEquipId, () =>
			{
				CompWeaponData weaponData = new CompWeaponData(Model.SelectEquip);
				Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(weaponData);
				FlushData_RefreshBaseInfo(none: false, weaponData.Proto, Model.SelectEquip, owner.BindChar);
				Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreWearRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
			}, () =>
			{
				UnityEngine.Debug.LogError($"Replace Equip Fail :: Item --> {selectEquipId}");
			});
		}
		else
		{
			Singleton<EquipManager>.Get().UnwearEquip(owner.ID, selectEquipId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(new CompWeaponData(null));
				FlushData_RefreshBaseInfo(none: false, null, Model.SelectEquip, owner.BindChar);
				Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreWearRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
			}, () =>
			{
				UnityEngine.Debug.LogError($"Replace Equip Fail :: Item --> {selectEquipId}");
			});
		}
	}

	public void RP_GotoAwake()
	{
		Singleton<DataModelManager>.Get().GetModel<EquipAwakeModel>().CurrentEquip = Model.SelectEquip;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipAwake });
	}

	public void RP_SetLock()
	{
		ProtoData_Item equip = Model.SelectEquip;
		if (equip == null)
		{
			return;
		}
		if (equip.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(equip.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateLock>()?.Invoke(equip);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Unlock Equip Fail :: Item --> {equip.itemId}");
			});
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(equip.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateLock>()?.Invoke(equip);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Lock Suit Fail :: Item --> {equip.itemId}");
			});
		}
	}

	public void RP_ChangeBuddy()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BuddySwitch });
	}

	private void CallBack_ClickItemList(int dataIndex)
	{
		EquipWearModel bindModel = GetBindModel();
		if (dataIndex >= 0 && dataIndex < bindModel.WeaponList.Count)
		{
			CompWeaponData compWeaponData = bindModel.WeaponList.get_Item(dataIndex);
			if (compWeaponData.Valid())
			{
				bindModel.SelectEquip = compWeaponData.Proto;
				RP_GetSelectData();
			}
		}
	}

	private void CallBack_ClickItemSorter(List<SortType> type, SortOrder order)
	{
		GetBindModel().RefreshSorter(type, order);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateEquipList>()?.Invoke(-1L);
	}

	private void FlushData_RefreshCurrentCharacter()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateCharacter>()?.Invoke(Model.CurrentBuddy.BindChar);
	}

	private void FlushData_RefreshBaseInfo(bool none, ProtoData_Item current, ProtoData_Item select, Character own)
	{
		CompWeaponData weaponData = new CompWeaponData(select);
		if (select == null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_IsEmpty>()?.Invoke(none);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateBaseData>()?.Invoke(weaponData);
			EquipWearModel bindModel = GetBindModel();
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateSkillData>()?.Invoke(weaponData, bindModel.CurrentBuddy);
			if (current != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateOperate>()?.Invoke(current.itemId, 0L);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateOperate>()?.Invoke(0L, 0L);
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_IsEmpty>()?.Invoke(none);
			if (current != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateOperate>()?.Invoke(current.itemId, select.itemId);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateOperate>()?.Invoke(0L, select.itemId);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateBaseData>()?.Invoke(weaponData);
			EquipWearModel bindModel2 = GetBindModel();
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateSkillData>()?.Invoke(weaponData, bindModel2.CurrentBuddy);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateEquipList>()?.Invoke(own.OwnerBuddy.EquipWear[EnumEquipSlot.Core]);
	}

	private void CallBack_RefreshBuddy(GameData_CharacterPlayer buddyData)
	{
		if (buddyData != null)
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyData.ID);
			if (buddy != null)
			{
				Model.CurrentBuddy = buddy;
				RP_GetSelectData();
			}
		}
	}

	private void CallBack_RefreshEquip(long itemId)
	{
		Model.RefreshItemListData();
		RP_GetSelectData();
	}
}
