using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbWeaponBase : BaseTable
{
	private readonly Dictionary<int, WeaponBase> _dataMap;

	private readonly List<WeaponBase> _dataList;

	public Dictionary<int, WeaponBase> DataMap => _dataMap;

	public List<WeaponBase> DataList => _dataList;

	public WeaponBase this[int key] => _dataMap[key];

	public TbWeaponBase(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponBase>();
		_dataList = new List<WeaponBase>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponBase weaponBase = WeaponBase.DeserializeWeaponBase(_buf);
			_dataList.Add(weaponBase);
			_dataMap.Add(weaponBase.Id, weaponBase);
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

	public WeaponBase GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponBase Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponBase data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
