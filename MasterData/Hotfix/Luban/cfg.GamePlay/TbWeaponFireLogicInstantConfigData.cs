using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbWeaponFireLogicInstantConfigData : BaseTable
{
	private readonly Dictionary<string, WeaponFireLogicInstantConfigData> _dataMap;

	private readonly List<WeaponFireLogicInstantConfigData> _dataList;

	public Dictionary<string, WeaponFireLogicInstantConfigData> DataMap => _dataMap;

	public List<WeaponFireLogicInstantConfigData> DataList => _dataList;

	public WeaponFireLogicInstantConfigData this[string key] => _dataMap[key];

	public TbWeaponFireLogicInstantConfigData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, WeaponFireLogicInstantConfigData>();
		_dataList = new List<WeaponFireLogicInstantConfigData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = WeaponFireLogicInstantConfigData.DeserializeWeaponFireLogicInstantConfigData(_buf);
			_dataList.Add(weaponFireLogicInstantConfigData);
			_dataMap.Add(weaponFireLogicInstantConfigData.Key, weaponFireLogicInstantConfigData);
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

	public WeaponFireLogicInstantConfigData GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponFireLogicInstantConfigData Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponFireLogicInstantConfigData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
