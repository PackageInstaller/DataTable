using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbActivityTask : BaseTable
{
	private readonly Dictionary<int, ActivityTask> _dataMap;

	private readonly List<ActivityTask> _dataList;

	public Dictionary<int, ActivityTask> DataMap => _dataMap;

	public List<ActivityTask> DataList => _dataList;

	public ActivityTask this[int key] => _dataMap[key];

	public TbActivityTask(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ActivityTask>();
		_dataList = new List<ActivityTask>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ActivityTask activityTask = ActivityTask.DeserializeActivityTask(_buf);
			_dataList.Add(activityTask);
			_dataMap.Add(activityTask.Id, activityTask);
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

	public ActivityTask GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ActivityTask Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ActivityTask data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
