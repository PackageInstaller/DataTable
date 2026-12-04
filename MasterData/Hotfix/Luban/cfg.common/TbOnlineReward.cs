using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbOnlineReward : BaseTable
{
	private readonly Dictionary<int, OnlineReward> _dataMap;

	private readonly List<OnlineReward> _dataList;

	public Dictionary<int, OnlineReward> DataMap => _dataMap;

	public List<OnlineReward> DataList => _dataList;

	public OnlineReward this[int key] => _dataMap[key];

	public TbOnlineReward(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, OnlineReward>();
		_dataList = new List<OnlineReward>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			OnlineReward onlineReward = OnlineReward.DeserializeOnlineReward(_buf);
			_dataList.Add(onlineReward);
			_dataMap.Add(onlineReward.Id, onlineReward);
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

	public OnlineReward GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public OnlineReward Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (OnlineReward data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
