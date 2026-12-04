using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMatchRegionsIndex : BaseTable
{
	private readonly Dictionary<int, MatchRegionsIndex> _dataMap;

	private readonly List<MatchRegionsIndex> _dataList;

	public Dictionary<int, MatchRegionsIndex> DataMap => _dataMap;

	public List<MatchRegionsIndex> DataList => _dataList;

	public MatchRegionsIndex this[int key] => _dataMap[key];

	public TbMatchRegionsIndex(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MatchRegionsIndex>();
		_dataList = new List<MatchRegionsIndex>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MatchRegionsIndex matchRegionsIndex = MatchRegionsIndex.DeserializeMatchRegionsIndex(_buf);
			_dataList.Add(matchRegionsIndex);
			_dataMap.Add(matchRegionsIndex.Id, matchRegionsIndex);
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

	public MatchRegionsIndex GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MatchRegionsIndex Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MatchRegionsIndex data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
