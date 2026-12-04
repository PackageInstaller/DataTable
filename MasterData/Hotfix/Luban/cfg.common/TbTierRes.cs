using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTierRes : BaseTable
{
	private readonly Dictionary<int, TierRes> _dataMap;

	private readonly List<TierRes> _dataList;

	public Dictionary<int, TierRes> DataMap => _dataMap;

	public List<TierRes> DataList => _dataList;

	public TierRes this[int key] => _dataMap[key];

	public TbTierRes(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TierRes>();
		_dataList = new List<TierRes>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TierRes tierRes = TierRes.DeserializeTierRes(_buf);
			_dataList.Add(tierRes);
			_dataMap.Add(tierRes.ID, tierRes);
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

	public TierRes GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TierRes Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TierRes data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
