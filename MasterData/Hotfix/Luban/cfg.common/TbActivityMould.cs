using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbActivityMould : BaseTable
{
	private readonly Dictionary<int, ActivityMould> _dataMap;

	private readonly List<ActivityMould> _dataList;

	public Dictionary<int, ActivityMould> DataMap => _dataMap;

	public List<ActivityMould> DataList => _dataList;

	public ActivityMould this[int key] => _dataMap[key];

	public TbActivityMould(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ActivityMould>();
		_dataList = new List<ActivityMould>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ActivityMould activityMould = ActivityMould.DeserializeActivityMould(_buf);
			_dataList.Add(activityMould);
			_dataMap.Add(activityMould.Id, activityMould);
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

	public ActivityMould GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ActivityMould Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ActivityMould data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
