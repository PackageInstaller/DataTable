using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbActivityTaskGroup : BaseTable
{
	private readonly Dictionary<int, ActivityTaskGroup> _dataMap;

	private readonly List<ActivityTaskGroup> _dataList;

	public Dictionary<int, ActivityTaskGroup> DataMap => _dataMap;

	public List<ActivityTaskGroup> DataList => _dataList;

	public ActivityTaskGroup this[int key] => _dataMap[key];

	public TbActivityTaskGroup(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ActivityTaskGroup>();
		_dataList = new List<ActivityTaskGroup>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ActivityTaskGroup activityTaskGroup = ActivityTaskGroup.DeserializeActivityTaskGroup(_buf);
			_dataList.Add(activityTaskGroup);
			_dataMap.Add(activityTaskGroup.Id, activityTaskGroup);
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

	public ActivityTaskGroup GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ActivityTaskGroup Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ActivityTaskGroup data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
