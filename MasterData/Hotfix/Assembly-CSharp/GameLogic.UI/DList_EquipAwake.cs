using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class DList_EquipAwake : DynamicListBase
{
	private EquipAwakeModel _model;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().ReferModel<EquipAwakeModel>();
		if (_model != null)
		{
			_model.RefreshItemListData();
			InitList(_model.ItemList.Count);
		}
	}

	public void RefreshList()
	{
		ResetList();
	}

	public void CB_HideWear()
	{
		_model.HideLock = !_model.HideLock;
		_model.RefreshItemListData();
		ResetList();
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_weaponAwake weapon = gameObject.GetComponent<UIComponent_weaponAwake>();
			if (weapon == null)
			{
				weapon = gameObject.AddComponent<UIComponent_weaponAwake>();
			}
			int num = startData + i;
			if (num >= 0 && num < _model.ItemList.Count)
			{
				CompWeaponData data = _model.ItemList.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				weapon.RefreshData(data, (UIComponent_weaponAwake c) =>
				{
					if (CheckMaxAwake())
					{
						if (_model.GetSelectItemCount(data.Proto.itemId) > 0)
						{
							int dataIndex = GetDataIndex(c.gameObject);
							if (dataIndex > -1)
							{
								Singleton<SignalManager>.Get().Find<Signal_UI__EquipAwake_ClickItem>()?.Invoke(dataIndex, weapon);
							}
							weapon.RefreshSelect(select: false);
						}
						else
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
							{
								Name_FloatText.AwakeMax,
								string.Empty
							});
						}
					}
					else
					{
						int dataIndex2 = GetDataIndex(c.gameObject);
						if (dataIndex2 > -1)
						{
							Singleton<SignalManager>.Get().Find<Signal_UI__EquipAwake_ClickItem>()?.Invoke(dataIndex2, weapon);
						}
					}
				});
				if (_model.GetSelectItemCount(data.Proto.itemId) > 0)
				{
					weapon.RefreshSelect(select: true);
				}
				else
				{
					weapon.RefreshSelect(select: false);
				}
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}

	private bool CheckMaxAwake()
	{
		bool result = false;
		ProtoData_Item currentEquip = _model.CurrentEquip;
		if (currentEquip != null)
		{
			int equipMaxAwake = DataMisc.GetEquipMaxAwake(currentEquip.cItemId);
			if (currentEquip.awake + _model.SelectItemList.Count >= equipMaxAwake)
			{
				result = true;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}
}
