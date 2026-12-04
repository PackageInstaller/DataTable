using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbWeaponSkinsHUD : BaseTable
{
	private readonly Dictionary<int, WeaponSkinsHUD> _dataMap;

	private readonly List<WeaponSkinsHUD> _dataList;

	public Dictionary<int, WeaponSkinsHUD> DataMap => _dataMap;

	public List<WeaponSkinsHUD> DataList => _dataList;

	public WeaponSkinsHUD this[int key] => _dataMap[key];

	public TbWeaponSkinsHUD(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponSkinsHUD>();
		_dataList = new List<WeaponSkinsHUD>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponSkinsHUD weaponSkinsHUD = WeaponSkinsHUD.DeserializeWeaponSkinsHUD(_buf);
			_dataList.Add(weaponSkinsHUD);
			_dataMap.Add(weaponSkinsHUD.Id, weaponSkinsHUD);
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

	public WeaponSkinsHUD GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponSkinsHUD Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponSkinsHUD data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
