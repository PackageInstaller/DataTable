using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbWeaponAdditionShootSpecialBulletConfigData : BaseTable
{
	private readonly Dictionary<int, WeaponAdditionShootSpecialBulletConfigData> _dataMap;

	private readonly List<WeaponAdditionShootSpecialBulletConfigData> _dataList;

	public Dictionary<int, WeaponAdditionShootSpecialBulletConfigData> DataMap => _dataMap;

	public List<WeaponAdditionShootSpecialBulletConfigData> DataList => _dataList;

	public WeaponAdditionShootSpecialBulletConfigData this[int key] => _dataMap[key];

	public TbWeaponAdditionShootSpecialBulletConfigData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponAdditionShootSpecialBulletConfigData>();
		_dataList = new List<WeaponAdditionShootSpecialBulletConfigData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponAdditionShootSpecialBulletConfigData weaponAdditionShootSpecialBulletConfigData = WeaponAdditionShootSpecialBulletConfigData.DeserializeWeaponAdditionShootSpecialBulletConfigData(_buf);
			_dataList.Add(weaponAdditionShootSpecialBulletConfigData);
			_dataMap.Add(weaponAdditionShootSpecialBulletConfigData.Key, weaponAdditionShootSpecialBulletConfigData);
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

	public WeaponAdditionShootSpecialBulletConfigData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponAdditionShootSpecialBulletConfigData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponAdditionShootSpecialBulletConfigData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
