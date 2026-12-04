using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAugmentedRealityViewDescribeInteract : BaseTable
{
	private readonly Dictionary<long, AugmentedRealityViewDescribeInteract> _dataMap;

	private readonly List<AugmentedRealityViewDescribeInteract> _dataList;

	public Dictionary<long, AugmentedRealityViewDescribeInteract> DataMap => _dataMap;

	public List<AugmentedRealityViewDescribeInteract> DataList => _dataList;

	public AugmentedRealityViewDescribeInteract this[long key] => _dataMap[key];

	public TbAugmentedRealityViewDescribeInteract(ByteBuf _buf)
	{
		_dataMap = new Dictionary<long, AugmentedRealityViewDescribeInteract>();
		_dataList = new List<AugmentedRealityViewDescribeInteract>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AugmentedRealityViewDescribeInteract augmentedRealityViewDescribeInteract = AugmentedRealityViewDescribeInteract.DeserializeAugmentedRealityViewDescribeInteract(_buf);
			_dataList.Add(augmentedRealityViewDescribeInteract);
			_dataMap.Add(augmentedRealityViewDescribeInteract.InteractId, augmentedRealityViewDescribeInteract);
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

	public AugmentedRealityViewDescribeInteract GetOrDefault(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AugmentedRealityViewDescribeInteract Get(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AugmentedRealityViewDescribeInteract data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
