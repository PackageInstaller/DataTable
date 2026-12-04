using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMatchPveConfig : BaseTable
{
	private readonly Dictionary<int, MatchPveConfig> _dataMap;

	private readonly List<MatchPveConfig> _dataList;

	public Dictionary<int, MatchPveConfig> DataMap => _dataMap;

	public List<MatchPveConfig> DataList => _dataList;

	public MatchPveConfig this[int key] => _dataMap[key];

	public TbMatchPveConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MatchPveConfig>();
		_dataList = new List<MatchPveConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MatchPveConfig matchPveConfig = MatchPveConfig.DeserializeMatchPveConfig(_buf);
			_dataList.Add(matchPveConfig);
			_dataMap.Add(matchPveConfig.Id, matchPveConfig);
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

	public MatchPveConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MatchPveConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MatchPveConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
