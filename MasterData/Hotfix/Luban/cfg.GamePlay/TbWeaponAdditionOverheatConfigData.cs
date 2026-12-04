using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbWeaponAdditionOverheatConfigData : BaseTable
{
	private readonly Dictionary<int, WeaponAdditionOverheatConfigData> _dataMap;

	private readonly List<WeaponAdditionOverheatConfigData> _dataList;

	public Dictionary<int, WeaponAdditionOverheatConfigData> DataMap => _dataMap;

	public List<WeaponAdditionOverheatConfigData> DataList => _dataList;

	public WeaponAdditionOverheatConfigData this[int key] => _dataMap[key];

	public TbWeaponAdditionOverheatConfigData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponAdditionOverheatConfigData>();
		_dataList = new List<WeaponAdditionOverheatConfigData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponAdditionOverheatConfigData weaponAdditionOverheatConfigData = WeaponAdditionOverheatConfigData.DeserializeWeaponAdditionOverheatConfigData(_buf);
			_dataList.Add(weaponAdditionOverheatConfigData);
			_dataMap.Add(weaponAdditionOverheatConfigData.Key, weaponAdditionOverheatConfigData);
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

	public WeaponAdditionOverheatConfigData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponAdditionOverheatConfigData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponAdditionOverheatConfigData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
