using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbStrongHoldInstance : BaseTable
{
	private readonly Dictionary<int, StrongHoldInstance> _dataMap;

	private readonly List<StrongHoldInstance> _dataList;

	public Dictionary<int, StrongHoldInstance> DataMap => _dataMap;

	public List<StrongHoldInstance> DataList => _dataList;

	public StrongHoldInstance this[int key] => _dataMap[key];

	public TbStrongHoldInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, StrongHoldInstance>();
		_dataList = new List<StrongHoldInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			StrongHoldInstance strongHoldInstance = StrongHoldInstance.DeserializeStrongHoldInstance(_buf);
			_dataList.Add(strongHoldInstance);
			_dataMap.Add(strongHoldInstance.Id, strongHoldInstance);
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

	public StrongHoldInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public StrongHoldInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (StrongHoldInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
