using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPropertyConfig : BaseTable
{
	private readonly Dictionary<int, PropertyConfig> _dataMap;

	private readonly List<PropertyConfig> _dataList;

	public Dictionary<int, PropertyConfig> DataMap => _dataMap;

	public List<PropertyConfig> DataList => _dataList;

	public PropertyConfig this[int key] => _dataMap[key];

	public TbPropertyConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PropertyConfig>();
		_dataList = new List<PropertyConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PropertyConfig propertyConfig = PropertyConfig.DeserializePropertyConfig(_buf);
			_dataList.Add(propertyConfig);
			_dataMap.Add(propertyConfig.Id, propertyConfig);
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

	public PropertyConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PropertyConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PropertyConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
