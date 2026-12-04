using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPointDistributionConfig : BaseTable
{
	private readonly Dictionary<int, PointDistributionConfig> _dataMap;

	private readonly List<PointDistributionConfig> _dataList;

	public Dictionary<int, PointDistributionConfig> DataMap => _dataMap;

	public List<PointDistributionConfig> DataList => _dataList;

	public PointDistributionConfig this[int key] => _dataMap[key];

	public TbPointDistributionConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PointDistributionConfig>();
		_dataList = new List<PointDistributionConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PointDistributionConfig pointDistributionConfig = PointDistributionConfig.DeserializePointDistributionConfig(_buf);
			_dataList.Add(pointDistributionConfig);
			_dataMap.Add(pointDistributionConfig.Id, pointDistributionConfig);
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

	public PointDistributionConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PointDistributionConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PointDistributionConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
