using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbActivityRankReward : BaseTable
{
	private readonly Dictionary<int, ActivityRankReward> _dataMap;

	private readonly List<ActivityRankReward> _dataList;

	public Dictionary<int, ActivityRankReward> DataMap => _dataMap;

	public List<ActivityRankReward> DataList => _dataList;

	public ActivityRankReward this[int key] => _dataMap[key];

	public TbActivityRankReward(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ActivityRankReward>();
		_dataList = new List<ActivityRankReward>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ActivityRankReward activityRankReward = ActivityRankReward.DeserializeActivityRankReward(_buf);
			_dataList.Add(activityRankReward);
			_dataMap.Add(activityRankReward.Id, activityRankReward);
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

	public ActivityRankReward GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ActivityRankReward Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ActivityRankReward data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
