using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbWeaponSkinVariant : BaseTable
{
	private readonly Dictionary<int, WeaponSkinVariant> _dataMap;

	private readonly List<WeaponSkinVariant> _dataList;

	public Dictionary<int, WeaponSkinVariant> DataMap => _dataMap;

	public List<WeaponSkinVariant> DataList => _dataList;

	public WeaponSkinVariant this[int key] => _dataMap[key];

	public TbWeaponSkinVariant(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponSkinVariant>();
		_dataList = new List<WeaponSkinVariant>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponSkinVariant weaponSkinVariant = WeaponSkinVariant.DeserializeWeaponSkinVariant(_buf);
			_dataList.Add(weaponSkinVariant);
			_dataMap.Add(weaponSkinVariant.Id, weaponSkinVariant);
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

	public WeaponSkinVariant GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponSkinVariant Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponSkinVariant data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
