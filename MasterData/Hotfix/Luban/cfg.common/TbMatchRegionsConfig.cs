using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMatchRegionsConfig : BaseTable
{
	private readonly Dictionary<int, MatchRegionsConfig> _dataMap;

	private readonly List<MatchRegionsConfig> _dataList;

	public Dictionary<int, MatchRegionsConfig> DataMap => _dataMap;

	public List<MatchRegionsConfig> DataList => _dataList;

	public MatchRegionsConfig this[int key] => _dataMap[key];

	public TbMatchRegionsConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MatchRegionsConfig>();
		_dataList = new List<MatchRegionsConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MatchRegionsConfig matchRegionsConfig = MatchRegionsConfig.DeserializeMatchRegionsConfig(_buf);
			_dataList.Add(matchRegionsConfig);
			_dataMap.Add(matchRegionsConfig.Id, matchRegionsConfig);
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

	public MatchRegionsConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MatchRegionsConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MatchRegionsConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
