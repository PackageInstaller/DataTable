using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_EquipWear : DynamicListBase
{
	public UILabel uiLabel_selectTip;

	public GameObject uiObj_noneTip;

	public UI2DSprite uiSprite_showWear;

	public UI2DSprite uiSprite_hideWear;

	private EquipWearModel _equipWearModel;

	private GrowupModel _growupModel;

	private long _currentEquip;

	public override void InitList()
	{
		_equipWearModel = Singleton<DataModelManager>.Get().GetModel<EquipWearModel>();
		_growupModel = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
		_currentEquip = _equipWearModel.CurrentBuddy.EquipWear[EnumEquipSlot.Core];
		InitList(_equipWearModel.WeaponList.Count);
		_equipWearModel.RefreshItemListData();
		if (_equipWearModel.WeaponList.Count > 0)
		{
			GLMisc.SetActive(uiLabel_selectTip.gameObject, in_enable: true);
			GLMisc.SetActive(uiObj_noneTip, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiLabel_selectTip.gameObject, in_enable: false);
			GLMisc.SetActive(uiObj_noneTip, in_enable: true);
		}
		GLMisc.SetActive(uiSprite_showWear, !_equipWearModel.HideWear);
		GLMisc.SetActive(uiSprite_hideWear, _equipWearModel.HideWear);
	}

	public void CB_HideWear()
	{
		_equipWearModel.HideWear = !_equipWearModel.HideWear;
		GLMisc.SetActive(uiSprite_showWear, !_equipWearModel.HideWear);
		GLMisc.SetActive(uiSprite_hideWear, _equipWearModel.HideWear);
		_equipWearModel.RefreshItemListData();
		RefreshList(-1L);
	}

	public void RefreshList(long currentEquip = -1L)
	{
		if (currentEquip != -1)
		{
			_currentEquip = currentEquip;
		}
		ResetList();
	}

	public void SetLockState(long itemId)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			GameObject gameObject = componentPool.get_Item(i);
			UIComponent_weapon component = gameObject.GetComponent<UIComponent_weapon>();
			if (component == null)
			{
				continue;
			}
			int dataIndex = GetDataIndex(gameObject);
			if (dataIndex >= 0 && dataIndex < _equipWearModel.WeaponList.Count)
			{
				CompWeaponData compWeaponData = _equipWearModel.WeaponList.get_Item(dataIndex);
				if (compWeaponData.Valid() && compWeaponData.Proto.itemId == itemId)
				{
					component.RefreshLock(compWeaponData.Proto.locked == 1);
					break;
				}
			}
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_weapon uIComponent_weapon = gameObject.GetComponent<UIComponent_weapon>();
			if (uIComponent_weapon == null)
			{
				uIComponent_weapon = gameObject.AddComponent<UIComponent_weapon>();
			}
			int num = startData + i;
			if (num >= 0 && num < _equipWearModel.WeaponList.Count)
			{
				CompWeaponData data = _equipWearModel.WeaponList.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_weapon.RefreshData(data, (UIComponent_weapon c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						for (int j = 0; j < componentPool.Count; j++)
						{
							componentPool.get_Item(j).GetComponent<UIComponent_weapon>().RefreshSelect(componentPool.get_Item(j) == c.gameObject);
						}
						Singleton<SignalManager>.Get().Find<Signal_UI__EquipWear_ClickItemList>()?.Invoke(dataIndex);
					}
				});
				uIComponent_weapon.RefreshCurrent(data.Proto.itemId == _currentEquip);
				uIComponent_weapon.RefreshSelect(_equipWearModel.SelectEquip != null && data.Proto.itemId == _equipWearModel.SelectEquip.itemId);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
