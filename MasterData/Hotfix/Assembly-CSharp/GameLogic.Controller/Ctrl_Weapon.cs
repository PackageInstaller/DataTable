using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Weapon : UIController<WeaponModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddyData);
		Singleton<SignalManager>.Get().Subscribe<Signal_EquipAwake_AwakeSuccess>(CallBack_RefreshCore);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__EquipUpgrade_Upgrade>(CallBack_RefreshWeapon);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__EquipUpgrade_LevelBreak>(CallBack_RefreshWeapon);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddyData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EquipAwake_AwakeSuccess>(CallBack_RefreshCore);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__EquipUpgrade_Upgrade>(CallBack_RefreshWeapon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__EquipUpgrade_LevelBreak>(CallBack_RefreshWeapon);
	}

	public Buddy GetCurrBuddy()
	{
		return Singleton<DataModelManager>.Get().GetModel<GrowupModel>().CurrentBuddy;
	}

	public void RP_GetBrowserData()
	{
		GrowupModel model = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
		if (model.Ori != model.Current && model.GetBuddyData(model.Current) != null)
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(model.Current);
			if (buddy == null)
			{
				buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(model.Current);
			}
			FlushData_RefreshCoreDetail(buddy);
		}
	}

	public void RP_Upgrade()
	{
		EquipUpgradeModel model = Singleton<DataModelManager>.Get().GetModel<EquipUpgradeModel>();
		Buddy ownerBuddy = Model.Owner.OwnerBuddy;
		if (ownerBuddy != null)
		{
			long in_itemId = ownerBuddy.EquipWear[EnumEquipSlot.Weapon];
			model.CurrentEquip = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(in_itemId);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipUpgrade });
	}

	public void RP_Awake()
	{
		EquipAwakeModel model = Singleton<DataModelManager>.Get().GetModel<EquipAwakeModel>();
		Buddy ownerBuddy = Model.Owner.OwnerBuddy;
		if (ownerBuddy != null)
		{
			long in_itemId = ownerBuddy.EquipWear[EnumEquipSlot.Core];
			model.CurrentEquip = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(in_itemId);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipAwake });
	}

	public void RP_CheckDetail()
	{
		WeaponModel bindModel = GetBindModel();
		if (bindModel.CurrentCore != null)
		{
			bindModel.referModel = ReferModel.Weapon;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipDetail });
		}
	}

	public void RP_GotoWear()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipWear });
	}

	public void RP_CheckVirtualEquip()
	{
		Buddy currentBuddy = Singleton<DataModelManager>.Get().GetModel<GrowupModel>().CurrentBuddy;
		if (currentBuddy != null)
		{
			ProtoData_Item virtualEquip = Singleton<EquipManager>.Get().GetVirtualEquip(currentBuddy.EquipWear[EnumEquipSlot.Core]);
			if (virtualEquip != null)
			{
				CommonUI.ShowCommonItemTips(virtualEquip);
			}
		}
	}

	private void CallBack_RefreshBuddyData(GameData_CharacterPlayer buddyData, AnimDir dir)
	{
		if (buddyData != null)
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyData.ID);
			if (buddy == null)
			{
				buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(buddyData.ID);
			}
			FlushData_RefreshCoreDetail(buddy);
		}
	}

	private void CallBack_RefreshWeapon()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel != null)
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(growupModel.Current);
			FlushData_RefreshCoreDetail(buddy);
		}
	}

	private void CallBack_RefreshCore(long itemId)
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel != null)
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(growupModel.Current);
			FlushData_RefreshCoreDetail(buddy);
		}
	}

	private void FlushData_RefreshCoreDetail(Buddy buddy)
	{
		if (buddy != null)
		{
			if (buddy.IsVirtual)
			{
				ProtoData_Item virtualEquip = Singleton<EquipManager>.Get().GetVirtualEquip(buddy.EquipWear[EnumEquipSlot.Core]);
				CompWeaponData weaponData = new CompWeaponData(virtualEquip);
				Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(weaponData);
			}
			else
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(buddy.EquipWear[EnumEquipSlot.Core]);
				CompWeaponData weaponData2 = new CompWeaponData(item);
				Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(weaponData2);
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(new CompWeaponData(null));
		}
	}
}
