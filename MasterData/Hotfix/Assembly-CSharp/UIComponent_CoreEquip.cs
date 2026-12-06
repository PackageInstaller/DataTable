using System;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIComponent_CoreEquip : MonoBehaviour
{
	public UIComponent_item compItem;

	public Transform trans_mask;

	public void RefreshItem(CompWeaponData weaponData, Buddy buddy, Action<GameObject> _clickAction)
	{
		if (weaponData.Valid())
		{
			compItem.RefreshData(weaponData, _clickAction);
			int charType = weaponData.Weapon.charType;
			RefreshAttackType(buddy.Trait == charType, charType);
			RefreshMask(weaponData, buddy);
		}
	}

	public void ShowEmpty(bool isShow)
	{
		compItem.ShowBlank(isShow);
	}

	public void RefreshAttackType(bool isActive, int type)
	{
		if (isActive)
		{
			compItem.RefreshGreenAttackType(type);
		}
		else
		{
			compItem.RefreshAttackType(type);
		}
	}

	public void RefreshMask(CompWeaponData weaponData, Buddy buddy)
	{
		long num = buddy.EquipWear[EnumEquipSlot.Core];
		GLMisc.SetActive(trans_mask, num == weaponData.Proto.itemId);
	}

	public void RefreshLock(ProtoData_Item protoData)
	{
		if (protoData.Valid())
		{
			compItem.RefreshLock(protoData.locked == 1);
		}
	}

	public void RefreshSelect(bool isSelect)
	{
		compItem.RefreshSelect(isSelect);
		compItem.RefreshCurrent(isSelect);
		compItem.RefreshReduce(isReduce: false);
	}
}
