using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbValueGetterConfig : BaseTable
{
	private readonly Dictionary<int, ValueGetterConfig> _dataMap;

	private readonly List<ValueGetterConfig> _dataList;

	public Dictionary<int, ValueGetterConfig> DataMap => _dataMap;

	public List<ValueGetterConfig> DataList => _dataList;

	public ValueGetterConfig this[int key] => _dataMap[key];

	public TbValueGetterConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ValueGetterConfig>();
		_dataList = new List<ValueGetterConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ValueGetterConfig valueGetterConfig = ValueGetterConfig.DeserializeValueGetterConfig(_buf);
			_dataList.Add(valueGetterConfig);
			_dataMap.Add(valueGetterConfig.Id, valueGetterConfig);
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

	public ValueGetterConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ValueGetterConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ValueGetterConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
