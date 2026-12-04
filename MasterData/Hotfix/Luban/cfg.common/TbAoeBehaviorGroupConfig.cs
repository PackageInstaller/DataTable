using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAoeBehaviorGroupConfig : BaseTable
{
	private readonly Dictionary<int, AoeBehaviorGroupConfig> _dataMap;

	private readonly List<AoeBehaviorGroupConfig> _dataList;

	public Dictionary<int, AoeBehaviorGroupConfig> DataMap => _dataMap;

	public List<AoeBehaviorGroupConfig> DataList => _dataList;

	public AoeBehaviorGroupConfig this[int key] => _dataMap[key];

	public TbAoeBehaviorGroupConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AoeBehaviorGroupConfig>();
		_dataList = new List<AoeBehaviorGroupConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AoeBehaviorGroupConfig aoeBehaviorGroupConfig = AoeBehaviorGroupConfig.DeserializeAoeBehaviorGroupConfig(_buf);
			_dataList.Add(aoeBehaviorGroupConfig);
			_dataMap.Add(aoeBehaviorGroupConfig.Id, aoeBehaviorGroupConfig);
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

	public AoeBehaviorGroupConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AoeBehaviorGroupConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AoeBehaviorGroupConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
