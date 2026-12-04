using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbWeaponSkin : BaseTable
{
	private readonly Dictionary<int, WeaponSkin> _dataMap;

	private readonly List<WeaponSkin> _dataList;

	public Dictionary<int, WeaponSkin> DataMap => _dataMap;

	public List<WeaponSkin> DataList => _dataList;

	public WeaponSkin this[int key] => _dataMap[key];

	public TbWeaponSkin(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponSkin>();
		_dataList = new List<WeaponSkin>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponSkin weaponSkin = WeaponSkin.DeserializeWeaponSkin(_buf);
			_dataList.Add(weaponSkin);
			_dataMap.Add(weaponSkin.Id, weaponSkin);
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

	public WeaponSkin GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponSkin Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponSkin data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
