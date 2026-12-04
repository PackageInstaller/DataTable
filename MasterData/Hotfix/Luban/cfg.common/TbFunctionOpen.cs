using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbFunctionOpen : BaseTable
{
	private readonly Dictionary<int, FunctionOpen> _dataMap;

	private readonly List<FunctionOpen> _dataList;

	public Dictionary<int, FunctionOpen> DataMap => _dataMap;

	public List<FunctionOpen> DataList => _dataList;

	public FunctionOpen this[int key] => _dataMap[key];

	public TbFunctionOpen(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, FunctionOpen>();
		_dataList = new List<FunctionOpen>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			FunctionOpen functionOpen = FunctionOpen.DeserializeFunctionOpen(_buf);
			_dataList.Add(functionOpen);
			_dataMap.Add(functionOpen.Id, functionOpen);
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

	public FunctionOpen GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public FunctionOpen Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (FunctionOpen data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
