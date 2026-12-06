using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_GroupDetail : DynamicListBase
{
	private EquipWearModel _equipModel;

	public override void InitList()
	{
		_equipModel = Singleton<DataModelManager>.Get().GetModel<EquipWearModel>();
		InitList(_equipModel.WeaponList.Count);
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
			if (num >= 0 && num < _equipModel.WeaponList.Count)
			{
				CompWeaponData data = _equipModel.WeaponList.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_weapon.RefreshData(data, (UIComponent_weapon c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						for (int j = 0; j < componentPool.Count; j++)
						{
							componentPool.get_Item(j).GetComponent<UIComponent_item>();
						}
						Singleton<SignalManager>.Get().Find<Signal_UI__EquipWear_ClickItemList>()?.Invoke(dataIndex);
					}
				});
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
