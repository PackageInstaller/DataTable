using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_EquipUpgrade : DynamicListBase
{
	public GameObject uiObj_noneTip;

	private EquipUpgradeModel _model;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().GetModel<EquipUpgradeModel>();
		if (_model != null)
		{
			_model.RefreshItemListData();
			InitList(_model.DataList.Count);
		}
	}

	public void RefreshList()
	{
		ResetList();
	}

	public void CB_HideWear()
	{
		_model.RefreshItemListData();
		RefreshList();
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_weaponUpgrade uiCom = gameObject.GetComponent<UIComponent_weaponUpgrade>();
			if (uiCom == null)
			{
				uiCom = gameObject.AddComponent<UIComponent_weaponUpgrade>();
			}
			IDynamicData dynamicData = null;
			int num = startData + i;
			if (num >= 0 && num < _model.DataList.Count)
			{
				dynamicData = _model.DataList.get_Item(startData + i);
			}
			if (dynamicData != null)
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				if (dynamicData.GetDataType() != DyncDataType.Item)
				{
					continue;
				}
				CompItemData itemData = (CompItemData)(object)dynamicData;
				uiCom.RefreshData(itemData, (UIComponent_weaponUpgrade c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__EquipUpgrade_ClickWeapon>()?.Invoke(dataIndex);
						int selectItemCount2 = _model.GetSelectItemCount(itemData.Proto.itemId);
						uiCom.RefreshSelect(selectItemCount2);
					}
				}, (UIComponent_weaponUpgrade c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__EquipUpgrade_ClickWeapon>()?.Invoke(dataIndex);
						int selectItemCount2 = _model.GetSelectItemCount(itemData.Proto.itemId);
						uiCom.RefreshSelect(selectItemCount2);
					}
				}, (UIComponent_weaponUpgrade c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__EquipUpgrade_ReduceItem>()?.Invoke(dataIndex);
						int selectItemCount2 = _model.GetSelectItemCount(itemData.Proto.itemId);
						uiCom.RefreshSelect(selectItemCount2);
					}
				});
				int selectItemCount = _model.GetSelectItemCount(itemData.Proto.itemId);
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.Proto.cItemId);
				uiCom.RefreshCount(itemNumber);
				uiCom.RefreshSelect(selectItemCount);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
