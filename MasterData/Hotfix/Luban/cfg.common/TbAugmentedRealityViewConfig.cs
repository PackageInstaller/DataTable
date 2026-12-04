using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAugmentedRealityViewConfig : BaseTable
{
	private readonly Dictionary<int, AugmentedRealityViewConfig> _dataMap;

	private readonly List<AugmentedRealityViewConfig> _dataList;

	public Dictionary<int, AugmentedRealityViewConfig> DataMap => _dataMap;

	public List<AugmentedRealityViewConfig> DataList => _dataList;

	public AugmentedRealityViewConfig this[int key] => _dataMap[key];

	public TbAugmentedRealityViewConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AugmentedRealityViewConfig>();
		_dataList = new List<AugmentedRealityViewConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AugmentedRealityViewConfig augmentedRealityViewConfig = AugmentedRealityViewConfig.DeserializeAugmentedRealityViewConfig(_buf);
			_dataList.Add(augmentedRealityViewConfig);
			_dataMap.Add(augmentedRealityViewConfig.ViewType, augmentedRealityViewConfig);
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

	public AugmentedRealityViewConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AugmentedRealityViewConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AugmentedRealityViewConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
