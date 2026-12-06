using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.Model;

public class EquipLevelBreakModel : IDataModel
{
	private ProtoData_Item _currentEquip;

	private List<VecLongInt> _listSelectItem = new List<VecLongInt>();

	private List<CompItemData> _listItem = new List<CompItemData>();

	public List<CompItemData> ItemList => _listItem;

	public List<VecLongInt> SelectItemList => _listSelectItem;

	public ProtoData_Item CurrentEquip
	{
		get
		{
			return _currentEquip;
		}
		set
		{
			_currentEquip = value;
		}
	}

	public void Dispose()
	{
		_listSelectItem = null;
		_listItem = null;
	}

	public void Reset()
	{
		WeaponModel weaponModel = Singleton<DataModelManager>.Get().ReferModel<WeaponModel>();
		if (weaponModel != null && weaponModel.referModel == ReferModel.Weapon)
		{
			_currentEquip = weaponModel.CurrentCore;
		}
		else
		{
			EquipWearModel equipWearModel = Singleton<DataModelManager>.Get().ReferModel<EquipWearModel>();
			if (equipWearModel != null)
			{
				_currentEquip = equipWearModel.SelectEquip;
			}
		}
		RefreshItemListData();
	}

	public void AddItem(long itemId, int num, int type)
	{
		bool flag = false;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
				if (item != null && item.itemNum >= _listSelectItem.get_Item(i).y + num)
				{
					_listSelectItem.get_Item(i).y += num;
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ProtoData_Item item2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
			if (item2 != null && item2.itemNum >= num)
			{
				_listSelectItem.Add(new VecLongInt(itemId, num));
			}
		}
	}

	public void ReduceItem(long itemId, int num)
	{
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				_listSelectItem.get_Item(i).y -= num;
				if (_listSelectItem.get_Item(i).y <= 0)
				{
					_listSelectItem.RemoveAt(i);
				}
				break;
			}
		}
	}

	public int GetSelectItemCount(long itemId)
	{
		int result = 0;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				result = _listSelectItem.get_Item(i).y;
				break;
			}
		}
		return result;
	}

	public void RefreshItemListData()
	{
		_listSelectItem.Clear();
		_listItem.Clear();
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			if (listPlayerItem.get_Item(i) != null)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(listPlayerItem.get_Item(i).cItemId);
				if (data != null && (data.itemType == 5 || data.itemType == 101) && !(Singleton<EquipManager>.Get().GetEquipOwner(listPlayerItem.get_Item(i).itemId) != null))
				{
					_listItem.Add(new CompItemData(listPlayerItem.get_Item(i), data, callSell: false));
				}
			}
		}
	}
}
