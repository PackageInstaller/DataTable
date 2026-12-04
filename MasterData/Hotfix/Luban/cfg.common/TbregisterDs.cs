using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbregisterDs : BaseTable
{
	private readonly Dictionary<int, registerDs> _dataMap;

	private readonly List<registerDs> _dataList;

	public Dictionary<int, registerDs> DataMap => _dataMap;

	public List<registerDs> DataList => _dataList;

	public registerDs this[int key] => _dataMap[key];

	public TbregisterDs(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, registerDs>();
		_dataList = new List<registerDs>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			registerDs registerDs2 = registerDs.DeserializeregisterDs(_buf);
			_dataList.Add(registerDs2);
			_dataMap.Add(registerDs2.Id, registerDs2);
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

	public registerDs GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public registerDs Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (registerDs data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
