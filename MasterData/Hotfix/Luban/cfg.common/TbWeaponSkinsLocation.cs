using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbWeaponSkinsLocation : BaseTable
{
	private readonly Dictionary<int, WeaponSkinsLocation> _dataMap;

	private readonly List<WeaponSkinsLocation> _dataList;

	public Dictionary<int, WeaponSkinsLocation> DataMap => _dataMap;

	public List<WeaponSkinsLocation> DataList => _dataList;

	public WeaponSkinsLocation this[int key] => _dataMap[key];

	public TbWeaponSkinsLocation(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponSkinsLocation>();
		_dataList = new List<WeaponSkinsLocation>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponSkinsLocation weaponSkinsLocation = WeaponSkinsLocation.DeserializeWeaponSkinsLocation(_buf);
			_dataList.Add(weaponSkinsLocation);
			_dataMap.Add(weaponSkinsLocation.Id, weaponSkinsLocation);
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

	public WeaponSkinsLocation GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponSkinsLocation Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponSkinsLocation data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
