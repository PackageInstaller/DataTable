using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTaskTarget : BaseTable
{
	private readonly Dictionary<int, TaskTarget> _dataMap;

	private readonly List<TaskTarget> _dataList;

	public Dictionary<int, TaskTarget> DataMap => _dataMap;

	public List<TaskTarget> DataList => _dataList;

	public TaskTarget this[int key] => _dataMap[key];

	public TbTaskTarget(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TaskTarget>();
		_dataList = new List<TaskTarget>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TaskTarget taskTarget = TaskTarget.DeserializeTaskTarget(_buf);
			_dataList.Add(taskTarget);
			_dataMap.Add(taskTarget.TaskID, taskTarget);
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

	public TaskTarget GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TaskTarget Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TaskTarget data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
