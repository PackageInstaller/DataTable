using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbWeaponAdditionEnergyBuffConfigData : BaseTable
{
	private readonly Dictionary<int, WeaponAdditionEnergyBuffConfigData> _dataMap;

	private readonly List<WeaponAdditionEnergyBuffConfigData> _dataList;

	public Dictionary<int, WeaponAdditionEnergyBuffConfigData> DataMap => _dataMap;

	public List<WeaponAdditionEnergyBuffConfigData> DataList => _dataList;

	public WeaponAdditionEnergyBuffConfigData this[int key] => _dataMap[key];

	public TbWeaponAdditionEnergyBuffConfigData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponAdditionEnergyBuffConfigData>();
		_dataList = new List<WeaponAdditionEnergyBuffConfigData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponAdditionEnergyBuffConfigData weaponAdditionEnergyBuffConfigData = WeaponAdditionEnergyBuffConfigData.DeserializeWeaponAdditionEnergyBuffConfigData(_buf);
			_dataList.Add(weaponAdditionEnergyBuffConfigData);
			_dataMap.Add(weaponAdditionEnergyBuffConfigData.Key, weaponAdditionEnergyBuffConfigData);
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

	public WeaponAdditionEnergyBuffConfigData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponAdditionEnergyBuffConfigData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponAdditionEnergyBuffConfigData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
