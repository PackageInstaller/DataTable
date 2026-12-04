using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TBWeaponDecalAndHitData : BaseTable
{
	private readonly Dictionary<string, WeaponDecalAndHitData> _dataMap;

	private readonly List<WeaponDecalAndHitData> _dataList;

	public Dictionary<string, WeaponDecalAndHitData> DataMap => _dataMap;

	public List<WeaponDecalAndHitData> DataList => _dataList;

	public WeaponDecalAndHitData this[string key] => _dataMap[key];

	public TBWeaponDecalAndHitData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, WeaponDecalAndHitData>();
		_dataList = new List<WeaponDecalAndHitData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponDecalAndHitData weaponDecalAndHitData = WeaponDecalAndHitData.DeserializeWeaponDecalAndHitData(_buf);
			_dataList.Add(weaponDecalAndHitData);
			_dataMap.Add(weaponDecalAndHitData.Key, weaponDecalAndHitData);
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

	public WeaponDecalAndHitData GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponDecalAndHitData Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponDecalAndHitData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
