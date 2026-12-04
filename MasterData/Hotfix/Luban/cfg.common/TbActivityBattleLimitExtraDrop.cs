using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbActivityBattleLimitExtraDrop : BaseTable
{
	private readonly Dictionary<int, ActivityBattleLimitExtraDrop> _dataMap;

	private readonly List<ActivityBattleLimitExtraDrop> _dataList;

	public Dictionary<int, ActivityBattleLimitExtraDrop> DataMap => _dataMap;

	public List<ActivityBattleLimitExtraDrop> DataList => _dataList;

	public ActivityBattleLimitExtraDrop this[int key] => _dataMap[key];

	public TbActivityBattleLimitExtraDrop(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ActivityBattleLimitExtraDrop>();
		_dataList = new List<ActivityBattleLimitExtraDrop>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ActivityBattleLimitExtraDrop activityBattleLimitExtraDrop = ActivityBattleLimitExtraDrop.DeserializeActivityBattleLimitExtraDrop(_buf);
			_dataList.Add(activityBattleLimitExtraDrop);
			_dataMap.Add(activityBattleLimitExtraDrop.Id, activityBattleLimitExtraDrop);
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

	public ActivityBattleLimitExtraDrop GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ActivityBattleLimitExtraDrop Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ActivityBattleLimitExtraDrop data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
