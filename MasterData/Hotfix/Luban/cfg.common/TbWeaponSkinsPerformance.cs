using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbWeaponSkinsPerformance : BaseTable
{
	private readonly Dictionary<int, WeaponSkinsPerformance> _dataMap;

	private readonly List<WeaponSkinsPerformance> _dataList;

	public Dictionary<int, WeaponSkinsPerformance> DataMap => _dataMap;

	public List<WeaponSkinsPerformance> DataList => _dataList;

	public WeaponSkinsPerformance this[int key] => _dataMap[key];

	public TbWeaponSkinsPerformance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponSkinsPerformance>();
		_dataList = new List<WeaponSkinsPerformance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponSkinsPerformance weaponSkinsPerformance = WeaponSkinsPerformance.DeserializeWeaponSkinsPerformance(_buf);
			_dataList.Add(weaponSkinsPerformance);
			_dataMap.Add(weaponSkinsPerformance.Id, weaponSkinsPerformance);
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

	public WeaponSkinsPerformance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponSkinsPerformance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponSkinsPerformance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
