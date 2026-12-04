using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMatchPool : BaseTable
{
	private readonly Dictionary<int, MatchPool> _dataMap;

	private readonly List<MatchPool> _dataList;

	public Dictionary<int, MatchPool> DataMap => _dataMap;

	public List<MatchPool> DataList => _dataList;

	public MatchPool this[int key] => _dataMap[key];

	public TbMatchPool(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MatchPool>();
		_dataList = new List<MatchPool>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MatchPool matchPool = MatchPool.DeserializeMatchPool(_buf);
			_dataList.Add(matchPool);
			_dataMap.Add(matchPool.Id, matchPool);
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

	public MatchPool GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MatchPool Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MatchPool data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
