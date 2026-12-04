using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbWeaponAdditionSpinUpConfigData : BaseTable
{
	private readonly Dictionary<int, WeaponAdditionSpinUpConfigData> _dataMap;

	private readonly List<WeaponAdditionSpinUpConfigData> _dataList;

	public Dictionary<int, WeaponAdditionSpinUpConfigData> DataMap => _dataMap;

	public List<WeaponAdditionSpinUpConfigData> DataList => _dataList;

	public WeaponAdditionSpinUpConfigData this[int key] => _dataMap[key];

	public TbWeaponAdditionSpinUpConfigData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, WeaponAdditionSpinUpConfigData>();
		_dataList = new List<WeaponAdditionSpinUpConfigData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			WeaponAdditionSpinUpConfigData weaponAdditionSpinUpConfigData = WeaponAdditionSpinUpConfigData.DeserializeWeaponAdditionSpinUpConfigData(_buf);
			_dataList.Add(weaponAdditionSpinUpConfigData);
			_dataMap.Add(weaponAdditionSpinUpConfigData.Key, weaponAdditionSpinUpConfigData);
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

	public WeaponAdditionSpinUpConfigData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public WeaponAdditionSpinUpConfigData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (WeaponAdditionSpinUpConfigData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
