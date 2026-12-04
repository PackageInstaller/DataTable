using System.Collections.Generic;
using Luban.Serialization;
using cfg.common;

namespace cfg.client;

public class TbWeaponPrefabConfig : BaseTable
{
	private readonly List<WeaponPrefabConfig> _dataList;

	private Dictionary<int, WeaponPrefabConfig> _dataMap_id;

	private Dictionary<RoleWeaponName, WeaponPrefabConfig> _dataMap_nameEnum;

	public List<WeaponPrefabConfig> DataList => _dataList;

	public TbWeaponPrefabConfig(ByteBuf _buf)
	{
		_dataList = new List<WeaponPrefabConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponPrefabConfig item = WeaponPrefabConfig.DeserializeWeaponPrefabConfig(_buf);
			_dataList.Add(item);
		}
		_dataMap_id = new Dictionary<int, WeaponPrefabConfig>();
		_dataMap_nameEnum = new Dictionary<RoleWeaponName, WeaponPrefabConfig>();
		foreach (WeaponPrefabConfig data in _dataList)
		{
			_dataMap_id.Add(data.Id, data);
			_dataMap_nameEnum.Add(data.NameEnum, data);
		}
	}

	public WeaponPrefabConfig GetById(int key)
	{
		if (!_dataMap_id.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponPrefabConfig GetByNameEnum(RoleWeaponName key)
	{
		if (!_dataMap_nameEnum.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void Release()
	{
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponPrefabConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
