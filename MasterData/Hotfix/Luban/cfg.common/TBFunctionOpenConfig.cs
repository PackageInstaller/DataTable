using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TBFunctionOpenConfig : BaseTable
{
	private readonly Dictionary<int, FunctionOpenConfig> _dataMap;

	private readonly List<FunctionOpenConfig> _dataList;

	public Dictionary<int, FunctionOpenConfig> DataMap => _dataMap;

	public List<FunctionOpenConfig> DataList => _dataList;

	public FunctionOpenConfig this[int key] => _dataMap[key];

	public TBFunctionOpenConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, FunctionOpenConfig>();
		_dataList = new List<FunctionOpenConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			FunctionOpenConfig functionOpenConfig = FunctionOpenConfig.DeserializeFunctionOpenConfig(_buf);
			_dataList.Add(functionOpenConfig);
			_dataMap.Add(functionOpenConfig.Id, functionOpenConfig);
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

	public FunctionOpenConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public FunctionOpenConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (FunctionOpenConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
