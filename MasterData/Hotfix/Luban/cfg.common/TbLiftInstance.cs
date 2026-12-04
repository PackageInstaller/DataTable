using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLiftInstance : BaseTable
{
	private readonly Dictionary<int, LiftInstance> _dataMap;

	private readonly List<LiftInstance> _dataList;

	public Dictionary<int, LiftInstance> DataMap => _dataMap;

	public List<LiftInstance> DataList => _dataList;

	public LiftInstance this[int key] => _dataMap[key];

	public TbLiftInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LiftInstance>();
		_dataList = new List<LiftInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LiftInstance liftInstance = LiftInstance.DeserializeLiftInstance(_buf);
			_dataList.Add(liftInstance);
			_dataMap.Add(liftInstance.Id, liftInstance);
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

	public LiftInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LiftInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LiftInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
