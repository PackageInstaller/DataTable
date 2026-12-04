using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAoeBehaviorConfig : BaseTable
{
	private readonly Dictionary<int, AoeBehaviorConfig> _dataMap;

	private readonly List<AoeBehaviorConfig> _dataList;

	public Dictionary<int, AoeBehaviorConfig> DataMap => _dataMap;

	public List<AoeBehaviorConfig> DataList => _dataList;

	public AoeBehaviorConfig this[int key] => _dataMap[key];

	public TbAoeBehaviorConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AoeBehaviorConfig>();
		_dataList = new List<AoeBehaviorConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AoeBehaviorConfig aoeBehaviorConfig = AoeBehaviorConfig.DeserializeAoeBehaviorConfig(_buf);
			_dataList.Add(aoeBehaviorConfig);
			_dataMap.Add(aoeBehaviorConfig.Id, aoeBehaviorConfig);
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

	public AoeBehaviorConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AoeBehaviorConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AoeBehaviorConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
