using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbWeaponPersistenceConfigInstantSniperData : BaseTable
{
	private readonly Dictionary<int, WeaponPersistenceConfigInstantSniperData> _dataMap;

	private readonly List<WeaponPersistenceConfigInstantSniperData> _dataList;

	public Dictionary<int, WeaponPersistenceConfigInstantSniperData> DataMap => _dataMap;

	public List<WeaponPersistenceConfigInstantSniperData> DataList => _dataList;

	public WeaponPersistenceConfigInstantSniperData this[int key] => _dataMap[key];

	public TbWeaponPersistenceConfigInstantSniperData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponPersistenceConfigInstantSniperData>();
		_dataList = new List<WeaponPersistenceConfigInstantSniperData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponPersistenceConfigInstantSniperData weaponPersistenceConfigInstantSniperData = WeaponPersistenceConfigInstantSniperData.DeserializeWeaponPersistenceConfigInstantSniperData(_buf);
			_dataList.Add(weaponPersistenceConfigInstantSniperData);
			_dataMap.Add(weaponPersistenceConfigInstantSniperData.Key, weaponPersistenceConfigInstantSniperData);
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

	public WeaponPersistenceConfigInstantSniperData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponPersistenceConfigInstantSniperData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponPersistenceConfigInstantSniperData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
