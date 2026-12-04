using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTargetFilterConfig : BaseTable
{
	private readonly Dictionary<int, TargetFilterConfig> _dataMap;

	private readonly List<TargetFilterConfig> _dataList;

	public Dictionary<int, TargetFilterConfig> DataMap => _dataMap;

	public List<TargetFilterConfig> DataList => _dataList;

	public TargetFilterConfig this[int key] => _dataMap[key];

	public TbTargetFilterConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TargetFilterConfig>();
		_dataList = new List<TargetFilterConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TargetFilterConfig targetFilterConfig = TargetFilterConfig.DeserializeTargetFilterConfig(_buf);
			_dataList.Add(targetFilterConfig);
			_dataMap.Add(targetFilterConfig.Id, targetFilterConfig);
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

	public TargetFilterConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TargetFilterConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TargetFilterConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
