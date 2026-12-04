using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPropertyClamp : BaseTable
{
	private readonly Dictionary<int, PropertyClampConfig> _dataMap;

	private readonly List<PropertyClampConfig> _dataList;

	public Dictionary<int, PropertyClampConfig> DataMap => _dataMap;

	public List<PropertyClampConfig> DataList => _dataList;

	public PropertyClampConfig this[int key] => _dataMap[key];

	public TbPropertyClamp(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PropertyClampConfig>();
		_dataList = new List<PropertyClampConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PropertyClampConfig propertyClampConfig = PropertyClampConfig.DeserializePropertyClampConfig(_buf);
			_dataList.Add(propertyClampConfig);
			_dataMap.Add(propertyClampConfig.Id, propertyClampConfig);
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

	public PropertyClampConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PropertyClampConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PropertyClampConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
