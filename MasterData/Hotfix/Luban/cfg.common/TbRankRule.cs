using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRankRule : BaseTable
{
	private readonly Dictionary<int, RankRule> _dataMap;

	private readonly List<RankRule> _dataList;

	public Dictionary<int, RankRule> DataMap => _dataMap;

	public List<RankRule> DataList => _dataList;

	public RankRule this[int key] => _dataMap[key];

	public TbRankRule(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RankRule>();
		_dataList = new List<RankRule>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RankRule rankRule = RankRule.DeserializeRankRule(_buf);
			_dataList.Add(rankRule);
			_dataMap.Add(rankRule.Id, rankRule);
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

	public RankRule GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RankRule Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RankRule data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
