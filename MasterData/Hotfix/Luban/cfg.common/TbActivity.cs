using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbActivity : BaseTable
{
	private readonly Dictionary<int, Activity> _dataMap;

	private readonly List<Activity> _dataList;

	public Dictionary<int, Activity> DataMap => _dataMap;

	public List<Activity> DataList => _dataList;

	public Activity this[int key] => _dataMap[key];

	public TbActivity(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Activity>();
		_dataList = new List<Activity>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Activity activity = Activity.DeserializeActivity(_buf);
			_dataList.Add(activity);
			_dataMap.Add(activity.Id, activity);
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

	public Activity GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Activity Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Activity data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
