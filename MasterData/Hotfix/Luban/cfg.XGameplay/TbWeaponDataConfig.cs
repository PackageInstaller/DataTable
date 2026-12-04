using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.XGameplay;

public class TbWeaponDataConfig : BaseTable
{
	private readonly Dictionary<int, WeaponDataConfig> _dataMap;

	private readonly List<WeaponDataConfig> _dataList;

	public Dictionary<int, WeaponDataConfig> DataMap => _dataMap;

	public List<WeaponDataConfig> DataList => _dataList;

	public WeaponDataConfig this[int key] => _dataMap[key];

	public TbWeaponDataConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponDataConfig>();
		_dataList = new List<WeaponDataConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponDataConfig weaponDataConfig = WeaponDataConfig.DeserializeWeaponDataConfig(_buf);
			_dataList.Add(weaponDataConfig);
			_dataMap.Add(weaponDataConfig.Id, weaponDataConfig);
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

	public WeaponDataConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponDataConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponDataConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
