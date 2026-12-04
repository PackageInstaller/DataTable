using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSceneLightGroupConfig : BaseTable
{
	private readonly Dictionary<int, SceneLightGroupConfig> _dataMap;

	private readonly List<SceneLightGroupConfig> _dataList;

	public Dictionary<int, SceneLightGroupConfig> DataMap => _dataMap;

	public List<SceneLightGroupConfig> DataList => _dataList;

	public SceneLightGroupConfig this[int key] => _dataMap[key];

	public TbSceneLightGroupConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SceneLightGroupConfig>();
		_dataList = new List<SceneLightGroupConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SceneLightGroupConfig sceneLightGroupConfig = SceneLightGroupConfig.DeserializeSceneLightGroupConfig(_buf);
			_dataList.Add(sceneLightGroupConfig);
			_dataMap.Add(sceneLightGroupConfig.Id, sceneLightGroupConfig);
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

	public SceneLightGroupConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SceneLightGroupConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SceneLightGroupConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
