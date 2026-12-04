using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbActivityRankControl : BaseTable
{
	private readonly Dictionary<int, ActivityRankControl> _dataMap;

	private readonly List<ActivityRankControl> _dataList;

	public Dictionary<int, ActivityRankControl> DataMap => _dataMap;

	public List<ActivityRankControl> DataList => _dataList;

	public ActivityRankControl this[int key] => _dataMap[key];

	public TbActivityRankControl(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ActivityRankControl>();
		_dataList = new List<ActivityRankControl>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ActivityRankControl activityRankControl = ActivityRankControl.DeserializeActivityRankControl(_buf);
			_dataList.Add(activityRankControl);
			_dataMap.Add(activityRankControl.Id, activityRankControl);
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

	public ActivityRankControl GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ActivityRankControl Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ActivityRankControl data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
