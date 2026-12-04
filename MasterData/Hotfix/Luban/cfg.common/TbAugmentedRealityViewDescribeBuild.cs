using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAugmentedRealityViewDescribeBuild : BaseTable
{
	private readonly Dictionary<long, AugmentedRealityViewDescribeBuild> _dataMap;

	private readonly List<AugmentedRealityViewDescribeBuild> _dataList;

	public Dictionary<long, AugmentedRealityViewDescribeBuild> DataMap => _dataMap;

	public List<AugmentedRealityViewDescribeBuild> DataList => _dataList;

	public AugmentedRealityViewDescribeBuild this[long key] => _dataMap[key];

	public TbAugmentedRealityViewDescribeBuild(ByteBuf _buf)
	{
		_dataMap = new Dictionary<long, AugmentedRealityViewDescribeBuild>();
		_dataList = new List<AugmentedRealityViewDescribeBuild>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AugmentedRealityViewDescribeBuild augmentedRealityViewDescribeBuild = AugmentedRealityViewDescribeBuild.DeserializeAugmentedRealityViewDescribeBuild(_buf);
			_dataList.Add(augmentedRealityViewDescribeBuild);
			_dataMap.Add(augmentedRealityViewDescribeBuild.BuildId, augmentedRealityViewDescribeBuild);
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

	public AugmentedRealityViewDescribeBuild GetOrDefault(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AugmentedRealityViewDescribeBuild Get(long key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AugmentedRealityViewDescribeBuild data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
