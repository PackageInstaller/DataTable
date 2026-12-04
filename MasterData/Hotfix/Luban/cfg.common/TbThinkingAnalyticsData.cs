using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbThinkingAnalyticsData : BaseTable
{
	private readonly Dictionary<string, ThinkingAnalyticsData> _dataMap;

	private readonly List<ThinkingAnalyticsData> _dataList;

	public Dictionary<string, ThinkingAnalyticsData> DataMap => _dataMap;

	public List<ThinkingAnalyticsData> DataList => _dataList;

	public ThinkingAnalyticsData this[string key] => _dataMap[key];

	public TbThinkingAnalyticsData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, ThinkingAnalyticsData>();
		_dataList = new List<ThinkingAnalyticsData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ThinkingAnalyticsData thinkingAnalyticsData = ThinkingAnalyticsData.DeserializeThinkingAnalyticsData(_buf);
			_dataList.Add(thinkingAnalyticsData);
			_dataMap.Add(thinkingAnalyticsData.EventProperties, thinkingAnalyticsData);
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

	public ThinkingAnalyticsData GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ThinkingAnalyticsData Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ThinkingAnalyticsData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
