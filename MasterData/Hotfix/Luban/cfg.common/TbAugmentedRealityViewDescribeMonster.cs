using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAugmentedRealityViewDescribeMonster : BaseTable
{
	private readonly Dictionary<long, AugmentedRealityViewDescribeMonster> _dataMap;

	private readonly List<AugmentedRealityViewDescribeMonster> _dataList;

	public Dictionary<long, AugmentedRealityViewDescribeMonster> DataMap => _dataMap;

	public List<AugmentedRealityViewDescribeMonster> DataList => _dataList;

	public AugmentedRealityViewDescribeMonster this[long key] => _dataMap[key];

	public TbAugmentedRealityViewDescribeMonster(ByteBuf _buf)
	{
		_dataMap = new Dictionary<long, AugmentedRealityViewDescribeMonster>();
		_dataList = new List<AugmentedRealityViewDescribeMonster>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AugmentedRealityViewDescribeMonster augmentedRealityViewDescribeMonster = AugmentedRealityViewDescribeMonster.DeserializeAugmentedRealityViewDescribeMonster(_buf);
			_dataList.Add(augmentedRealityViewDescribeMonster);
			_dataMap.Add(augmentedRealityViewDescribeMonster.MonsterId, augmentedRealityViewDescribeMonster);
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

	public AugmentedRealityViewDescribeMonster GetOrDefault(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AugmentedRealityViewDescribeMonster Get(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AugmentedRealityViewDescribeMonster data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
