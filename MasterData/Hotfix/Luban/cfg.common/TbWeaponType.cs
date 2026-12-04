using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbWeaponType : BaseTable
{
	private readonly Dictionary<int, WeaponType> _dataMap;

	private readonly List<WeaponType> _dataList;

	public Dictionary<int, WeaponType> DataMap => _dataMap;

	public List<WeaponType> DataList => _dataList;

	public WeaponType this[int key] => _dataMap[key];

	public TbWeaponType(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponType>();
		_dataList = new List<WeaponType>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponType weaponType = WeaponType.DeserializeWeaponType(_buf);
			_dataList.Add(weaponType);
			_dataMap.Add(weaponType.Id, weaponType);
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

	public WeaponType GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponType Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponType data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
