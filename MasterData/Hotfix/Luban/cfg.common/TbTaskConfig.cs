using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTaskConfig : BaseTable
{
	private readonly Dictionary<int, TaskConfig> _dataMap;

	private readonly List<TaskConfig> _dataList;

	public Dictionary<int, TaskConfig> DataMap => _dataMap;

	public List<TaskConfig> DataList => _dataList;

	public TaskConfig this[int key] => _dataMap[key];

	public TbTaskConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TaskConfig>();
		_dataList = new List<TaskConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TaskConfig taskConfig = TaskConfig.DeserializeTaskConfig(_buf);
			_dataList.Add(taskConfig);
			_dataMap.Add(taskConfig.TaskID, taskConfig);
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

	public TaskConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TaskConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TaskConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
