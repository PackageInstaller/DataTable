using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbWeaponPersistenceConfigInstantData : BaseTable
{
	private readonly Dictionary<int, WeaponPersistenceConfigInstantData> _dataMap;

	private readonly List<WeaponPersistenceConfigInstantData> _dataList;

	public Dictionary<int, WeaponPersistenceConfigInstantData> DataMap => _dataMap;

	public List<WeaponPersistenceConfigInstantData> DataList => _dataList;

	public WeaponPersistenceConfigInstantData this[int key] => _dataMap[key];

	public TbWeaponPersistenceConfigInstantData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponPersistenceConfigInstantData>();
		_dataList = new List<WeaponPersistenceConfigInstantData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponPersistenceConfigInstantData weaponPersistenceConfigInstantData = WeaponPersistenceConfigInstantData.DeserializeWeaponPersistenceConfigInstantData(_buf);
			_dataList.Add(weaponPersistenceConfigInstantData);
			_dataMap.Add(weaponPersistenceConfigInstantData.Key, weaponPersistenceConfigInstantData);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public WeaponPersistenceConfigInstantData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponPersistenceConfigInstantData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponPersistenceConfigInstantData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
