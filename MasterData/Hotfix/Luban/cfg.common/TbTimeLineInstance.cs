using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTimeLineInstance : BaseTable
{
	private readonly Dictionary<int, TimeLineInstance> _dataMap;

	private readonly List<TimeLineInstance> _dataList;

	public Dictionary<int, TimeLineInstance> DataMap => _dataMap;

	public List<TimeLineInstance> DataList => _dataList;

	public TimeLineInstance this[int key] => _dataMap[key];

	public TbTimeLineInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TimeLineInstance>();
		_dataList = new List<TimeLineInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TimeLineInstance timeLineInstance = TimeLineInstance.DeserializeTimeLineInstance(_buf);
			_dataList.Add(timeLineInstance);
			_dataMap.Add(timeLineInstance.Id, timeLineInstance);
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

	public TimeLineInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TimeLineInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TimeLineInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
